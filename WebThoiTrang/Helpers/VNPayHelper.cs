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
    // Kết quả đọc phản hồi VNPay (trang return trên trình duyệt hoặc IPN gọi từ máy chủ VNPay)
    public class PhanHoiVNPay
    {
        public bool ChuKyHopLe { get; set; }
        public int MaDonHang { get; set; }
        public string ResponseCode { get; set; }
        public string TransactionStatus { get; set; }

        // vnp_Amount = số tiền VND x 100
        public long SoTienNhan100 { get; set; }

        public bool ThanhCong
        {
            get { return ResponseCode == "00" && TransactionStatus == "00"; }
        }
    }

    public static class VNPayHelper
    {
        private const string DefaultSandboxUrl =
            "https://sandbox.vnpaytest.vn/paymentv2/vpcpay.html";

        // VNPay mặc định giữ link thanh toán 15 phút
        private const int SoPhutLinkThanhToan = 15;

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

        // VNPay so sánh số tiền theo đơn vị x100, làm tròn VND giống lúc tạo URL
        public static long QuyDoiSoTien(decimal tongTien)
        {
            return (long)Math.Round(tongTien, 0) * 100L;
        }

        // hanThanhToan: giờ máy chủ; link VNPay hết hạn sớm hơn để không nhận tiền cho đơn đã bị tự hủy
        public static string TaoUrlThanhToan(
            int maDonHang,
            decimal tongTien,
            string returnUrl,
            string ipAddress,
            DateTime hanThanhToan)
        {
            if (!DaCauHinh())
                throw new InvalidOperationException(
                    "Chưa cấu hình VnpTmnCode và VnpHashSecret.");

            DateTime gioVN = DateTime.UtcNow.AddHours(7);
            DateTime hetHanVN = hanThanhToan.ToUniversalTime().AddHours(7);
            if (hetHanVN > gioVN.AddMinutes(SoPhutLinkThanhToan))
                hetHanVN = gioVN.AddMinutes(SoPhutLinkThanhToan);

            long soTienNhan100 = QuyDoiSoTien(tongTien);
            string txnRef = maDonHang + "_" + gioVN.ToString("yyyyMMddHHmmss");
            string ip = ChuanHoaIp(ipAddress);

            var vnpParams = new SortedList<string, string>(StringComparer.Ordinal)
            {
                { "vnp_Amount", soTienNhan100.ToString(CultureInfo.InvariantCulture) },
                { "vnp_Command", "pay" },
                { "vnp_CreateDate", gioVN.ToString("yyyyMMddHHmmss") },
                { "vnp_CurrCode", "VND" },
                { "vnp_ExpireDate", hetHanVN.ToString("yyyyMMddHHmmss") },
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

        // Dùng chung cho VNPayReturn và VNPayIpn: kiểm chữ ký trước, rồi mới đọc mã đơn / số tiền
        public static PhanHoiVNPay DocPhanHoi(NameValueCollection query)
        {
            var kq = new PhanHoiVNPay
            {
                ResponseCode = "",
                TransactionStatus = ""
            };

            if (!DaCauHinh() || query == null)
                return kq;

            string receivedHash = query["vnp_SecureHash"];
            if (string.IsNullOrWhiteSpace(receivedHash))
                return kq;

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

            if (!SoSanhChuKy(expectedHash, receivedHash.Trim().ToLowerInvariant()))
                return kq;

            kq.ChuKyHopLe = true;
            kq.ResponseCode = query["vnp_ResponseCode"] ?? "";
            kq.TransactionStatus = query["vnp_TransactionStatus"] ?? "";

            string txnRef = query["vnp_TxnRef"] ?? "";
            int maDonHang;
            if (int.TryParse(txnRef.Split('_')[0], out maDonHang))
                kq.MaDonHang = maDonHang;

            long amountNhan100;
            if (long.TryParse(query["vnp_Amount"], out amountNhan100))
                kq.SoTienNhan100 = amountNhan100;

            return kq;
        }

        // So sánh thời gian hằng để không lộ chữ ký qua thời gian phản hồi
        internal static bool SoSanhChuKy(string a, string b)
        {
            if (a == null || b == null || a.Length != b.Length)
                return false;

            int khac = 0;
            for (int i = 0; i < a.Length; i++)
                khac |= a[i] ^ b[i];
            return khac == 0;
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
