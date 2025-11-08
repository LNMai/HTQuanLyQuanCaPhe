using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HTQuanLyQuanCaPhe.Models;

public partial class NhanVien
{

    [Key]
    [Display(Name = "Mã nhân viên")]
    public int MaNv { get; set; }

    [Required(ErrorMessage = "Họ tên nhân viên không được để trống.")]
    [StringLength(100, ErrorMessage = "Họ tên không được vượt quá 100 ký tự.")]
    [Display(Name = "Họ tên")]
    public string HoTen { get; set; } = null!;

    [Display(Name = "Số điện thoại")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
    [StringLength(15, ErrorMessage = "Số điện thoại tối đa 15 ký tự.")]
    public string? Sdt { get; set; }

    [Display(Name = "Email")]
    [EmailAddress(ErrorMessage = "Địa chỉ email không hợp lệ.")]
    [StringLength(100, ErrorMessage = "Email không được vượt quá 100 ký tự.")]
    public string? Email { get; set; }

    [Display(Name = "Số CCCD")]
    [StringLength(12, MinimumLength = 9, ErrorMessage = "CCCD phải từ 9 đến 12 chữ số.")]
    [RegularExpression(@"^\d{9,12}$", ErrorMessage = "CCCD chỉ được chứa các chữ số.")]
    public string? SoCccd { get; set; }

    [Display(Name = "Số tài khoản ngân hàng")]
    [StringLength(20, ErrorMessage = "Số tài khoản không được vượt quá 20 ký tự.")]
    [RegularExpression(@"^\d{8,20}$", ErrorMessage = "Số tài khoản chỉ được chứa chữ số.")]
    public string? SoTknh { get; set; }

    [Display(Name = "Tên ngân hàng")]
    [StringLength(100, ErrorMessage = "Tên ngân hàng không được vượt quá 100 ký tự.")]
    public string? TaiKhoanNh { get; set; }

    [Display(Name = "Mã tài khoản đăng nhập")]
    public int? MaTk { get; set; }

    public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();

    public virtual TaiKhoan? MaTkNavigation { get; set; }
}
