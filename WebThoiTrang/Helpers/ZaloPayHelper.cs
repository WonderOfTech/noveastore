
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
            string maGiaoDich)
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
