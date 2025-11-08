using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HTQuanLyQuanCaPhe.Models;

public partial class DanhMucSp
{
    [Key]
    [Display(Name = "Mã danh mục")]
    public int MaDm { get; set; }

    [Required(ErrorMessage = "Tên danh mục không được để trống")]
    [StringLength(100, ErrorMessage = "Tên danh mục tối đa 100 ký tự")]
    [Display(Name = "Tên danh mục")]
    public string TenDm { get; set; } = null!;

    [StringLength(255, ErrorMessage = "Mô tả tối đa 255 ký tự")]
    [Display(Name = "Mô tả")]
    public string? MoTa { get; set; }

    public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
}