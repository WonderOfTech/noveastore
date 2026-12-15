
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace WebThoiTrang.Helpers
{
    public static class ZaloPayHelper
    {
        private const string CreateUrl =
            "https://sb-openapi.zalopay.vn/v2/create";

        private const string QueryUrl =
            "https://sb-openapi.zalopay.vn/v2/query";

        private static string AppId =>
            ConfigurationManager.AppSettings["ZaloPayAppId"];

        private static string Key1 =>
            ConfigurationManager.AppSettings["ZaloPayKey1"];

        // Key2 chỉ dùng để xác thực callback ZaloPay gửi về
        private static string Key2 =>
            ConfigurationManager.AppSettings["ZaloPayKey2"];

        // ZaloPay cho phép link sống từ 5 phút; giữ tối đa 15 phút như trước
        private const int ThoiHanToiThieuGiay = 300;
        private const int ThoiHanToiDaGiay = 900;

        // Khóa Session lưu mã giao dịch / URL QR của một đơn (dùng chung GioHang và ThanhToan)
        public static string KhoaSession(int maDonHang)
        {
            return "ZaloPay_" + maDonHang;
        }

        // app_trans_id có dạng yyMMdd_maDonHang_xxxxxxxx (xem TaoMaGiaoDich)
        public static int LayMaDonHang(string maGiaoDich)
        {
            string[] phan = (maGiaoDich ?? "").Split('_');
            int maDonHang;
            return phan.Length >= 2 && int.TryParse(phan[1], out maDonHang)
                ? maDonHang : 0;
        }

        public static bool LaAppIdCuaShop(string appId)
        {
            return !string.IsNullOrWhiteSpace(AppId) &&
                   string.Equals(AppId.Trim(), (appId ?? "").Trim(), StringComparison.Ordinal);
        }

        // Callback: mac = HMAC-SHA256(Key2, data), data là chuỗi JSON nguyên văn ZaloPay gửi
        public static bool XacThucCallback(string data, string mac)
        {
            if (string.IsNullOrWhiteSpace(Key2) ||
                string.IsNullOrEmpty(data) ||
                string.IsNullOrWhiteSpace(mac))
                return false;

            string macDung = TaoChuKy(data, Key2.Trim());
            return VNPayHelper.SoSanhChuKy(macDung, mac.Trim().ToLowerInvariant());
        }

        private static string KiemTraCauHinh()
        {
            if (string.IsNullOrWhiteSpace(AppId) ||
                string.IsNullOrWhiteSpace(Key1) ||
                !int.TryParse(AppId, out _))
            {
                throw new InvalidOperationException(
                    "Chưa cấu hình ZaloPay Sandbox trong Web.config.");
            }

            return AppId;
        }

        public static string TaoMaGiaoDich(int maDonHang)
        {
            DateTime gioVN = DateTime.UtcNow.AddHours(7);

            return gioVN.ToString("yyMMdd") + "_" +
                   maDonHang + "_" +
                   Guid.NewGuid().ToString("N").Substring(0, 8);
        }

        public static string TaoChuKy(string data, string key)
        {
            using (var hmac = new HMACSHA256(
                Encoding.UTF8.GetBytes(key)))
            {
                byte[] hash = hmac.ComputeHash(
                    Encoding.UTF8.GetBytes(data));

                return BitConverter.ToString(hash)
                    .Replace("-", "")
                    .ToLowerInvariant();
            }
        }

        public static async Task<JObject> TaoThanhToan(
            int maDonHang,
            int maKhach,
            decimal tongTien,
            string maGiaoDich,
            string callbackUrl,
            TimeSpan thoiGianConLai)
        {
            KiemTraCauHinh();

            if (tongTien <= 0 ||
                tongTien != decimal.Truncate(tongTien))
            {
                throw new ArgumentException(
                    "Số tiền thanh toán không hợp lệ.");
            }

            long amount = checked((long)tongTien);

            long appTime = DateTimeOffset.UtcNow
                .ToUnixTimeMilliseconds();

            string appUser = maKhach.ToString();
            string embedData = "{}";
            string item = "[]";

            int thoiHanGiay = (int)Math.Min(
                ThoiHanToiDaGiay,
                Math.Max(ThoiHanToiThieuGiay, thoiGianConLai.TotalSeconds));

            string data = string.Join("|",
                AppId,
                maGiaoDich,
                appUser,
                amount.ToString(CultureInfo.InvariantCulture),
                appTime.ToString(CultureInfo.InvariantCulture),
                embedData,
                item);

            var values = new Dictionary<string, string>
            {
                { "app_id", AppId },
                { "app_user", appUser },
                { "app_trans_id", maGiaoDich },
                { "app_time", appTime.ToString(CultureInfo.InvariantCulture) },
                { "amount", amount.ToString(CultureInfo.InvariantCulture) },
                { "description", "NOVEASTORE - Don hang " + maDonHang },
                { "bank_code", "zalopayapp" },
                { "embed_data", embedData },
                { "item", item },
                { "expire_duration_seconds", thoiHanGiay.ToString(CultureInfo.InvariantCulture) },
                { "callback_url", callbackUrl },
                { "mac", TaoChuKy(data, Key1) }
            };

            using (var client = new HttpClient())
            using (var content = new FormUrlEncodedContent(values))
            {
                client.Timeout = TimeSpan.FromSeconds(20);

                var response = await client.PostAsync(
                    CreateUrl, content);

                response.EnsureSuccessStatusCode();

                string json = await response.Content
                    .ReadAsStringAsync();

                return JObject.Parse(json);
            }
        }

        public static async Task<JObject> KiemTraThanhToan(
            string maGiaoDich)
        {
            KiemTraCauHinh();

            string data = AppId + "|" +
                          maGiaoDich + "|" + Key1;

            var values = new Dictionary<string, string>
            {
                { "app_id", AppId },
                { "app_trans_id", maGiaoDich },
                { "mac", TaoChuKy(data, Key1) }
            };

            using (var client = new HttpClient())
            using (var content = new FormUrlEncodedContent(values))
            {
                client.Timeout = TimeSpan.FromSeconds(20);

                var response = await client.PostAsync(
                    QueryUrl, content);

                response.EnsureSuccessStatusCode();

                string json = await response.Content
                    .ReadAsStringAsync();

                return JObject.Parse(json);
            }
        }
    }
}
