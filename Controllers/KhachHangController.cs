using HTQuanLyQuanCaPhe.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HTQuanLyQuanCaPhe.Controllers
{
    public class KhachHangController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult AboutHerMosa()
        {
            return View();
        }
        public IActionResult TinTuc()
        { 
            return View();
        }
    }
}
