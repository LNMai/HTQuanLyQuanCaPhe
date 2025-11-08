using HTQuanLyQuanCaPhe.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace HTQuanLyQuanCaPhe.Controllers
{
    public class ThongKeController : Controller
    {
        private readonly HERMOSACAFEContext _context;

        public ThongKeController(HERMOSACAFEContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }


        public IActionResult DoanhThu(DateTime? startDate, DateTime? endDate)
        {
            if (!startDate.HasValue || !endDate.HasValue)
            {
                var today = DateTime.Today;
                startDate = new DateTime(today.Year, today.Month, 1);
                endDate = startDate.Value.AddMonths(1).AddDays(-1);
            }

            var data = _context.HoaDons
                .Where(hd => hd.NgayBan >= startDate && hd.NgayBan <= endDate)
                .GroupBy(hd => hd.NgayBan.Value.Date)
                .Select(g => new
                {
                    Ngay = g.Key,
                    TongTien = g.Sum(hd => hd.TongTien) ?? 0
                })
                .OrderBy(g => g.Ngay)
                .ToList();

            ViewBag.FromDate = startDate.Value.ToString("yyyy-MM-dd");
            ViewBag.ToDate = endDate.Value.ToString("yyyy-MM-dd");
            ViewBag.TongDoanhThu = data.Sum(x => x.TongTien);

            return View(data);
        }

        public IActionResult DonHang(DateTime? startDate, DateTime? endDate)
        {
            if (!startDate.HasValue || !endDate.HasValue)
            {
                var today = DateTime.Today;
                startDate = new DateTime(today.Year, today.Month, 1);
                endDate = startDate.Value.AddMonths(1).AddDays(-1);
            }

            var query = _context.HoaDons
                .Where(hd => hd.NgayBan >= startDate && hd.NgayBan <= endDate);

            var data = query
                .GroupBy(hd => hd.NgayBan.Value.Date)
                .Select(g => new
                {
                    Ngay = g.Key,
                    SoLuong = g.Count()
                })
                .OrderBy(g => g.Ngay)
                .ToList();

            ViewBag.FromDate = startDate.Value.ToString("yyyy-MM-dd");
            ViewBag.ToDate = endDate.Value.ToString("yyyy-MM-dd");
            ViewBag.TongDonHang = data.Sum(x => x.SoLuong);

            return View(data);
        }

        public IActionResult MonBanChay(DateTime? startDate, DateTime? endDate)
        {
            if (!startDate.HasValue || !endDate.HasValue)
            {
                var today = DateTime.Today;
                startDate = new DateTime(today.Year, today.Month, 1);
                endDate = startDate.Value.AddMonths(1).AddDays(-1);
            }

            var data = _context.ChiTietHds
                .Where(ct => ct.SoHdNavigation.NgayBan >= startDate && ct.SoHdNavigation.NgayBan <= endDate)
                .GroupBy(ct => ct.MaSpNavigation.TenSp)
                .Select(g => new
                {
                    TenSp = g.Key,
                    SoLuong = g.Sum(x => x.SoLuong)
                })
                .OrderByDescending(g => g.SoLuong)
                .ToList();

            var monBanChay = data.FirstOrDefault();
            var monBanIt = data.LastOrDefault();

            ViewBag.FromDate = startDate.Value.ToString("yyyy-MM-dd");
            ViewBag.ToDate = endDate.Value.ToString("yyyy-MM-dd");
            ViewBag.MonBanChay = monBanChay != null ? $"{monBanChay.TenSp} ({monBanChay.SoLuong} ly)" : "Không có dữ liệu";
            ViewBag.MonBanIt = monBanIt != null ? $"{monBanIt.TenSp} ({monBanIt.SoLuong} ly)" : "Không có dữ liệu";

            return View(data);
        }

    }
}
