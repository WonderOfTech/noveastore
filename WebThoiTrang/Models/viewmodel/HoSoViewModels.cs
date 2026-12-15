using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebThoiTrang.Models.ViewModel
{
    // Form sửa hồ sơ cá nhân (khách hàng tự sửa)
    public class HoSoVM
    {
        // Chỉ để hiển thị, không cho sửa
        public string TenDangNhap { get; set; }
        public DateTime NgayTao { get; set; }
        public int SoDonHang { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
        [StringLength(100, ErrorMessage = "Họ và tên tối đa 100 ký tự")]
        [Display(Name = "Họ và tên")]
        public string HoVaTen { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        [RegularExpression(@"^[A-Za-z0-9._%+\-]+@[A-Za-z0-9\-]+(\.[A-Za-z0-9\-]+)*\.[A-Za-z]{2,}$", ErrorMessage = "Email phải có tên miền đầy đủ (ví dụ: ten@gmail.com)")]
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
    }

    public class DoiMatKhauVM
    {
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu hiện tại")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu hiện tại")]
        public string MatKhauCu { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải từ 6 ký tự trở lên")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu mới")]
        public string MatKhauMoi { get; set; }

        [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu mới")]
        [Compare("MatKhauMoi", ErrorMessage = "Mật khẩu xác nhận không khớp")]
        [DataType(DataType.Password)]
        [Display(Name = "Xác nhận mật khẩu mới")]
        public string XacNhanMatKhauMoi { get; set; }
    }

    // Một dòng trong "Đơn hàng của tôi"
    public class DonCuaToiItemVM
    {
        public int MaDonHang { get; set; }
        public DateTime NgayDatHang { get; set; }
        public decimal TongTien { get; set; }
        public string PhuongThucThanhToan { get; set; }
        public string TrangThaiThanhToan { get; set; }
        public string TrangThaiDonHang { get; set; }
        public int SoSanPham { get; set; }
    }

    public class DonCuaToiListVM
    {
        public List<DonCuaToiItemVM> Items { get; set; }
        public string TrangThai { get; set; }
        public int Trang { get; set; }
        public int TongTrang { get; set; }
        public int TongSoDon { get; set; }
        public Dictionary<string, int> DemTheoTrangThai { get; set; }
    }

    public class DonCuaToiChiTietVM
    {
        public DonHang Don { get; set; }
        public List<ChiTietDonHang> ChiTiets { get; set; }
        public bool CoTheHuy { get; set; }
    }
}
