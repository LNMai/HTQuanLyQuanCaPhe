using HTQuanLyQuanCaPhe.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HTQuanLyQuanCaPhe.Controllers
{
    public class NhanVienController : Controller
    {
        private readonly HERMOSACAFEContext _context;
        private int pageSize = 5;
        public NhanVienController(HERMOSACAFEContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? vaiTro, string? keyword, int page = 1)
        {

            ViewBag.AllVaiTro = _context.TaiKhoans
                .Select(t => t.VaiTro)
                .Distinct()
                .ToList(); 

            ViewBag.SelectedVaiTro = vaiTro;
            ViewBag.Keyword = keyword;

            var query = _context.NhanViens
                                .Include(nv => nv.MaTkNavigation)
                                .AsQueryable();

            if (!string.IsNullOrEmpty(vaiTro))
            {
                query = query.Where(nv => nv.MaTkNavigation.VaiTro == vaiTro);
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                string lowerKey = keyword.Trim().ToLower();
                query = query.Where(nv => nv.HoTen.ToLower().Contains(lowerKey));
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                string lowerKey = keyword.Trim().ToLower();
                query = query.Where(nv => nv.HoTen.ToLower().Contains(lowerKey));
            }

            int totalItems = query.Count();
            var nhanViens = query
                .OrderBy(nv => nv.MaNv)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            ViewBag.CurrentPage = page;

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("_NhanVienList", nhanViens);

            return View(nhanViens);
        }
        public async Task<IActionResult> LoadTable(string? vaiTro, string? keyword, int page = 1)
        {
            var query = _context.NhanViens
                                .Include(nv => nv.MaTkNavigation)
                                .AsQueryable();

            if (!string.IsNullOrEmpty(vaiTro))
                query = query.Where(nv => nv.MaTkNavigation.VaiTro == vaiTro);

            if (!string.IsNullOrEmpty(keyword))
            {
                string lowerKey = keyword.Trim().ToLower();
                query = query.Where(nv => nv.HoTen.ToLower().Contains(lowerKey));
            }

            int totalItems = await query.CountAsync();
            var nhanViens = await query
                .OrderBy(nv => nv.MaNv)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            ViewBag.CurrentPage = page;

            return PartialView("_NhanVienTable", nhanViens);
        }

        // thêm
        public IActionResult Create()
            {
                return View();
            }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NhanVien nv, string tenDangNhap, string matKhau, string vaiTro)
        {
            if (ModelState.IsValid)
            {
                ModelState.Remove("MaTk");

                if (_context.TaiKhoans.Any(t => t.TenDangNhap == tenDangNhap))
                {
                    ModelState.AddModelError("", "Tên đăng nhập đã tồn tại. Vui lòng chọn tên khác.");
                    return View(nv);
                }

                TaiKhoan tk = new TaiKhoan
                {
                    TenDangNhap = tenDangNhap,
                    MatKhau = matKhau,
                    VaiTro = vaiTro
                };
                _context.TaiKhoans.Add(tk);
                await _context.SaveChangesAsync();

                nv.MaTk = tk.MaTk;
                _context.NhanViens.Add(nv);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(nv);
        }


        // sửa
        public async Task<IActionResult> Edit(int id)
        {
            var nv = await _context.NhanViens.FindAsync(id);
            if (nv == null) return NotFound();
            ViewBag.TaiKhoanList = new SelectList(
                _context.TaiKhoans
                        .GroupBy(t => t.VaiTro)
                        .Select(g => g.First())
                        .ToList(),
                "MaTk",
                "VaiTro",
                nv.MaTk
            );
            return View(nv);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, NhanVien nv)
        {
            if (id != nv.MaNv) return NotFound();
            ModelState.Remove("MaTk"); 
            
                if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(nv);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.NhanViens.Any(e => e.MaNv == nv.MaNv))
                        return NotFound();
                    
                    else throw;
                }
            }
            ViewBag.TaiKhoanList = new SelectList(
                _context.TaiKhoans.ToList(),
                "MaTk",
                "VaiTro",
                nv.MaTk
            );
            return View(nv);
        }


        // Xóa
        public async Task<IActionResult> Delete(int id)
        {
            var nv = await _context.NhanViens
                .Include(n => n.MaTkNavigation)
                .FirstOrDefaultAsync(m => m.MaNv == id);
            if (nv == null) return NotFound();
            return View(nv);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var nv = await _context.NhanViens.FindAsync(id);
            if (nv != null)
            {
                var maTk = nv.MaTk;

                _context.NhanViens.Remove(nv);
                await _context.SaveChangesAsync();

                if (maTk.HasValue)
                {
                    var tk = await _context.TaiKhoans.FindAsync(maTk.Value);
                    if (tk != null)
                    {
                        _context.TaiKhoans.Remove(tk);
                        await _context.SaveChangesAsync();
                    }
                }
            }
            return RedirectToAction(nameof(Index));
        }

        // chi tiết
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nhanVien = await _context.NhanViens
                .Include(n => n.MaTkNavigation)
                .FirstOrDefaultAsync(m => m.MaNv == id);

            if (nhanVien == null)
            {
                return NotFound();
            }

            return View(nhanVien);
        }
    }
}