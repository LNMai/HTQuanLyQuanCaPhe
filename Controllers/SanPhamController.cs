using HTQuanLyQuanCaPhe.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HTQuanLyQuanCaPhe.Controllers
{
    [Authorize(Roles = "QL")]
    public class SanPhamController : Controller
    {
        private readonly HERMOSACAFEContext _context;
        private int pageSize = 4;
        public SanPhamController(HERMOSACAFEContext context)
        {
            _context = context;
        }
        [HttpGet("/api/sanpham")]
        [AllowAnonymous] // Cho phép client khác gọi xem sản phẩm
        public IActionResult GetAllSanPham()
        {
            var list = _context.SanPhams
                .Include(sp => sp.MaDmNavigation)
                .Select(sp => new
                {
                    sp.MaSp,
                    sp.TenSp,
                    sp.Gia,
                    sp.MoTa,
                    sp.Anh,
                    DanhMuc = sp.MaDmNavigation.TenDm
                })
                .ToList();

            return Ok(list);
        }

        [HttpGet("/api/sanpham/{id}")]
        [AllowAnonymous]
        public IActionResult GetSanPhamById(int id)
        {
            var sp = _context.SanPhams
                .Include(s => s.MaDmNavigation)
                .Where(s => s.MaSp == id)
                .Select(s => new
                {
                    s.MaSp,
                    s.TenSp,
                    s.Gia,
                    s.MoTa,
                    s.Anh,
                    DanhMuc = s.MaDmNavigation.TenDm
                })
                .FirstOrDefault();

            if (sp == null)
                return NotFound(new { message = "Không tìm thấy sản phẩm" });

            return Ok(sp);
        }

        [AllowAnonymous]
        public IActionResult Menu()
        {
            var sanPhams = _context.SanPhams
                .Include(sp => sp.MaDmNavigation)
                .OrderBy(sp => sp.MaDmNavigation.TenDm)
                .ToList();

            var danhMucs = sanPhams
                .GroupBy(sp => sp.MaDmNavigation.TenDm)
                .ToDictionary(g => g.Key, g => g.ToList());

            return View(danhMucs);
        }

        public IActionResult Index(int? maDm, string keyword, int page = 1)
        {
            var query = _context.SanPhams
                .Include(s => s.MaDmNavigation)
                .AsQueryable();

            if (maDm.HasValue)
            {
                query = query.Where(s => s.MaDm == maDm.Value);
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(s => s.TenSp.Contains(keyword));
            }

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            var sanPhamList = query
                .OrderBy(s => s.MaSp)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.TotalPages = totalPages;
            ViewBag.CurrentPage = page;
            ViewBag.AllDanhMuc = new SelectList(_context.DanhMucSps, "MaDm", "TenDm");
            ViewBag.Keyword = keyword;
            ViewBag.MaDm = maDm;

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_SanPhamList", sanPhamList);
            }

            return View(sanPhamList);
        }

        private string? UploadImage(IFormFile? file)
        {
            if (file == null || file.Length == 0) return null;

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            return fileName;
        }
        private List<SelectListItem> GetAllDanhMucSp()
        {
            return new List<SelectListItem>()
            {
                new SelectListItem { Text = "Cà phê", Value = "1" },
                new SelectListItem { Text = "Trà", Value = "2" },
                new SelectListItem { Text = "Freeze", Value = "3" },
                new SelectListItem { Text = "Khác", Value = "4" }
            };
        }
        //thêm
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.AllDanhMucSp = GetAllDanhMucSp();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SanPham sp)
        {
            ModelState.Remove(nameof(sp.MaDmNavigation));


            if (ModelState.IsValid)
            {
                var existed = _context.SanPhams
                    .Any(x => x.TenSp.ToLower().Trim() == sp.TenSp.ToLower().Trim());

                if (existed)
                {
                    ModelState.AddModelError("TenSp", "Tên sản phẩm này đã tồn tại trong hệ thống!");
                    return View(sp);
                }
                if (sp.AnhFile != null)
                {
                    sp.Anh = UploadImage(sp.AnhFile);
                }

                _context.SanPhams.Add(sp);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.AllDanhMucSp = GetAllDanhMucSp();
            return View(sp);
        }

        //sửa
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var sp = _context.SanPhams.Find(id);
            if (sp == null) return NotFound();

            ViewBag.AllDanhMucSp = GetAllDanhMucSp();

            return View(sp);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(SanPham sp)
        {
            ModelState.Remove(nameof(sp.MaDmNavigation));

            if (ModelState.IsValid)
            {

                var existed = _context.SanPhams.Any(x => x.TenSp.ToLower().Trim() == sp.TenSp.ToLower().Trim()
                      && x.MaSp != sp.MaSp);

                if (existed)
                {
                    ModelState.AddModelError("TenSp", "Tên sản phẩm này đã tồn tại!");
                    return View(sp);
                }

                var existing = _context.SanPhams.AsNoTracking().FirstOrDefault(x => x.MaSp == sp.MaSp);
                if (existing == null) return NotFound();

                sp.Anh = sp.AnhFile != null && sp.AnhFile.Length > 0
                 ? UploadImage(sp.AnhFile)
                 : existing.Anh;

                _context.SanPhams.Update(sp);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.AllDanhMucSp = GetAllDanhMucSp();
            return View(sp);
        }



        //ch tiết
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound(); 
            }

            var sanPham = _context.SanPhams
                                  .Include(s => s.MaDmNavigation)
                                  .FirstOrDefault(s => s.MaSp == id);

            if (sanPham == null)
            {
                return NotFound(); 
            }

            return View(sanPham); 
        }


        //xóa
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound(); 
            }

            var sanPham = _context.SanPhams
                                  .Include(s => s.MaDmNavigation)
                                  .FirstOrDefault(s => s.MaSp == id);

            if (sanPham == null)
            {
                return NotFound(); 
            }

            return View(sanPham); 
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var sanPham = _context.SanPhams.Find(id);
            if (sanPham != null)
            {
                _context.SanPhams.Remove(sanPham);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

