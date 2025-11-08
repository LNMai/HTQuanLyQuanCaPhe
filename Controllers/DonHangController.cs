using HTQuanLyQuanCaPhe.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace HTQuanLyQuanCaPhe.Controllers
{
    public class DonHangController : Controller
    {
        private readonly HERMOSACAFEContext _context;
        private const int PageSize = 5;

        public DonHangController(HERMOSACAFEContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? month, int? year, string? searchString, int page = 1)
        {
            var query = _context.HoaDons
                .Include(h => h.MaNvNavigation)
                .AsQueryable();

            if (month.HasValue)
                query = query.Where(h => h.NgayBan.HasValue && h.NgayBan.Value.Month == month.Value);

            if (year.HasValue)
                query = query.Where(h => h.NgayBan.HasValue && h.NgayBan.Value.Year == year.Value);

            if (!string.IsNullOrEmpty(searchString))
            {
                searchString = searchString.Trim().ToLower();
                query = query.Where(h =>
                    h.MaNvNavigation.HoTen.ToLower().Contains(searchString)
                );
            }

            var totalItems = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)PageSize);

            var hoaDons = await query
                .OrderByDescending(h => h.NgayBan)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            ViewBag.CurrentMonth = month;
            ViewBag.CurrentYear = year;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchString = searchString;


            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_DonHangList", hoaDons);
            }

            return View(hoaDons);
        }

        //Chi tiết hóa đơn
        public async Task<IActionResult> Details(int soHd)
        {
            var hoaDon = await _context.HoaDons
                .Include(h => h.MaNvNavigation)
                .Include(h => h.ChiTietHds)
                    .ThenInclude(ct => ct.MaSpNavigation)
                .FirstOrDefaultAsync(h => h.SoHd == soHd);

            if (hoaDon == null)
                return NotFound();

            return View(hoaDon);
        }
    }
}