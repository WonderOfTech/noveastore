using System;
using System.Linq;
using System.Web;
using System.Web.Security;
using WebThoiTrang.Models;

namespace WebThoiTrang.Helpers
{
    public static class AuthHelper
    {
        public const string VaiTroAdmin = "Admin";
        public const string VaiTroKhachHang = "KhachHang";

        public static void DangNhap(HttpResponseBase response, NguoiDung nguoiDung, bool ghiNho = false)
        {
            string hoTen = (nguoiDung.HoVaTen ?? "").Replace("|", " ").Trim();
            string vaiTro = string.IsNullOrWhiteSpace(nguoiDung.VaiTro) ? VaiTroKhachHang : nguoiDung.VaiTro.Trim();
            string userData = nguoiDung.MaNguoiDung + "|" + vaiTro + "|" + hoTen;

            int phutHetHan = ghiNho ? 60 * 24 * 7 : 60;
            var ticket = new FormsAuthenticationTicket(
                1,
                nguoiDung.TenDangNhap,
                DateTime.Now,
                DateTime.Now.AddMinutes(phutHetHan),
                ghiNho,
                userData,
                FormsAuthentication.FormsCookiePath
            );

            string encrypted = FormsAuthentication.Encrypt(ticket);
            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, encrypted)
            {
                HttpOnly = true,
                Path = FormsAuthentication.FormsCookiePath,
                Secure = FormsAuthentication.RequireSSL
            };

            if (ghiNho)
                cookie.Expires = ticket.Expiration;

            response.Cookies.Add(cookie);
        }

        public static void DangXuat()
        {
            FormsAuthentication.SignOut();
        }

        public static bool DaDangNhap()
        {
            var user = HttpContext.Current?.User;
            return user != null && user.Identity != null && user.Identity.IsAuthenticated;
        }

        public static string LayTenDangNhap()
        {
            return DaDangNhap() ? HttpContext.Current.User.Identity.Name : null;
        }

        public static int? LayMaNguoiDung()
        {
            var parts = TachUserData();
            if (parts != null && parts.Length >= 1 && int.TryParse(parts[0], out int ma))
                return ma;
            return null;
        }

        public static string LayVaiTro()
        {
            var parts = TachUserData();
            if (parts != null && parts.Length >= 2 && !string.IsNullOrWhiteSpace(parts[1]))
                return parts[1];
            return null;
        }

        public static string LayHoVaTen()
        {
            var parts = TachUserData();
            if (parts != null && parts.Length >= 3 && !string.IsNullOrWhiteSpace(parts[2]))
                return parts[2];
            return LayTenDangNhap();
        }

        public static bool LaAdmin()
        {
            return DaDangNhap() && HttpContext.Current.User.IsInRole(VaiTroAdmin);
        }

        public static NguoiDung LayNguoiDungHienTai(WebThoiTrangEntities db)
        {
            if (db == null || !DaDangNhap()) return null;

            int? ma = LayMaNguoiDung();
            NguoiDung nd = ma.HasValue
                ? db.NguoiDungs.Find(ma.Value)
                : db.NguoiDungs.FirstOrDefault(u => u.TenDangNhap == LayTenDangNhap());

            if (nd == null || !nd.TrangThai) return null;
            return nd;
        }

        private static string[] TachUserData()
        {
            if (!DaDangNhap()) return null;
            var identity = HttpContext.Current.User.Identity as FormsIdentity;
            if (identity == null || identity.Ticket == null || string.IsNullOrEmpty(identity.Ticket.UserData))
                return null;

            return identity.Ticket.UserData.Split('|');
        }
    }
}