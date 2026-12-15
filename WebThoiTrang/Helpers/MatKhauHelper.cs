using System;

namespace WebThoiTrang.Helpers
{
    public static class MatKhauHelper
    {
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

        public static bool KiemTra(string matKhauNhap, string matKhauTrongDb)
        {
            if (string.IsNullOrEmpty(matKhauNhap) || string.IsNullOrEmpty(matKhauTrongDb))
                return false;

            if (LaHashBCrypt(matKhauTrongDb))
            {
                try
                {
                    return BCrypt.Net.BCrypt.Verify(matKhauNhap, matKhauTrongDb);
                }
                catch
                {
                    return false;
                }
            }

            return string.Equals(matKhauNhap, matKhauTrongDb, StringComparison.Ordinal);
        }
    }
}