using System;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using Newtonsoft.Json.Linq;
using QRCoder;
using WebThoiTrang.Helpers;
using WebThoiTrang.Models;

namespace WebThoiTrang.Controllers
{
    // Thanh toán online cho đơn đã tạo ở GioHang/DatHang: VNPay, ZaloPay, chuyển khoản VietQR.
    // VNPayIpn và ZaloPayCallback do máy chủ cổng thanh toán gọi: ẩn danh, không anti-forgery,
    // tin tưởng nhờ chữ ký (VnpHashSecret / ZaloPayKey2).
    public class ThanhToanController : Controller
    {
        private const string ViewGioHang = "~/Views/giohang/";

        private readonly WebThoiTrangEntities db = new WebThoiTrangEntities();

        // Giống GioHangController: chưa đăng nhập thì về Trang chủ, mở popup đăng nhập rồi quay lại.
        // Action [AllowAnonymous] (IPN/callback) bỏ qua bước này.
        protected override void OnAuthorization(AuthorizationContext filterContext)
        {
            bool anDanh = filterContext.ActionDescriptor
                .IsDefined(typeof(AllowAnonymousAttribute), true);

            if (!anDanh && !AuthHelper.DaDangNhap())
            {
                string quayLai = Request.HttpMethod == "GET"
                    ? Request.RawUrl
                    : Url.Action("DonHang", "HoSo");

                filterContext.Result = RedirectToAction("Index", "Home",
                    new { auth = "login", returnUrl = quayLai });
                return;
            }
            base.OnAuthorization(filterContext);
        }

        private DonHang TimDonCuaKhach(int? maDonHang)
        {
            int? maKhach = AuthHelper.LayMaNguoiDung();
            if (!maKhach.HasValue || !maDonHang.HasValue)
                return null;

            return db.DonHangs.FirstOrDefault(x =>
                x.MaDonHang == maDonHang.Value &&
                x.MaNguoiDung == maKhach.Value);
        }

        private ActionResult VeChiTietDon(int maDonHang)
        {
            return RedirectToAction("ChiTietDon", "HoSo", new { id = maDonHang });
        }

        // Đơn đã hủy hoặc quá hạn giữ hàng thì không cho thanh toán tiếp (trả null nếu còn hạn)
        private ActionResult ChanNeuHetHan(DonHang don)
        {
            if (TrangThaiDon.ChuanHoa(don.TrangThaiDonHang) == TrangThaiDon.DaHuy)
            {
                TempData["Loi"] = "Đơn hàng đã bị hủy, không thể thanh toán.";
                return VeChiTietDon(don.MaDonHang);
            }

            if (ThanhToanHelper.DaQuaHan(don))
            {
                ThanhToanHelper.HuyDonQuaHanAnToan();
                TempData["Loi"] = "Đơn hàng đã quá " + ThanhToanHelper.SoPhutGiuDon +
                                  " phút chưa thanh toán nên đã bị hủy tự động.";
                return VeChiTietDon(don.MaDonHang);
            }

            return null;
        }

        // ===================== CHUYỂN KHOẢN VIETQR =====================

        [HttpGet]
        public ActionResult ThanhToanQR(int? maDonHang)
        {
            var don = TimDonCuaKhach(maDonHang);

            if (don == null)
                return HttpNotFound();

            if (don.PhuongThucThanhToan != "QR" &&
                don.PhuongThucThanhToan != "Bank")
                return VeChiTietDon(don.MaDonHang);

            if (!ThanhToanHelper.LaDaThanhToan(don))
            {
                var chan = ChanNeuHetHan(don);
                if (chan != null)
                    return chan;
            }

            return View(ViewGioHang + "ThanhToanQR.cshtml", don);
        }

        // ===================== VNPAY =====================

        [HttpGet]
        public ActionResult ThanhToanVNPay(int? maDonHang)
        {
            var don = TimDonCuaKhach(maDonHang);

            if (don == null)
                return HttpNotFound();

            if (don.PhuongThucThanhToan != "VNPay")
                return VeChiTietDon(don.MaDonHang);

            if (ThanhToanHelper.LaDaThanhToan(don))
                return RedirectToAction("ThanhCong", "GioHang", new { maDonHang = don.MaDonHang });

            var chan = ChanNeuHetHan(don);
            if (chan != null)
                return chan;

            ViewBag.VNPayDaCauHinh = VNPayHelper.DaCauHinh();
            return View(ViewGioHang + "ThanhToanVNPay.cshtml", don);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChuyenHuongVNPay(int? maDonHang)
        {
            var don = TimDonCuaKhach(maDonHang);

            if (don == null)
                return HttpNotFound();

            if (don.PhuongThucThanhToan != "VNPay")
                return VeChiTietDon(don.MaDonHang);

            if (ThanhToanHelper.LaDaThanhToan(don))
                return RedirectToAction("ThanhCong", "GioHang", new { maDonHang = don.MaDonHang });

            var chan = ChanNeuHetHan(don);
            if (chan != null)
                return chan;

            if (!VNPayHelper.DaCauHinh())
            {
                TempData["Loi"] = "Chưa cấu hình VnpTmnCode và VnpHashSecret trong Web.config hoặc Secrets.config.";
                return RedirectToAction("ThanhToanVNPay", new { maDonHang = don.MaDonHang });
            }

            string returnUrl = Url.Action("VNPayReturn", "ThanhToan", null, Request.Url.Scheme);
            string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"] ?? Request.UserHostAddress;
            string paymentUrl = VNPayHelper.TaoUrlThanhToan(
                don.MaDonHang, don.TongTien, returnUrl, ip, ThanhToanHelper.HanThanhToan(don));
            return Redirect(paymentUrl);
        }

        // Trang VNPay chuyển trình duyệt về. IPN mới là nguồn chính, trang này chỉ ghi nhận bổ sung
        // (an toàn khi chạy cả hai nhờ GhiNhanThanhToan idempotent).
        [HttpGet]
        public ActionResult VNPayReturn()
        {
            var phanHoi = VNPayHelper.DocPhanHoi(Request.QueryString);

            if (!phanHoi.ChuKyHopLe || phanHoi.MaDonHang <= 0)
            {
                TempData["Loi"] = "Chữ ký phản hồi từ VNPay không hợp lệ.";
                return RedirectToAction("DonHang", "HoSo");
            }

            var don = TimDonCuaKhach(phanHoi.MaDonHang);
            if (don == null)
                return HttpNotFound();

            if (don.PhuongThucThanhToan != "VNPay")
                return VeChiTietDon(don.MaDonHang);

            var ketQua = ThanhToanHelper.GhiNhanThanhToan(
                don.MaDonHang, "VNPay",
                tongTien => VNPayHelper.QuyDoiSoTien(tongTien) == phanHoi.SoTienNhan100,
                phanHoi.ThanhCong, laTienThat: true);

            switch (ketQua)
            {
                case KetQuaGhiNhan.DaGhiNhan:
                case KetQuaGhiNhan.DaGhiNhanTruoc:
                    TempData["ThanhCong"] = "Thanh toán VNPay thành công!";
                    return RedirectToAction("ThanhCong", "GioHang", new { maDonHang = don.MaDonHang });

                case KetQuaGhiNhan.DaThuTienDonDaHuy:
                    TempData["Loi"] = "Đơn hàng đã bị hủy do quá hạn nhưng VNPay đã trừ tiền. " +
                                      "Cửa hàng sẽ liên hệ để hoàn tiền cho bạn.";
                    return VeChiTietDon(don.MaDonHang);

                case KetQuaGhiNhan.SaiSoTien:
                    TempData["Loi"] = "Số tiền thanh toán VNPay không khớp với đơn hàng.";
                    return RedirectToAction("ThanhToanVNPay", new { maDonHang = don.MaDonHang });

                default:
                    TempData["Loi"] = "Thanh toán VNPay chưa hoàn tất (mã phản hồi: " + phanHoi.ResponseCode + ").";
                    return RedirectToAction("ThanhToanVNPay", new { maDonHang = don.MaDonHang });
            }
        }

        // IPN: VNPay gọi máy chủ-máy chủ (cấu hình URL này trong trang quản trị merchant VNPay).
        // Mã trả về theo tài liệu VNPay: 00 thành công, 01 không thấy đơn, 02 đã xác nhận trước,
        // 04 sai số tiền, 97 sai chữ ký, 99 lỗi khác.
        [HttpGet]
        [AllowAnonymous]
        public ActionResult VNPayIpn()
        {
            try
            {
                var phanHoi = VNPayHelper.DocPhanHoi(Request.QueryString);

                if (!phanHoi.ChuKyHopLe)
                    return PhanHoiIpn("97", "Invalid signature");

                if (phanHoi.MaDonHang <= 0)
                    return PhanHoiIpn("01", "Order not found");

                var ketQua = ThanhToanHelper.GhiNhanThanhToan(
                    phanHoi.MaDonHang, "VNPay",
                    tongTien => VNPayHelper.QuyDoiSoTien(tongTien) == phanHoi.SoTienNhan100,
                    phanHoi.ThanhCong, laTienThat: true);

                switch (ketQua)
                {
                    case KetQuaGhiNhan.KhongTimThay:
                        return PhanHoiIpn("01", "Order not found");
                    case KetQuaGhiNhan.SaiSoTien:
                        return PhanHoiIpn("04", "Invalid amount");
                    case KetQuaGhiNhan.DaGhiNhanTruoc:
                        return PhanHoiIpn("02", "Order already confirmed");
                    default:
                        return PhanHoiIpn("00", "Confirm Success");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("VNPay IPN lỗi: " + ex);
                return PhanHoiIpn("99", "Unknown error");
            }
        }

        private JsonResult PhanHoiIpn(string rspCode, string message)
        {
            return Json(new { RspCode = rspCode, Message = message }, JsonRequestBehavior.AllowGet);
        }

        // Chế độ mô phỏng khi chưa cấu hình VNPay (không có tiền thật)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult XacNhanVNPayMoPhong(int? maDonHang)
        {
            var don = TimDonCuaKhach(maDonHang);

            if (don == null)
                return HttpNotFound();

            if (don.PhuongThucThanhToan != "VNPay")
                return VeChiTietDon(don.MaDonHang);

            if (VNPayHelper.DaCauHinh())
                return RedirectToAction("ThanhToanVNPay", new { maDonHang = don.MaDonHang });

            if (!ThanhToanHelper.LaDaThanhToan(don))
            {
                var chan = ChanNeuHetHan(don);
                if (chan != null)
                    return chan;
            }

            var ketQua = ThanhToanHelper.GhiNhanThanhToan(
                don.MaDonHang, "VNPay", tongTien => true,
                giaoDichThanhCong: true, laTienThat: false);

            if (ketQua == KetQuaGhiNhan.DonDaHuy)
            {
                TempData["Loi"] = "Đơn hàng đã bị hủy, không thể thanh toán.";
                return VeChiTietDon(don.MaDonHang);
            }

            TempData["ThanhCong"] = "Đã xác nhận thanh toán VNPay (chế độ mô phỏng).";
            return RedirectToAction("ThanhCong", "GioHang", new { maDonHang = don.MaDonHang });
        }

        // ===================== ZALOPAY =====================

        [HttpGet]
        public async Task<ActionResult> ThanhToanZaloPay(int? maDonHang)
        {
            var don = TimDonCuaKhach(maDonHang);

            if (don == null)
                return HttpNotFound();

            if (don.PhuongThucThanhToan != "ZaloPay" ||
                ThanhToanHelper.LaDaThanhToan(don))
                return VeChiTietDon(don.MaDonHang);

            var chan = ChanNeuHetHan(don);
            if (chan != null)
                return chan;

            string sessionKey = ZaloPayHelper.KhoaSession(don.MaDonHang);

            string maGiaoDich = Session[sessionKey + "_Ma"] as string;
            string orderUrl = Session[sessionKey + "_Url"] as string;
            DateTime? thoiGianTao = Session[sessionKey + "_Time"] as DateTime?;

            if (string.IsNullOrWhiteSpace(maGiaoDich) ||
                string.IsNullOrWhiteSpace(orderUrl) ||
                !thoiGianTao.HasValue ||
                DateTime.UtcNow >= thoiGianTao.Value.AddMinutes(15))
            {
                // Giao dịch cũ hết hạn trong Session: hỏi ZaloPay trước khi tạo giao dịch mới
                if (!string.IsNullOrWhiteSpace(maGiaoDich))
                {
                    try
                    {
                        var oldResult = await ZaloPayHelper.KiemTraThanhToan(maGiaoDich);

                        int oldCode = (int?)oldResult["return_code"] ?? 0;
                        long oldAmount = (long?)oldResult["amount"] ?? -1;

                        if (oldCode == 1)
                        {
                            ThanhToanHelper.GhiNhanThanhToan(
                                don.MaDonHang, "ZaloPay", tongTien => tongTien == oldAmount,
                                giaoDichThanhCong: true, laTienThat: true);

                            return VeChiTietDon(don.MaDonHang);
                        }

                        if (oldCode == 3)
                        {
                            TempData["Loi"] = "Giao dịch cũ vẫn đang xử lý. Vui lòng kiểm tra lại sau.";
                            return VeChiTietDon(don.MaDonHang);
                        }
                    }
                    catch
                    {
                        TempData["Loi"] = "Chưa xác minh được giao dịch trước. Vui lòng thử lại sau.";
                        return VeChiTietDon(don.MaDonHang);
                    }
                }

                int? maKhach = AuthHelper.LayMaNguoiDung();
                if (!maKhach.HasValue)
                    return RedirectToAction("DangNhap", "TaiKhoan");

                try
                {
                    maGiaoDich = ZaloPayHelper.TaoMaGiaoDich(don.MaDonHang);

                    var result = await ZaloPayHelper.TaoThanhToan(
                        don.MaDonHang,
                        maKhach.Value,
                        don.TongTien,
                        maGiaoDich,
                        Url.Action("ZaloPayCallback", "ThanhToan", null, Request.Url.Scheme),
                        ThanhToanHelper.HanThanhToan(don) - DateTime.Now);

                    int returnCode = (int?)result["return_code"] ?? 0;
                    orderUrl = (string)result["order_url"];

                    if (returnCode != 1 || string.IsNullOrWhiteSpace(orderUrl))
                    {
                        TempData["Loi"] = "ZaloPay không tạo được giao dịch: " +
                                          (string)result["return_message"];
                        return VeChiTietDon(don.MaDonHang);
                    }

                    Uri uri;
                    if (!Uri.TryCreate(orderUrl, UriKind.Absolute, out uri) ||
                        uri.Scheme != Uri.UriSchemeHttps ||
                        !(uri.Host.Equals("zalopay.vn", StringComparison.OrdinalIgnoreCase) ||
                          uri.Host.EndsWith(".zalopay.vn", StringComparison.OrdinalIgnoreCase)))
                    {
                        TempData["Loi"] = "URL thanh toán không hợp lệ.";
                        return VeChiTietDon(don.MaDonHang);
                    }

                    Session[sessionKey + "_Ma"] = maGiaoDich;
                    Session[sessionKey + "_Url"] = orderUrl;
                    Session[sessionKey + "_Time"] = DateTime.UtcNow;
                }
                catch
                {
                    TempData["Loi"] = "Không thể kết nối ZaloPay Sandbox.";
                    return VeChiTietDon(don.MaDonHang);
                }
            }

            ViewBag.MaGiaoDich = maGiaoDich;
            ViewBag.ThoiGianTao = Session[sessionKey + "_Time"];

            return View(ViewGioHang + "ThanhToanZaloPay.cshtml", don);
        }

        [HttpGet]
        public ActionResult AnhQRZaloPay(int maDonHang)
        {
            var don = TimDonCuaKhach(maDonHang);

            if (don == null || don.PhuongThucThanhToan != "ZaloPay")
                return HttpNotFound();

            string sessionKey = ZaloPayHelper.KhoaSession(don.MaDonHang);
            string orderUrl = Session[sessionKey + "_Url"] as string;
            DateTime? thoiGianTao = Session[sessionKey + "_Time"] as DateTime?;

            if (string.IsNullOrWhiteSpace(orderUrl) ||
                !thoiGianTao.HasValue ||
                DateTime.UtcNow >= thoiGianTao.Value.AddMinutes(15))
                return HttpNotFound();

            using (var generator = new QRCodeGenerator())
            using (var data = generator.CreateQrCode(orderUrl, QRCodeGenerator.ECCLevel.Q))
            using (var qr = new QRCode(data))
            using (var bitmap = qr.GetGraphic(12))
            using (var stream = new MemoryStream())
            {
                bitmap.Save(stream, ImageFormat.Png);
                Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
                return File(stream.ToArray(), "image/png");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> KiemTraZaloPay(int maDonHang)
        {
            var don = TimDonCuaKhach(maDonHang);

            if (don == null || don.PhuongThucThanhToan != "ZaloPay")
                return HttpNotFound();

            if (ThanhToanHelper.LaDaThanhToan(don))
                return VeChiTietDon(don.MaDonHang);

            string maGiaoDich = Session[ZaloPayHelper.KhoaSession(don.MaDonHang) + "_Ma"] as string;

            if (string.IsNullOrWhiteSpace(maGiaoDich))
            {
                TempData["Loi"] = "Không tìm thấy mã giao dịch. Cần kiểm tra lại giao dịch với cửa hàng.";
                return VeChiTietDon(don.MaDonHang);
            }

            try
            {
                var result = await ZaloPayHelper.KiemTraThanhToan(maGiaoDich);

                int returnCode = (int?)result["return_code"] ?? 0;
                long amount = (long?)result["amount"] ?? -1;

                if (returnCode == 1)
                {
                    var ketQua = ThanhToanHelper.GhiNhanThanhToan(
                        don.MaDonHang, "ZaloPay", tongTien => tongTien == amount,
                        giaoDichThanhCong: true, laTienThat: true);

                    if (ketQua == KetQuaGhiNhan.SaiSoTien)
                    {
                        TempData["Loi"] = "Số tiền giao dịch không khớp đơn hàng.";
                    }
                    else if (ketQua == KetQuaGhiNhan.DaThuTienDonDaHuy)
                    {
                        TempData["Loi"] = "Đơn hàng đã bị hủy do quá hạn nhưng ZaloPay đã trừ tiền. " +
                                          "Cửa hàng sẽ liên hệ để hoàn tiền cho bạn.";
                        return VeChiTietDon(don.MaDonHang);
                    }
                    else
                    {
                        TempData["ThongBao"] = "Thanh toán ZaloPay Sandbox thành công!";
                        return VeChiTietDon(don.MaDonHang);
                    }
                }
                else if (returnCode == 3)
                {
                    TempData["Loi"] = "Giao dịch đang xử lý. Vui lòng kiểm tra lại sau.";
                }
                else
                {
                    TempData["Loi"] = "ZaloPay chưa xác nhận thanh toán. Vui lòng quét QR hoặc thử lại.";
                }
            }
            catch
            {
                TempData["Loi"] = "Không kiểm tra được giao dịch lúc này.";
            }

            return RedirectToAction("ThanhToanZaloPay", new { maDonHang = don.MaDonHang });
        }

        // Callback: ZaloPay POST JSON { data, mac, type } khi giao dịch thành công.
        // return_code: 1 thành công, 2 đã xử lý trước (trùng), -1 sai mac, 0 lỗi khác (ZaloPay gọi lại tối đa 3 lần).
        [HttpPost]
        [AllowAnonymous]
        public ActionResult ZaloPayCallback()
        {
            try
            {
                string noiDung;
                Request.InputStream.Position = 0;
                using (var reader = new StreamReader(Request.InputStream, Encoding.UTF8))
                    noiDung = reader.ReadToEnd();

                var body = JObject.Parse(noiDung);
                string data = (string)body["data"];
                string mac = (string)body["mac"];

                if (!ZaloPayHelper.XacThucCallback(data, mac))
                    return PhanHoiZaloPay(-1, "mac not equal");

                var giaoDich = JObject.Parse(data);
                string appTransId = (string)giaoDich["app_trans_id"];
                long amount = (long?)giaoDich["amount"] ?? -1;
                int maDonHang = ZaloPayHelper.LayMaDonHang(appTransId);

                if (!ZaloPayHelper.LaAppIdCuaShop((string)giaoDich["app_id"]) || maDonHang <= 0)
                    return PhanHoiZaloPay(0, "order not found");

                var ketQua = ThanhToanHelper.GhiNhanThanhToan(
                    maDonHang, "ZaloPay", tongTien => tongTien == amount,
                    giaoDichThanhCong: true, laTienThat: true);

                switch (ketQua)
                {
                    case KetQuaGhiNhan.DaGhiNhan:
                    case KetQuaGhiNhan.DaThuTienDonDaHuy:
                        return PhanHoiZaloPay(1, "success");
                    case KetQuaGhiNhan.DaGhiNhanTruoc:
                        return PhanHoiZaloPay(2, "already processed");
                    case KetQuaGhiNhan.SaiSoTien:
                        return PhanHoiZaloPay(0, "invalid amount");
                    default:
                        return PhanHoiZaloPay(0, "order not found");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("ZaloPay callback lỗi: " + ex);
                return PhanHoiZaloPay(0, "error");
            }
        }

        private JsonResult PhanHoiZaloPay(int returnCode, string message)
        {
            return Json(new { return_code = returnCode, return_message = message });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}
