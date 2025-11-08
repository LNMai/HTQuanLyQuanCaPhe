using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HTQuanLyQuanCaPhe.Models;

public partial class HoaDon
{
    [Key]
    [Display(Name = "Số hóa đơn")]
    public int SoHd { get; set; }

    [Display(Name = "Mã nhân viên")]
    [ForeignKey("MaNvNavigation")]
    public int? MaNv { get; set; }

    [Display(Name = "Ngày bán")]
    [DataType(DataType.DateTime)]
    [Required(ErrorMessage = "Vui lòng chọn ngày bán")]
    public DateTime? NgayBan { get; set; } = DateTime.Now;

    [Display(Name = "Tổng tiền")]
    [Range(0, double.MaxValue, ErrorMessage = "Tổng tiền phải lớn hơn hoặc bằng 0")]
    [DataType(DataType.Currency)]
    public decimal? TongTien { get; set; }

    [Display(Name = "Mã khách hàng")]
    [ForeignKey("MaKHNavigation")]
    public int? MaKH { get; set; }

    [Display(Name = "Địa chỉ nhận hàng")]
    [StringLength(200, ErrorMessage = "Địa chỉ nhận tối đa 200 ký tự")]
    public string? DiaChiNhan { get; set; }

    // 🔗 Navigation
    public virtual NhanVien? MaNvNavigation { get; set; }
    public virtual KhachHang? MaKHNavigation { get; set; }

    public virtual ICollection<ChiTietHd> ChiTietHds { get; set; } = new List<ChiTietHd>();
}
