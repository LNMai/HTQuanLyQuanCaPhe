using HTQuanLyQuanCaPhe.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HTQuanLyQuanCaPhe.Controllers
{
    public class BanHangController : Controller
    {
        private readonly HERMOSACAFEContext _context;


        public BanHangController(HERMOSACAFEContext context)
        {
            _context = context;
        }

        // Hiẻn thi form tọ đơn hàng
        public IActionResult TaoDonHang()
        {
            ViewBag.SanPhams = _context.SanPhams
                .Select(sp => new
                {
                    maSp = sp.MaSp,
                    tenSp = sp.TenSp,
                    gia = sp.Gia
                })
                .ToList();

            return View();
        }

        // Hóa đơn, lưu, xem chi tiết hóa đơn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoDonHang(HoaDon hoaDon, List<ChiTietHd> chiTietHds)
        {
            if (chiTietHds == null || chiTietHds.Count == 0)
            {
                ModelState.AddModelError("", "Vui lòng chọn ít nhất 1 sản phẩm.");
                ViewBag.SanPhams = _context.SanPhams.ToList();
                return View();
            }

            hoaDon.NgayBan = DateTime.Now;
            hoaDon.TongTien = chiTietHds.Sum(ct => ct.ThanhTien);

            var maNV = HttpContext.Session.GetInt32("MaNV");
            if (maNV != null)
                hoaDon.MaNv = maNV;

            hoaDon.ChiTietHds = null;

            _context.HoaDons.Add(hoaDon);
            await _context.SaveChangesAsync();

            var distinctDetails = chiTietHds
                .GroupBy(c => c.MaSp)
                .Select(g => g.First())
                .ToList();

            foreach (var ct in distinctDetails)
            {
                ct.SoHd = hoaDon.SoHd;
                _context.Entry(ct).State = EntityState.Added;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Tạo đơn hàng thành công!";
            return RedirectToAction("TaoDonHang");
        }
        public async Task<IActionResult> DanhSachDonHang()
        {
            int? maTk = HttpContext.Session.GetInt32("MaTk");
            if (maTk == null)
            {
                return RedirectToAction("Login", "TaiKhoan");
            }

            var nhanVien = await _context.NhanViens
                .FirstOrDefaultAsync(nv => nv.MaTk == maTk);

            if (nhanVien == null)
            {
                return NotFound("Không tìm thấy nhân viên tương ứng với tài khoản này.");
            }

            var hoaDons = await _context.HoaDons
                .Include(h => h.MaNvNavigation)
                .Where(h => h.MaNv == nhanVien.MaNv)
                .OrderByDescending(h => h.NgayBan)
                .ToListAsync();

            return View(hoaDons);
        }

        public async Task<IActionResult> ChiTietDonHang(int id)
        {
            var hoaDon = await _context.HoaDons
                .Include(h => h.MaNvNavigation)
                .Include(h => h.ChiTietHds)
                    .ThenInclude(ct => ct.MaSpNavigation)
                .FirstOrDefaultAsync(h => h.SoHd == id);

            if (hoaDon == null)
                return NotFound();

            return View(hoaDon);
        }

    }

}