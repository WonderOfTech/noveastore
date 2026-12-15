using System;
using PagedList;

namespace WebThoiTrang.Models.ViewModel
{
    /// <summary>Dữ liệu cho partial <c>_PhanTrang</c>. <see cref="TaoUrl"/> nhận số trang, trả về URL của trang đó.</summary>
    public class PhanTrangVM
    {
        public int TrangHienTai { get; set; }
        public int TongSoTrang { get; set; }
        public Func<int, string> TaoUrl { get; set; }

        /// <summary>Số nút trang hiển thị quanh trang hiện tại (mặc định 5).</summary>
        public int SoTrangHienThi { get; set; } = 5;

        public static PhanTrangVM Tu(IPagedList danhSach, Func<int, string> taoUrl)
        {
            if (danhSach == null) throw new ArgumentNullException(nameof(danhSach));
            return new PhanTrangVM
            {
                TrangHienTai = danhSach.PageNumber,
                TongSoTrang = danhSach.PageCount,
                TaoUrl = taoUrl
            };
        }
    }
}
