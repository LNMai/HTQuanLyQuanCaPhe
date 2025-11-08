using HTQuanLyQuanCaPhe.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HTQuanLyQuanCaPhe.Controllers
{
    [Authorize(Roles = "QL")]
    public class DanhMucController : Controller
    {
        private readonly HERMOSACAFEContext _context;

        public DanhMucController(HERMOSACAFEContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var danhMucs = _context.DanhMucSps.ToList();
            return View(danhMucs);
        }

        public IActionResult Create()
        {
            return View();
        }

        //thêm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DanhMucSp dm)
        {
            if (ModelState.IsValid)
            {
                var existed = _context.DanhMucSps.Any(x => x.TenDm.ToLower().Trim() == dm.TenDm.ToLower().Trim());

                if (existed)
                {
                    ModelState.AddModelError("TenDm", "Tên danh mục này đã tồn tại trong hệ thống!");
                    return View(dm);
                }
                _context.DanhMucSps.Add(dm);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(dm);
        }
        //sửa
        public IActionResult Edit(int id)
        {
            var dm = _context.DanhMucSps.Find(id);
            if (dm == null) return NotFound();
            return View(dm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, DanhMucSp dm)
        {
            if (id != dm.MaDm) return NotFound();

            if (ModelState.IsValid)
            {
                var existed = _context.DanhMucSps.Any(x => x.TenDm.ToLower().Trim() == dm.TenDm.ToLower().Trim()
                      && x.MaDm != dm.MaDm);

                if (existed)
                {
                    ModelState.AddModelError("TenDm", "Tên danh mục này đã tồn tại!");
                    return View(dm);
                }

                _context.Update(dm);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(dm);
        }

        //Xóa
        public IActionResult Delete(int id)
        {
            var dm = _context.DanhMucSps.Find(id);
            if (dm == null) return NotFound();
            return View(dm);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var dm = _context.DanhMucSps.Find(id);
            if (dm != null)
            {
                _context.DanhMucSps.Remove(dm);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }


        //---
        [HttpGet("/api/danhmuc")]
        [AllowAnonymous] //ch phép client khác
        public IActionResult GetAllDanhMuc()
        {
            var list = _context.DanhMucSps
                .Select(dm => new
                {
                    MaDanhMuc = dm.MaDm,
                    TenDanhMuc = dm.TenDm
                })
                .ToList();

            return Ok(list); 
        }

        [HttpGet("/api/danhmuc/{id}")]
        [AllowAnonymous]
        public IActionResult GetDanhMucById(int id)
        {
            var dm = _context.DanhMucSps
                .Where(d => d.MaDm == id)
                .Select(d => new
                {
                    d.MaDm,
                    d.TenDm
                })
                .FirstOrDefault();

            if (dm == null) return NotFound(new { message = "Không tìm thấy danh mục" });

            return Ok(dm);
        }
    }
}
