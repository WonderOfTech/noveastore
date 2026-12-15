using System;
using System.IO;
using System.Linq;

namespace WebThoiTrang.Models.ViewModel
{
    /// <summary>
    /// Dữ liệu hiển thị cho partial <c>_TheSanPham</c> (thẻ sản phẩm dùng chung).
    /// Tạo thủ công hoặc dùng <see cref="Tu(SanPham)"/> để dựng từ entity.
    /// </summary>
    public class TheSanPhamVM
    {
        private const int SoNgayLaMoi = 30;

        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; }

        /// <summary>Đường dẫn ảnh dạng "~/Content/images/sanpham/xxx.jpg" (chưa qua Url.Content).</summary>
        public string AnhDaiDien { get; set; }

        public decimal GiaBan { get; set; }

        /// <summary>Giá gốc để gạch ngang; chỉ hiện khi lớn hơn <see cref="GiaBan"/>.</summary>
        public decimal? GiaGoc { get; set; }

        public string TenDanhMuc { get; set; }
        public bool LaMoi { get; set; }
        public bool HetHang { get; set; }

        public bool CoGiamGia
        {
            get { return GiaGoc.HasValue && GiaGoc.Value > GiaBan && GiaBan > 0; }
        }

        public int PhanTramGiam
        {
            get
            {
                if (!CoGiamGia) return 0;
                return (int)Math.Round((double)((GiaGoc.Value - GiaBan) / GiaGoc.Value) * 100);
            }
        }

        /// <summary>Dựng từ entity SanPham (an toàn khi thiếu biến thể/danh mục).</summary>
        public static TheSanPhamVM Tu(SanPham sp)
        {
            if (sp == null) return null;

            var bienTheDangBan = (sp.BienTheSanPhams ?? Enumerable.Empty<BienTheSanPham>())
                .Where(b => b.TrangThai)
                .ToList();

            string tenAnh = Path.GetFileName((sp.HinhAnhDaiDien ?? "").Trim().Replace("\\", "/"));
            string tenFile;
            if (string.IsNullOrWhiteSpace(tenAnh))
                tenFile = "sp" + sp.MaSanPham + ".jpg";
            else
                tenFile = tenAnh.StartsWith("sp", StringComparison.OrdinalIgnoreCase) ? tenAnh : "sp" + tenAnh;

            return new TheSanPhamVM
            {
                MaSanPham = sp.MaSanPham,
                TenSanPham = sp.TenSanPham,
                AnhDaiDien = "~/Content/images/sanpham/" + tenFile,
                GiaBan = bienTheDangBan.Any() ? bienTheDangBan.Min(b => b.GiaBan) : 0m,
                TenDanhMuc = sp.DanhMuc != null ? sp.DanhMuc.TenDanhMuc : null,
                LaMoi = sp.NgayTao >= DateTime.Now.AddDays(-SoNgayLaMoi),
                HetHang = !bienTheDangBan.Any(b => b.SoLuongTon > 0)
            };
        }
    }
}
