using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using WebThoiTrang.Models;

namespace WebThoiTrang.Areas.Admin.Models
{
    public class NguoiDungItemVM
    {
        public int MaNguoiDung { get; set; }
        public string TenDangNhap { get; set; }
        public string HoVaTen { get; set; }
        public string Email { get; set; }
        public string SoDienThoai { get; set; }
        public string VaiTro { get; set; }
        public bool TrangThai { get; set; }
        public DateTime NgayTao { get; set; }
        public int SoDonHang { get; set; }
    }

    public class NguoiDungListVM
    {
        public List<NguoiDungItemVM> Items { get; set; }
        public string TuKhoa { get; set; }
        public string VaiTro { get; set; }
        public string TrangThai { get; set; }      // "hoatdong" | "khoa" | null
        public int Trang { get; set; }
        public int TongTrang { get; set; }
        public int TongSo { get; set; }
        public int SoAdmin { get; set; }
        public int SoKhachHang { get; set; }
        public int SoBiKhoa { get; set; }
        public int? MaNguoiDungHienTai { get; set; }
    }

    public class NguoiDungChiTietVM
    {
        public NguoiDung NguoiDung { get; set; }
        public bool LaChinhMinh { get; set; }
        public bool LaAdminCuoiCung { get; set; }
        public int SoDonHang { get; set; }
        public decimal TongChiTieu { get; set; }
        public List<DonHangItemVM> DonGanDay { get; set; }
    }

    public class TaoNguoiDungVM
    {
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Tên đăng nhập từ 3 đến 50 ký tự")]
        [RegularExpression(@"^[A-Za-z0-9_.\-]+$", ErrorMessage = "Chỉ gồm chữ không dấu, số, dấu chấm, gạch ngang, gạch dưới")]
        [Display(Name = "Tên đăng nhập")]
        public string TenDangNhap { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải từ 6 ký tự trở lên")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string MatKhau { get; set; }

        [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu")]
        [System.ComponentModel.DataAnnotations.Compare("MatKhau", ErrorMessage = "Mật khẩu xác nhận không khớp")]
        [DataType(DataType.Password)]
        [Display(Name = "Xác nhận mật khẩu")]
        public string XacNhanMatKhau { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
        [StringLength(100, ErrorMessage = "Họ và tên tối đa 100 ký tự")]
        [Display(Name = "Họ và tên")]
        public string HoVaTen { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        [StringLength(100, ErrorMessage = "Email tối đa 100 ký tự")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [StringLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự")]
        [RegularExpression(@"^[0-9+\-\s]{8,20}$", ErrorMessage = "Số điện thoại không hợp lệ")]
        [Display(Name = "Số điện thoại")]
        public string SoDienThoai { get; set; }

        [StringLength(255, ErrorMessage = "Địa chỉ tối đa 255 ký tự")]
        [Display(Name = "Địa chỉ")]
        public string DiaChi { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn vai trò")]
        [Display(Name = "Vai trò")]
        public string VaiTro { get; set; }
    }
}
