using HTQuanLyQuanCaPhe.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HTQuanLyQuanCaPhe.Controllers
{
    public class StaffController : Controller
    {
        private readonly HERMOSACAFEContext _context;

        public StaffController(HERMOSACAFEContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Role") != "NV")
                return RedirectToAction("Login", "TaiKhoan");

            return View();
        }

        //
        public async Task<IActionResult> ThongTinCaNhan()
        {
            var maNV = HttpContext.Session.GetInt32("MaNV");
            if (maNV == null)
            {
                return RedirectToAction("Login", "TaiKhoan");
            }

            var nhanVien = await _context.NhanViens
                .Include(nv => nv.MaTkNavigation) 
                .FirstOrDefaultAsync(nv => nv.MaNv == maNV);

            if (nhanVien == null)
                return NotFound();

            return View(nhanVien);
        }

        // sửa
        [HttpGet]
        public async Task<IActionResult> SuaThongTinCaNhan()
        {
            var maNV = HttpContext.Session.GetInt32("MaNV");
            if (maNV == null)
                return RedirectToAction("Login", "TaiKhoan");

            var nhanVien = await _context.NhanViens
                .Include(nv => nv.MaTkNavigation)
                .FirstOrDefaultAsync(nv => nv.MaNv == maNV);

            if (nhanVien == null)
                return NotFound();

            return View(nhanVien);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaThongTinCaNhan(
            int maNv,
            string hoTen,
            string sdt,
            string email,
            string soCccd,
            string soTknh,
            string taiKhoanNh,
            string tenDangNhap,
            string? matKhauCu,
            string? matKhauMoi)
        {
            var nhanVien = await _context.NhanViens
                .Include(nv => nv.MaTkNavigation)
                .FirstOrDefaultAsync(nv => nv.MaNv == maNv);

            if (nhanVien == null)
                return NotFound();

            var tk = nhanVien.MaTkNavigation;
            if (tk == null)
                return NotFound("Tài khoản liên kết không tồn tại!");

            nhanVien.HoTen = hoTen;
            nhanVien.Sdt = sdt;
            nhanVien.Email = email;
            nhanVien.SoCccd = soCccd;
            nhanVien.SoTknh = soTknh;
            nhanVien.TaiKhoanNh = taiKhoanNh;
            tk.TenDangNhap = tenDangNhap;

            if (!string.IsNullOrEmpty(matKhauCu) || !string.IsNullOrEmpty(matKhauMoi))
            {
                if (string.IsNullOrEmpty(matKhauCu) || string.IsNullOrEmpty(matKhauMoi))
                {
                    ViewBag.Error = "Để đổi mật khẩu, bạn phải nhập mật khẩu hiện tại và mật khẩu mới!";
                    return View(nhanVien);
                }

                if (tk.MatKhau == matKhauCu)
                {
                    tk.MatKhau = matKhauMoi;
                }
                else
                {
                    ViewBag.Error = "Mật khẩu hiện tại không đúng!";
                    return View(nhanVien);
                }
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Cập nhật thông tin thành công!";
            return RedirectToAction("ThongTinCaNhan");
        }

    }
}