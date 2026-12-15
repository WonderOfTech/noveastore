using System;
using System.Runtime.Caching;

namespace WebThoiTrang.Helpers
{
    /// <summary>
    /// Chống dò mật khẩu: tối đa 5 lần đăng nhập sai trong 15 phút cho mỗi cặp
    /// (tên đăng nhập, IP). Lưu trong bộ nhớ nên không cần cột DB; khởi động lại
    /// ứng dụng thì bộ đếm về 0 — chấp nhận được cho một máy chủ đơn.
    /// </summary>
    public static class GioiHanDangNhapHelper
    {
        public const int SoLanSaiToiDa = 5;
        public static readonly TimeSpan ThoiGianCua = TimeSpan.FromMinutes(15);

        public const string ThongBaoBiChan =
            "Bạn đã đăng nhập sai quá nhiều lần. Vui lòng thử lại sau 15 phút.";

        private static readonly MemoryCache BoNho = new MemoryCache("GioiHanDangNhap");

        private class BoDem
        {
            public int SoLanSai;
            public DateTimeOffset HetHan;
        }

        public static bool DangBiChan(string tenDangNhap, string ip)
        {
            var boDem = BoNho.Get(TaoKhoa(tenDangNhap, ip)) as BoDem;
            if (boDem == null) return false;

            lock (boDem)
            {
                return boDem.SoLanSai >= SoLanSaiToiDa && boDem.HetHan > DateTimeOffset.UtcNow;
            }
        }

        public static void GhiNhanThatBai(string tenDangNhap, string ip)
        {
            string khoa = TaoKhoa(tenDangNhap, ip);
            var moi = new BoDem { HetHan = DateTimeOffset.UtcNow.Add(ThoiGianCua) };
            var boDem = (BoNho.AddOrGetExisting(khoa, moi, moi.HetHan) as BoDem) ?? moi;

            lock (boDem)
            {
                boDem.SoLanSai++;
                if (boDem.SoLanSai == SoLanSaiToiDa)
                {
                    // Đủ số lần sai: khóa trọn 15 phút kể từ lần sai cuối.
                    boDem.HetHan = DateTimeOffset.UtcNow.Add(ThoiGianCua);
                    BoNho.Set(khoa, boDem, boDem.HetHan);
                }
            }
        }

        public static void XoaBoDem(string tenDangNhap, string ip)
        {
            BoNho.Remove(TaoKhoa(tenDangNhap, ip));
        }

        private static string TaoKhoa(string tenDangNhap, string ip)
        {
            return (tenDangNhap ?? "").Trim().ToLowerInvariant() + "|" + (ip ?? "");
        }
    }
}
