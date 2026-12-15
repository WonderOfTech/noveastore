using System;
using System.Text;

namespace WebThoiTrang.Helpers
{
    public static class MatKhauHelper
    {
        // Hash BCrypt hợp lệ dùng để so sánh "giả" khi không tìm thấy tài khoản,
        // giúp thời gian phản hồi tương đương, không lộ tên đăng nhập có tồn tại hay không.
        private static readonly string HashGia = BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString("N"));

        public static string Bam(string matKhau)
        {
            if (string.IsNullOrEmpty(matKhau))
                throw new ArgumentException("Mật khẩu không được để trống.", nameof(matKhau));

            return BCrypt.Net.BCrypt.HashPassword(matKhau);
        }

        public static bool LaHashBCrypt(string matKhauTrongDb)
        {
            if (string.IsNullOrEmpty(matKhauTrongDb) || matKhauTrongDb.Length < 59)
                return false;

            return matKhauTrongDb.StartsWith("$2a$", StringComparison.Ordinal)
                || matKhauTrongDb.StartsWith("$2b$", StringComparison.Ordinal)
                || matKhauTrongDb.StartsWith("$2y$", StringComparison.Ordinal);
        }

        /// <summary>
        /// Chỉ chấp nhận hash BCrypt. Mật khẩu plaintext trong DB luôn bị từ chối ở đây;
        /// riêng luồng đăng nhập dùng <see cref="KiemTraVaNangCap"/> để chuyển dần sang hash.
        /// </summary>
        public static bool KiemTra(string matKhauNhap, string matKhauTrongDb)
        {
            if (string.IsNullOrEmpty(matKhauNhap) || !LaHashBCrypt(matKhauTrongDb))
                return false;

            try
            {
                return BCrypt.Net.BCrypt.Verify(matKhauNhap, matKhauTrongDb);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Dùng cho đăng nhập. Nếu DB còn lưu plaintext (dữ liệu cũ) và khớp thì trả về
        /// <paramref name="hashMoi"/> để nơi gọi lưu lại ngay — plaintext chỉ được chấp nhận
        /// đúng một lần rồi biến mất khỏi DB.
        /// </summary>
        public static bool KiemTraVaNangCap(string matKhauNhap, string matKhauTrongDb, out string hashMoi)
        {
            hashMoi = null;
            if (string.IsNullOrEmpty(matKhauNhap) || string.IsNullOrEmpty(matKhauTrongDb))
                return false;

            if (LaHashBCrypt(matKhauTrongDb))
                return KiemTra(matKhauNhap, matKhauTrongDb);

            if (!SoSanhThoiGianCoDinh(matKhauNhap, matKhauTrongDb))
                return false;

            hashMoi = Bam(matKhauNhap);
            return true;
        }

        /// <summary>
        /// Tốn thời gian như một lần kiểm tra BCrypt thật; gọi khi không tìm thấy tài khoản.
        /// </summary>
        public static void KiemTraGia(string matKhauNhap)
        {
            KiemTra(string.IsNullOrEmpty(matKhauNhap) ? "x" : matKhauNhap, HashGia);
        }

        // So sánh không dừng sớm ở ký tự khác đầu tiên, tránh dò mật khẩu theo thời gian.
        private static bool SoSanhThoiGianCoDinh(string a, string b)
        {
            byte[] x = Encoding.UTF8.GetBytes(a);
            byte[] y = Encoding.UTF8.GetBytes(b);
            int khac = x.Length ^ y.Length;
            for (int i = 0; i < x.Length && i < y.Length; i++)
                khac |= x[i] ^ y[i];
            return khac == 0;
        }
    }
}
