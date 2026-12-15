using System;
using System.Collections.Generic;

namespace WebThoiTrang.Areas.Admin.Models
{
    // Một đơn hàng hiển thị trong bảng "Đơn mới nhất"
    public class TongQuanDonVM
    {
        public int MaDonHang { get; set; }
        public string TenNguoiNhan { get; set; }
        public DateTime NgayDatHang { get; set; }
        public decimal TongTien { get; set; }
        public string TrangThaiDonHang { get; set; }
    }

    // Một biến thể sắp hết hàng
    public class TongQuanSapHetVM
    {
        public int MaBienThe { get; set; }
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public string MauSac { get; set; }
        public string KichCo { get; set; }
        public int SoLuongTon { get; set; }
    }

    // Một sản phẩm trong top bán chạy
    public class TongQuanBanChayVM
    {
        public string TenSanPham { get; set; }
        public int SoLuongBan { get; set; }
        public decimal DoanhThu { get; set; }
    }

    // Một cột trong biểu đồ 7 ngày
    public class TongQuanNgayVM
    {
        public DateTime Ngay { get; set; }
        public int SoDon { get; set; }
        public decimal GiaTri { get; set; }
    }

    public class TongQuanVM
    {
        // Thẻ số liệu
        public decimal DoanhThu { get; set; }          // tổng tiền các đơn "Đã giao"
        public decimal DoanhThuThangNay { get; set; }  // đơn "Đã giao" đặt trong tháng này
        public int TongSoDon { get; set; }
        public int SoSanPhamDangBan { get; set; }
        public int TongSoSanPham { get; set; }
        public int SoKhachHang { get; set; }
        public int SoTaiKhoanBiKhoa { get; set; }
        public int SoBienTheSapHet { get; set; }
        public int NguongSapHet { get; set; }

        // Số đơn theo từng trạng thái (đã gộp "Chờ xử lý" cũ vào "Chờ xác nhận")
        public Dictionary<string, int> DemTheoTrangThai { get; set; }

        public List<TongQuanNgayVM> BayNgay { get; set; }
        public List<TongQuanDonVM> DonMoiNhat { get; set; }
        public List<TongQuanSapHetVM> SapHetHang { get; set; }
        public List<TongQuanBanChayVM> BanChay { get; set; }
    }
}
