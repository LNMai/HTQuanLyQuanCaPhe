using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace HTQuanLyQuanCaPhe.Models.ViewModels
{
    public class DatHangViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        public string HoTen { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [RegularExpression(@"^(0[0-9]{9})$", ErrorMessage = "Số điện thoại không hợp lệ")]
        public string SDT { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ nhận hàng")]
        public string DiaChiNhan { get; set; }

        public List<GioHangItem> Items { get; set; } = new();

        public decimal TongTien()
        {
            decimal tong = 0;
            foreach (var i in Items)
                tong += i.ThanhTien;
            return tong;
        }
    }
}
