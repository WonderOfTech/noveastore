using System.Collections.Generic;

namespace WebThoiTrang.Models.ViewModel
{
    public class AnhChiTietVM
    {
        public string DuongDan { get; set; }
        public string MauSac { get; set; }     // null = ảnh dùng chung cho mọi màu
    }

    public class BienTheChiTietVM
    {
        public int MaBienThe { get; set; }
        public string KichCo { get; set; }
        public string MauSac { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuongTon { get; set; }
    }

    public class SanPhamLienQuanVM
    {
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public string HinhAnh { get; set; }
        public decimal? GiaTu { get; set; }
    }

    public class SanPhamChiTietVM
    {
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public string MoTa { get; set; }
        public int MaDanhMuc { get; set; }
        public string TenDanhMuc { get; set; }
        public string HinhAnhDaiDien { get; set; }

        public List<AnhChiTietVM> Anhs { get; set; }
        public List<BienTheChiTietVM> BienThes { get; set; }
        public List<string> MauSacs { get; set; }     // theo thứ tự xuất hiện
        public List<string> KichCos { get; set; }     // theo thứ tự XS, S, M, L...
        public List<SanPhamLienQuanVM> LienQuan { get; set; }

        public decimal? GiaThapNhat { get; set; }
        public decimal? GiaCaoNhat { get; set; }
        public int TongTon { get; set; }
    }
}
