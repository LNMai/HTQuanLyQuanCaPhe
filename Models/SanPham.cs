using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HTQuanLyQuanCaPhe.Models;

public partial class SanPham
{
    [Key]
    [Display(Name = "Mã sản phẩm")]
    public int MaSp { get; set; }

    [Required(ErrorMessage = "Tên sản phẩm không được để trống.")]
    [StringLength(100, ErrorMessage = "Tên sản phẩm không được vượt quá 100 ký tự.")]
    [Display(Name = "Tên sản phẩm")]
    public string TenSp { get; set; } = null!;

    [Required(ErrorMessage = "Vui lòng nhập giá sản phẩm.")]
    [Range(1000, 10000000, ErrorMessage = "Giá sản phẩm phải nằm trong khoảng từ 1.000 đến 10.000.000 VNĐ.")]
    [Display(Name = "Giá bán (VNĐ)")]
    [DataType(DataType.Currency)]
    public decimal Gia { get; set; }

    [Display(Name = "Ảnh minh họa")]
    public string? Anh { get; set; }

    [NotMapped]
    [Display(Name = "Chọn ảnh sản phẩm")]
    public IFormFile? AnhFile { get; set; }

    [StringLength(500, ErrorMessage = "Mô tả không được vượt quá 500 ký tự.")]
    [Display(Name = "Mô tả sản phẩm")]
    public string? MoTa { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn danh mục sản phẩm.")]
    [Display(Name = "Danh mục")]
    public int MaDm { get; set; }

    [Display(Name = "Chi tiết hóa đơn")]
    public virtual ICollection<ChiTietHd> ChiTietHds { get; set; } = new List<ChiTietHd>();

    [ForeignKey("MaDm")]
    [Display(Name = "Danh mục sản phẩm")]
    public virtual DanhMucSp MaDmNavigation { get; set; } = null!;
}
