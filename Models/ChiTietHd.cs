using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HTQuanLyQuanCaPhe.Models;

public partial class ChiTietHd
{
    [Key]
    public int Id { get; set; }

    [Required]
    [Display(Name = "Hóa đơn")]
    public int SoHd { get; set; }

    [Required]
    [Display(Name = "Sản phẩm")]
    public int MaSp { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập số lượng.")]
    [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0.")]
    [Display(Name = "Số lượng")]
    public int? SoLuong { get; set; }

    [Required]
    [DataType(DataType.Currency)]
    [Display(Name = "Thành tiền")]
    public decimal? ThanhTien { get; set; }


    public virtual SanPham MaSpNavigation { get; set; } = null!;

    public virtual HoaDon SoHdNavigation { get; set; } = null!;
}
