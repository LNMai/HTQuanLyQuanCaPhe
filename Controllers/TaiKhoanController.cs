using HTQuanLyQuanCaPhe.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HTQuanLyQuanCaPhe.Controllers
{
    public class TaiKhoanController : Controller
    {
        private readonly HERMOSACAFEContext _context;

        public TaiKhoanController(HERMOSACAFEContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(TaiKhoan model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = _context.TaiKhoans
                .FirstOrDefault(u => u.TenDangNhap == model.TenDangNhap && u.MatKhau == model.MatKhau);

            if (user == null)
            {
                ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu!";
                return View(model);
            }
            // --- Tạo claims để lưu thông tin người dùng
            var claims = new List<Claim>
{
    new Claim(ClaimTypes.Name, user.TenDangNhap),
    new Claim(ClaimTypes.Role, user.VaiTro ?? "NV")
};

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true, // Giữ cookie đăng nhập
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(60)
            };

            // --- Tạo cookie xác thực
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties
            );

            HttpContext.Session.SetString("Username", user.TenDangNhap);
            HttpContext.Session.SetString("Role", user.VaiTro ?? "NV");
            HttpContext.Session.SetInt32("MaTk", user.MaTk);

            var nhanVien = _context.NhanViens.FirstOrDefault(nv => nv.MaTk == user.MaTk);
            if (nhanVien != null)
            {
                HttpContext.Session.SetInt32("MaNV", nhanVien.MaNv);
                HttpContext.Session.SetString("FullName", nhanVien.HoTen);
            }
            else
            {
                HttpContext.Session.SetString("FullName", user.TenDangNhap);
            }

            if (user.VaiTro == "QL")
                return RedirectToAction("Index", "Admin");
            else
                return RedirectToAction("Index", "Staff");
        }
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
