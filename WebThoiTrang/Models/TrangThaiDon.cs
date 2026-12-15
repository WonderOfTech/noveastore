using System.Linq;

namespace WebThoiTrang.Models
{
    // Bộ trạng thái đơn hàng dùng chung cho cả trang khách (đặt hàng) và trang Admin
    public static class TrangThaiDon
    {
        public const string ChoXacNhan = "Chờ xác nhận";
        public const string DangGiao = "Đang giao";
        public const string DaGiao = "Đã giao";
        public const string DaHuy = "Đã hủy";

        // Giá trị mặc định cũ trong DB, được coi như "Chờ xác nhận"
        public const string ChoXuLyCu = "Chờ xử lý";

        public static readonly string[] TatCa = { ChoXacNhan, DangGiao, DaGiao, DaHuy };

        public static string ChuanHoa(string trangThai)
        {
            return trangThai == ChoXuLyCu ? ChoXacNhan : trangThai;
        }

        // Luồng hợp lệ: Chờ xác nhận -> Đang giao -> Đã giao; được hủy khi chưa giao xong
        public static string[] CoTheChuyen(string hienTai)
        {
            switch (ChuanHoa(hienTai))
            {
                case ChoXacNhan: return new[] { DangGiao, DaHuy };
                case DangGiao: return new[] { DaGiao, DaHuy };
                default: return new string[0];
            }
        }

        public static bool HopLe(string hienTai, string moi)
        {
            return CoTheChuyen(hienTai).Contains(moi);
        }

        // Màu badge Bootstrap 5 cho từng trạng thái
        public static string MauBadge(string trangThai)
        {
            switch (ChuanHoa(trangThai))
            {
                case ChoXacNhan: return "bg-warning text-dark";
                case DangGiao: return "bg-info text-dark";
                case DaGiao: return "bg-success";
                case DaHuy: return "bg-secondary";
                default: return "bg-light text-dark border";
            }
        }
    }
}
