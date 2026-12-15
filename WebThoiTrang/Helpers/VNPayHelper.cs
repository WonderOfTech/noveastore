using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace WebThoiTrang.Helpers
{
    public static class VNPayHelper
    {
        private const string DefaultSandboxUrl =
            "https://sandbox.vnpaytest.vn/paymentv2/vpcpay.html";

        private static string TmnCode =>
            ConfigurationManager.AppSettings["VnpTmnCode"];

        private static string HashSecret =>
            ConfigurationManager.AppSettings["VnpHashSecret"];

        private static string PaymentUrl
        {
            get
            {
                string url = ConfigurationManager.AppSettings["VnpUrl"];
                return string.IsNullOrWhiteSpace(url) ? DefaultSandboxUrl : url.Trim();
            }
        }

        public static bool DaCauHinh()
        {
            return !string.IsNullOrWhiteSpace(TmnCode)
                && !string.IsNullOrWhiteSpace(HashSecret);
        }

        public static string TaoUrlThanhToan(
            int maDonHang,
            decimal tongTien,
            string returnUrl,
            string ipAddress)
        {
            if (!DaCauHinh())
                throw new InvalidOperationException(
                    "Chưa cấu hình VnpTmnCode và VnpHashSecret.");

            DateTime gioVN = DateTime.UtcNow.AddHours(7);
            long soTienNhan100 = (long)Math.Round(tongTien, 0) * 100L;
            string txnRef = maDonHang + "_" + gioVN.ToString("yyyyMMddHHmmss");
            string ip = ChuanHoaIp(ipAddress);

            var vnpParams = new SortedList<string, string>(StringComparer.Ordinal)
            {
                { "vnp_Amount", soTienNhan100.ToString(CultureInfo.InvariantCulture) },
                { "vnp_Command", "pay" },
                { "vnp_CreateDate", gioVN.ToString("yyyyMMddHHmmss") },
                { "vnp_CurrCode", "VND" },
                { "vnp_IpAddr", ip },
                { "vnp_Locale", "vn" },
                { "vnp_OrderInfo", "Thanh toan don hang " + maDonHang },
                { "vnp_OrderType", "other" },
                { "vnp_ReturnUrl", returnUrl },
                { "vnp_TmnCode", TmnCode.Trim() },
                { "vnp_TxnRef", txnRef },
                { "vnp_Version", "2.1.0" }
            };

            string queryString = TaoChuoiQuery(vnpParams);
            string secureHash = TaoHmacSha512(HashSecret.Trim(), queryString);

            return PaymentUrl + "?" + queryString + "&vnp_SecureHash=" + secureHash;
        }

        public static bool XacThucChuKy(
            NameValueCollection query,
            out int maDonHang,
            out string responseCode,
            out string transactionStatus,
            out long soTienVnd)
        {
            maDonHang = 0;
            responseCode = "";
            transactionStatus = "";
            soTienVnd = 0;

            if (!DaCauHinh() || query == null)
                return false;

            string receivedHash = query["vnp_SecureHash"];
            if (string.IsNullOrWhiteSpace(receivedHash))
                return false;

            var vnpParams = new SortedList<string, string>(StringComparer.Ordinal);
            foreach (string key in query.AllKeys)
            {
                if (string.IsNullOrEmpty(key) || !key.StartsWith("vnp_", StringComparison.Ordinal))
                    continue;
                if (string.Equals(key, "vnp_SecureHash", StringComparison.Ordinal) ||
                    string.Equals(key, "vnp_SecureHashType", StringComparison.Ordinal))
                    continue;

                string val = query[key];
                if (!string.IsNullOrEmpty(val))
                    vnpParams[key] = val;
            }

            string rawData = TaoChuoiQuery(vnpParams);
            string expectedHash = TaoHmacSha512(HashSecret.Trim(), rawData);

            if (!string.Equals(expectedHash, receivedHash, StringComparison.OrdinalIgnoreCase))
                return false;

            responseCode = query["vnp_ResponseCode"] ?? "";
            transactionStatus = query["vnp_TransactionStatus"] ?? "";

            string txnRef = query["vnp_TxnRef"] ?? "";
            string maDonText = txnRef.Split('_')[0];
            int.TryParse(maDonText, out maDonHang);

            long amountNhan100;
            if (long.TryParse(query["vnp_Amount"], out amountNhan100))
                soTienVnd = amountNhan100 / 100L;

            return maDonHang > 0;
        }

        private static string TaoChuoiQuery(SortedList<string, string> data)
        {
            var sb = new StringBuilder();
            foreach (var kv in data)
            {
                if (string.IsNullOrEmpty(kv.Value)) continue;
                if (sb.Length > 0) sb.Append('&');
                sb.Append(WebUtility.UrlEncode(kv.Key));
                sb.Append('=');
                sb.Append(WebUtility.UrlEncode(kv.Value));
            }
            return sb.ToString();
        }

        private static string TaoHmacSha512(string key, string inputData)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] inputBytes = Encoding.UTF8.GetBytes(inputData);
            using (var hmac = new HMACSHA512(keyBytes))
            {
                byte[] hashValue = hmac.ComputeHash(inputBytes);
                var sb = new StringBuilder(hashValue.Length * 2);
                foreach (byte b in hashValue)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private static string ChuanHoaIp(string ip)
        {
            if (string.IsNullOrWhiteSpace(ip) || ip == "::1")
                return "127.0.0.1";
            return ip.Trim();
        }
    }
}
