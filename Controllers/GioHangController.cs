using HTQuanLyQuanCaPhe.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

public class GioHangController : Controller
{
    private readonly HERMOSACAFEContext _context;
    private const string SESSION_KEY = "CartSession";

    public GioHangController(HERMOSACAFEContext context)
    {
        _context = context;
    }

    private GioHang GetCart()
    {
        var cartJson = HttpContext.Session.GetString(SESSION_KEY);
        return string.IsNullOrEmpty(cartJson)
            ? new GioHang()
            : JsonConvert.DeserializeObject<GioHang>(cartJson);
    }

    private void SaveCart(GioHang cart)
    {
        HttpContext.Session.SetString(SESSION_KEY, JsonConvert.SerializeObject(cart));
    }

    public IActionResult Index()
    {
        var cart = GetCart();
        return View(cart);
    }

    public IActionResult ThemVaoGio(int id)
    {
        var sp = _context.SanPhams.Find(id);
        if (sp == null) return NotFound();

        var cart = GetCart();
        cart.Them(new GioHangItem
        {
            MaSp = sp.MaSp,
            TenSp = sp.TenSp,
            Gia = sp.Gia,
            SoLuong = 1
        });
        SaveCart(cart);
        TempData["Message"] = $"{sp.TenSp} đã được thêm vào giỏ hàng!";

        return RedirectToAction("Menu", "SanPham");
    }

    public IActionResult ThemVaoGioAjax(int id)
    {
        try
        {
            var sp = _context.SanPhams.Find(id);
            if (sp == null)
                return Content("❌ Không tìm thấy sản phẩm có id = " + id);

            var cart = GetCart();

            cart.Them(new GioHangItem
            {
                MaSp = sp.MaSp,
                TenSp = sp.TenSp,
                Gia = sp.Gia,
                SoLuong = 1,
                Anh = sp.Anh
            });

            SaveCart(cart);

            var vm = new GioHangViewModel
            {
                SanPhams = cart.Items
            };

            return PartialView("~/Views/GioHang/MiniCart.cshtml", vm);
        }
        catch (Exception ex)
        {
            return Content("Server error: " + ex.Message + "\n\n" + ex.StackTrace);
        }
    }
    public IActionResult XoaKhoiGio(int id)
    {
        var cart = GetCart();
        cart.Xoa(id);
        SaveCart(cart);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult DatHang()
    {
        var cart = GetCart();
        if (!cart.Items.Any())
            return RedirectToAction("Index");

        var model = new HTQuanLyQuanCaPhe.Models.ViewModels.DatHangViewModel
        {
            Items = cart.Items
        };

        return View(model); 
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DatHangConfirmed(HTQuanLyQuanCaPhe.Models.ViewModels.DatHangViewModel model)
    {
        var cart = GetCart();
        if (cart == null || !cart.Items.Any())
        {
            TempData["Error"] = "Giỏ hàng trống!";
            return RedirectToAction("Index", "GioHang");
        }

        if (!ModelState.IsValid)
        {
            model.Items = cart.Items;
            return View("DatHang", model);
        }

        var khach = _context.KhachHangs.FirstOrDefault(k => k.SDT == model.SDT);
        if (khach == null)
        {
            khach = new KhachHang
            {
                HoTen = model.HoTen,
                SDT = model.SDT
            };
            _context.KhachHangs.Add(khach);
            _context.SaveChanges();
        }

        var hoaDon = new HoaDon
        {
            NgayBan = DateTime.Now,
            TongTien = cart.TongTien(),
            MaKH = khach.MaKH,
            DiaChiNhan = string.IsNullOrEmpty(model.DiaChiNhan) ? "Mua tại quán" : model.DiaChiNhan
        };
        _context.HoaDons.Add(hoaDon);
        _context.SaveChanges();

        foreach (var item in cart.Items)
        {
            var cthd = new ChiTietHd
            {
                SoHd = hoaDon.SoHd,
                MaSp = item.MaSp,
                SoLuong = item.SoLuong,
                ThanhTien = item.ThanhTien
            };
            _context.ChiTietHds.Add(cthd);
        }

        _context.SaveChanges();

        HttpContext.Session.Remove("CartSession");

        TempData["Success"] = "Đặt hàng thành công!";
        return RedirectToAction("CamOn");
    }

    public IActionResult CamOn()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CapNhatSoLuong(int MaSp, int SoLuong)
    {
        var cart = GetCart();
        var item = cart.Items.FirstOrDefault(x => x.MaSp == MaSp);
        if (item != null && SoLuong > 0)
        {
            item.SoLuong = SoLuong;
        }
        SaveCart(cart);
        TempData["Message"] = "Cập nhật giỏ hàng thành công!";
        return RedirectToAction("Index");
    }

}
