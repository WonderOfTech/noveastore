using System;
using System.Collections.Generic;
using WebThoiTrang.Models;

namespace WebThoiTrang.Areas.Admin.Models
{
    public class DonHangItemVM
    {
        public int MaDonHang { get; set; }
        public string TenNguoiNhan { get; set; }
        public string SoDienThoaiNhan { get; set; }
        public DateTime NgayDatHang { get; set; }
        public decimal TongTien { get; set; }
        public string PhuongThucThanhToan { get; set; }
        public string TrangThaiThanhToan { get; set; }
        public string TrangThaiDonHang { get; set; }
        public int SoSanPham { get; set; }
    }

    public class DonHangListVM
    {
        public List<DonHangItemVM> Items { get; set; }
        public string TuKhoa { get; set; }
        public string TrangThai { get; set; }
        public int Trang { get; set; }
        public int TongTrang { get; set; }
        public int TongSoDon { get; set; }
        public Dictionary<string, int> DemTheoTrangThai { get; set; }
    }

    public class DonHangChiTietVM
    {
        public DonHang Don { get; set; }
        public string TenTaiKhoan { get; set; }
        public List<ChiTietDonHang> ChiTiets { get; set; }
        public string[] CoTheChuyen { get; set; }
    }
}
