using Microsoft.AspNetCore.Mvc;

namespace HTQuanLyQuanCaPhe.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Role") != "QL")
                return RedirectToAction("Login", "TaiKhoan");

            return View();
        }
    }
}
