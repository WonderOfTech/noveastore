using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json.Linq;
using WebThoiTrang.Helpers;
using WebThoiTrang.Models;
using WebThoiTrang.Models.ViewModel;

namespace WebThoiTrang.Controllers
{
    public class TaiKhoanController : Controller
    {
        private WebThoiTrangEntities db = new WebThoiTrangEntities();

        [HttpGet]
        public ActionResult DangNhap(string returnUrl)
        {
            if (AuthHelper.DaDangNhap())
            {
                return RedirectToAction("Index", "Home");
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) && !returnUrl.StartsWith("/Admin", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Index", "Home", new { auth = "login", returnUrl = returnUrl });
            }

            return View(new DangNhapVM { ReturnUrl = returnUrl });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult DangNhap(DangNhapVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            NguoiDung nguoiDung;
            string loi = XacThucDangNhap(vm, out nguoiDung);
            if (loi != null)
            {
                ModelState.AddModelError("", loi);
                return View(vm);
            }

            AuthHelper.DangNhap(Response, nguoiDung, vm.GhiNho);
            GioHangHelper.NapTuDb(db, Session, nguoiDung.MaNguoiDung);

            if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
            {
                bool vaoKhuAdmin = vm.ReturnUrl.StartsWith("/Admin", StringComparison.OrdinalIgnoreCase);
                if (!vaoKhuAdmin || string.Equals(nguoiDung.VaiTro, AuthHelper.VaiTroAdmin, StringComparison.OrdinalIgnoreCase))
                    return Redirect(vm.ReturnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult DangNhapAjax(DangNhapVM vm)
        {
            if (!ModelState.IsValid)
            {
                var loiDauTien = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault(m => !string.IsNullOrEmpty(m)) ?? "Thông tin đăng nhập không hợp lệ.";
                return Json(new { success = false, message = loiDauTien });
            }

            NguoiDung nguoiDung;
            string loi = XacThucDangNhap(vm, out nguoiDung);
            if (loi != null)
            {
                return Json(new { success = false, message = loi });
            }

            AuthHelper.DangNhap(Response, nguoiDung, vm.GhiNho);
            GioHangHelper.NapTuDb(db, Session, nguoiDung.MaNguoiDung);

            string redirectUrl = Url.Action("Index", "Home");
            if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
            {
                bool vaoKhuAdmin = vm.ReturnUrl.StartsWith("/Admin", StringComparison.OrdinalIgnoreCase);
                if (!vaoKhuAdmin || string.Equals(nguoiDung.VaiTro, AuthHelper.VaiTroAdmin, StringComparison.OrdinalIgnoreCase))
                {
                    redirectUrl = vm.ReturnUrl;
                }
            }

            return Json(new
            {
                success = true,
                redirectUrl = redirectUrl,
                hoVaTen = nguoiDung.HoVaTen,
                isAdmin = string.Equals(nguoiDung.VaiTro, AuthHelper.VaiTroAdmin, StringComparison.OrdinalIgnoreCase)
            });
        }

        private const string ThongBaoSaiDangNhap = "Tên đăng nhập/Email hoặc mật khẩu không đúng.";

        /// <summary>
        /// Xác thực chung cho mọi action đăng nhập. Trả về null nếu hợp lệ, ngược lại là
        /// thông báo lỗi. Sai mật khẩu và không có tài khoản cho cùng một thông báo và đều
        /// bị đếm vào giới hạn, nên không lộ tài khoản có tồn tại hay không.
        /// </summary>
        private string XacThucDangNhap(DangNhapVM vm, out NguoiDung nguoiDung)
        {
            nguoiDung = null;
            string taiKhoan = (vm.TenDangNhap ?? "").Trim();
            string ip = Request.UserHostAddress;

            if (GioiHanDangNhapHelper.DangBiChan(taiKhoan, ip))
                return GioiHanDangNhapHelper.ThongBaoBiChan;

            var timThay = db.NguoiDungs.FirstOrDefault(u => u.TenDangNhap == taiKhoan || u.Email == taiKhoan);

            bool dungMatKhau = false;
            string hashMoi = null;
            if (timThay == null)
                MatKhauHelper.KiemTraGia(vm.MatKhau);
            else
                dungMatKhau = MatKhauHelper.KiemTraVaNangCap(vm.MatKhau, timThay.MatKhau, out hashMoi);

            if (!dungMatKhau)
            {
                GioiHanDangNhapHelper.GhiNhanThatBai(taiKhoan, ip);
                return GioiHanDangNhapHelper.DangBiChan(taiKhoan, ip)
                    ? GioiHanDangNhapHelper.ThongBaoBiChan
                    : ThongBaoSaiDangNhap;
            }

            GioiHanDangNhapHelper.XoaBoDem(taiKhoan, ip);

            // Mật khẩu cũ lưu plaintext: băm lại ngay để plaintext không còn trong DB.
            if (hashMoi != null)
            {
                timThay.MatKhau = hashMoi;
                db.SaveChanges();
            }

            if (!timThay.TrangThai)
                return "Tài khoản này đang bị khóa. Vui lòng liên hệ quản trị viên.";

            nguoiDung = timThay;
            return null;
        }

        [HttpGet]
        public ActionResult DangKy()
        {
            if (AuthHelper.DaDangNhap())
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new DangKyVM());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult DangKy(DangKyVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            string tenDn = vm.TenDangNhap.Trim();
            string email = vm.Email.Trim();

            if (db.NguoiDungs.Any(u => u.TenDangNhap == tenDn))
                ModelState.AddModelError("TenDangNhap", "Tên đăng nhập đã tồn tại.");

            if (db.NguoiDungs.Any(u => u.Email == email))
                ModelState.AddModelError("Email", "Email này đã được sử dụng.");

            if (!ModelState.IsValid)
                return View(vm);

            var nguoiDung = new NguoiDung
            {
                TenDangNhap = tenDn,
                MatKhau = MatKhauHelper.Bam(vm.MatKhau),
                HoVaTen = vm.HoVaTen.Trim(),
                Email = email,
                SoDienThoai = string.IsNullOrWhiteSpace(vm.SoDienThoai) ? null : vm.SoDienThoai.Trim(),
                DiaChi = string.IsNullOrWhiteSpace(vm.DiaChi) ? null : vm.DiaChi.Trim(),
                VaiTro = AuthHelper.VaiTroKhachHang,
                TrangThai = true,
                NgayTao = DateTime.Now
            };

            db.NguoiDungs.Add(nguoiDung);
            db.SaveChanges();

            TempData["ThanhCong"] = "Đăng ký tài khoản thành công! Vui lòng đăng nhập.";
            return RedirectToAction("DangNhap");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult DangKyAjax(DangKyVM vm)
        {
            if (!ModelState.IsValid)
            {
                var loiDauTien = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault(m => !string.IsNullOrEmpty(m)) ?? "Thông tin đăng ký không hợp lệ.";
                return Json(new { success = false, message = loiDauTien });
            }

            string tenDn = (vm.TenDangNhap ?? "").Trim();
            string email = (vm.Email ?? "").Trim();

            if (db.NguoiDungs.Any(u => u.TenDangNhap == tenDn))
            {
                return Json(new { success = false, message = "Tên đăng nhập '" + tenDn + "' đã tồn tại." });
            }

            if (db.NguoiDungs.Any(u => u.Email == email))
            {
                return Json(new { success = false, message = "Email '" + email + "' đã được sử dụng." });
            }

            var nguoiDung = new NguoiDung
            {
                TenDangNhap = tenDn,
                MatKhau = MatKhauHelper.Bam(vm.MatKhau),
                HoVaTen = vm.HoVaTen.Trim(),
                Email = email,
                SoDienThoai = string.IsNullOrWhiteSpace(vm.SoDienThoai) ? null : vm.SoDienThoai.Trim(),
                DiaChi = string.IsNullOrWhiteSpace(vm.DiaChi) ? null : vm.DiaChi.Trim(),
                VaiTro = AuthHelper.VaiTroKhachHang,
                TrangThai = true,
                NgayTao = DateTime.Now
            };

            db.NguoiDungs.Add(nguoiDung);
            db.SaveChanges();

            AuthHelper.DangNhap(Response, nguoiDung, ghiNho: true);
            GioHangHelper.NapTuDb(db, Session, nguoiDung.MaNguoiDung);

            return Json(new
            {
                success = true,
                message = "Đăng ký tài khoản thành công!",
                redirectUrl = Url.Action("Index", "Home"),
                hoVaTen = nguoiDung.HoVaTen
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult DangXuat()
        {
            AuthHelper.DangXuat();
            GioHangHelper.XoaSession(Session);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public ActionResult KhongCoQuyen()
        {
            Response.StatusCode = 403;
            return View();
        }

        [HttpGet]
        public ActionResult DangNhapGoogle(string returnUrl)
        {
            string clientId = ConfigurationManager.AppSettings["GoogleClientId"];
            if (string.IsNullOrWhiteSpace(clientId))
            {
                return DangNhapNhanhMxh("demo.google@noveastore.com", "Google User (Demo)", returnUrl);
            }

            string redirectUri = Url.Action("GoogleCallback", "TaiKhoan", null, Request.Url.Scheme);
            string state = string.IsNullOrEmpty(returnUrl) ? "/" : returnUrl;
            string authUrl = "https://accounts.google.com/o/oauth2/v2/auth"
                + "?client_id=" + HttpUtility.UrlEncode(clientId)
                + "&redirect_uri=" + HttpUtility.UrlEncode(redirectUri)
                + "&response_type=code"
                + "&scope=" + HttpUtility.UrlEncode("openid email profile")
                + "&state=" + HttpUtility.UrlEncode(state);

            return Redirect(authUrl);
        }

        [HttpGet]
        public async Task<ActionResult> GoogleCallback(string code, string state, string error)
        {
            if (!string.IsNullOrEmpty(error) || string.IsNullOrEmpty(code))
            {
                TempData["Loi"] = "Đăng nhập Google không thành công hoặc đã bị hủy.";
                return RedirectToAction("DangNhap", new { returnUrl = state });
            }

            string clientId = ConfigurationManager.AppSettings["GoogleClientId"];
            string clientSecret = ConfigurationManager.AppSettings["GoogleClientSecret"];

            if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
            {
                return DangNhapNhanhMxh("demo.google@noveastore.com", "Google User (Demo)", state);
            }

            try
            {
                string redirectUri = Url.Action("GoogleCallback", "TaiKhoan", null, Request.Url.Scheme);
                using (var client = new HttpClient())
                {
                    var tokenParams = new FormUrlEncodedContent(new[]
                    {
                        new KeyValuePair<string, string>("code", code),
                        new KeyValuePair<string, string>("client_id", clientId),
                        new KeyValuePair<string, string>("client_secret", clientSecret),
                        new KeyValuePair<string, string>("redirect_uri", redirectUri),
                        new KeyValuePair<string, string>("grant_type", "authorization_code")
                    });

                    var tokenRes = await client.PostAsync("https://oauth2.googleapis.com/token", tokenParams);
                    if (!tokenRes.IsSuccessStatusCode)
                    {
                        TempData["Loi"] = "Không thể xác thực mã từ Google.";
                        return RedirectToAction("DangNhap", new { returnUrl = state });
                    }

                    string tokenJson = await tokenRes.Content.ReadAsStringAsync();
                    var tokenObj = JObject.Parse(tokenJson);
                    string accessToken = tokenObj["access_token"]?.ToString();

                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
                    var userRes = await client.GetAsync("https://www.googleapis.com/oauth2/v3/userinfo");
                    if (!userRes.IsSuccessStatusCode)
                    {
                        TempData["Loi"] = "Không thể lấy thông tin tài khoản Google.";
                        return RedirectToAction("DangNhap", new { returnUrl = state });
                    }

                    string userJson = await userRes.Content.ReadAsStringAsync();
                    var userObj = JObject.Parse(userJson);
                    string email = userObj["email"]?.ToString();
                    string hoTen = userObj["name"]?.ToString();

                    return DangNhapNhanhMxh(email, hoTen, state);
                }
            }
            catch (Exception ex)
            {
                TempData["Loi"] = "Lỗi xác thực Google: " + ex.Message;
                return RedirectToAction("DangNhap", new { returnUrl = state });
            }
        }

        [HttpGet]
        public ActionResult DangNhapFacebook(string returnUrl)
        {
            string appId = ConfigurationManager.AppSettings["FacebookAppId"];
            if (string.IsNullOrWhiteSpace(appId))
            {
                return DangNhapNhanhMxh("demo.facebook@noveastore.com", "Facebook User (Demo)", returnUrl);
            }

            string redirectUri = Url.Action("FacebookCallback", "TaiKhoan", null, Request.Url.Scheme);
            string state = string.IsNullOrEmpty(returnUrl) ? "/" : returnUrl;
            string authUrl = "https://www.facebook.com/v19.0/dialog/oauth"
                + "?client_id=" + HttpUtility.UrlEncode(appId)
                + "&redirect_uri=" + HttpUtility.UrlEncode(redirectUri)
                + "&scope=" + HttpUtility.UrlEncode("public_profile")
                + "&state=" + HttpUtility.UrlEncode(state);

            return Redirect(authUrl);
        }

        [HttpGet]
        public async Task<ActionResult> FacebookCallback(string code, string state, string error)
        {
            if (!string.IsNullOrEmpty(error) || string.IsNullOrEmpty(code))
            {
                TempData["Loi"] = "Đăng nhập Facebook không thành công hoặc đã bị hủy.";
                return RedirectToAction("DangNhap", new { returnUrl = state });
            }

            string appId = ConfigurationManager.AppSettings["FacebookAppId"];
            string appSecret = ConfigurationManager.AppSettings["FacebookAppSecret"];

            if (string.IsNullOrWhiteSpace(appId) || string.IsNullOrWhiteSpace(appSecret))
            {
                return DangNhapNhanhMxh("demo.facebook@noveastore.com", "Facebook User (Demo)", state);
            }

            try
            {
                string redirectUri = Url.Action("FacebookCallback", "TaiKhoan", null, Request.Url.Scheme);
                using (var client = new HttpClient())
                {
                    string tokenUrl = "https://graph.facebook.com/v19.0/oauth/access_token"
                        + "?client_id=" + HttpUtility.UrlEncode(appId)
                        + "&client_secret=" + HttpUtility.UrlEncode(appSecret)
                        + "&redirect_uri=" + HttpUtility.UrlEncode(redirectUri)
                        + "&code=" + HttpUtility.UrlEncode(code);

                    var tokenRes = await client.GetAsync(tokenUrl);
                    if (!tokenRes.IsSuccessStatusCode)
                    {
                        string errBody = await tokenRes.Content.ReadAsStringAsync();
                        TempData["Loi"] = "Lỗi từ Facebook: " + errBody;
                        return RedirectToAction("DangNhap", new { returnUrl = state });
                    }

                    string tokenJson = await tokenRes.Content.ReadAsStringAsync();
                    var tokenObj = JObject.Parse(tokenJson);
                    string accessToken = tokenObj["access_token"]?.ToString();

                    string infoUrl = "https://graph.facebook.com/me?fields=id,name&access_token=" + HttpUtility.UrlEncode(accessToken);
                    var userRes = await client.GetAsync(infoUrl);
                    if (!userRes.IsSuccessStatusCode)
                    {
                        string userErr = await userRes.Content.ReadAsStringAsync();
                        TempData["Loi"] = "Lỗi lấy thông tin Facebook: " + userErr;
                        return RedirectToAction("DangNhap", new { returnUrl = state });
                    }

                    string userJson = await userRes.Content.ReadAsStringAsync();
                    var userObj = JObject.Parse(userJson);
                    string fbId = userObj["id"]?.ToString();
                    string hoTen = userObj["name"]?.ToString();
                    string email = userObj["email"]?.ToString();

                    if (string.IsNullOrWhiteSpace(email))
                    {
                        email = "fb_" + fbId + "@facebook.noveastore.com";
                    }

                    return DangNhapNhanhMxh(email, hoTen, state);
                }
            }
            catch (Exception ex)
            {
                TempData["Loi"] = "Lỗi xác thực Facebook: " + ex.Message;
                return RedirectToAction("DangNhap", new { returnUrl = state });
            }
        }

        private ActionResult DangNhapNhanhMxh(string email, string hoTen, string returnUrl)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                TempData["Loi"] = "Không xác định được địa chỉ email từ mạng xã hội.";
                return RedirectToAction("DangNhap", new { returnUrl = returnUrl });
            }

            string cleanEmail = email.Trim().ToLower();
            var nguoiDung = db.NguoiDungs.FirstOrDefault(u => u.Email.ToLower() == cleanEmail);

            if (nguoiDung == null)
            {
                string baseTenDn = cleanEmail.Split('@')[0];
                if (baseTenDn.Length > 30) baseTenDn = baseTenDn.Substring(0, 30);
                string candidate = baseTenDn;
                int suffix = 1;
                while (db.NguoiDungs.Any(u => u.TenDangNhap == candidate))
                {
                    candidate = baseTenDn + suffix;
                    suffix++;
                }

                nguoiDung = new NguoiDung
                {
                    TenDangNhap = candidate,
                    MatKhau = MatKhauHelper.Bam(Guid.NewGuid().ToString("N")),
                    HoVaTen = string.IsNullOrWhiteSpace(hoTen) ? baseTenDn : hoTen.Trim(),
                    Email = cleanEmail,
                    SoDienThoai = null,
                    DiaChi = null,
                    VaiTro = AuthHelper.VaiTroKhachHang,
                    TrangThai = true,
                    NgayTao = DateTime.Now
                };

                db.NguoiDungs.Add(nguoiDung);
                db.SaveChanges();
            }

            if (!nguoiDung.TrangThai)
            {
                TempData["Loi"] = "Tài khoản liên kết với email này đã bị khóa.";
                return RedirectToAction("DangNhap", new { returnUrl = returnUrl });
            }

            AuthHelper.DangNhap(Response, nguoiDung, ghiNho: true);
            GioHangHelper.NapTuDb(db, Session, nguoiDung.MaNguoiDung);

            TempData["ThanhCong"] = "Đăng nhập thành công! Chào mừng " + nguoiDung.HoVaTen + ".";

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) && !returnUrl.StartsWith("/Admin", StringComparison.OrdinalIgnoreCase))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        private const string SessionQuenMatKhau = "QuenMatKhauOtp";

        private class QuenMatKhauOtpSession
        {
            public int MaNguoiDung { get; set; }
            public string Email { get; set; }
            public string MaOtp { get; set; }
            public DateTime HetHanUtc { get; set; }
            public int SoLanSai { get; set; }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult GuiMaQuenMatKhauAjax(QuenMatKhauGuiMaVM vm)
        {
            if (!ModelState.IsValid)
            {
                string loi = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault(m => !string.IsNullOrEmpty(m)) ?? "Vui lòng nhập email hoặc tên đăng nhập.";
                return Json(new { success = false, message = loi });
            }

            string key = (vm.TaiKhoan ?? "").Trim();
            var nguoiDung = db.NguoiDungs.FirstOrDefault(u => u.Email == key || u.TenDangNhap == key);
            if (nguoiDung == null)
            {
                return Json(new { success = false, message = "Không tìm thấy tài khoản hoặc email tương ứng." });
            }

            if (!nguoiDung.TrangThai)
            {
                return Json(new { success = false, message = "Tài khoản này đang bị khóa. Vui lòng liên hệ quản trị viên." });
            }

            if (string.IsNullOrWhiteSpace(nguoiDung.Email) || nguoiDung.Email.EndsWith("@facebook.noveastore.com", StringComparison.OrdinalIgnoreCase))
            {
                return Json(new { success = false, message = "Tài khoản này chưa có email hợp lệ để nhận mã xác nhận." });
            }

            string maOtp = TaoMaOtp6So();
            string loiGuiMail;
            if (!GuiEmailOtpQuenMatKhau(nguoiDung.Email, nguoiDung.HoVaTen, maOtp, out loiGuiMail))
            {
                return Json(new { success = false, message = loiGuiMail });
            }

            Session[SessionQuenMatKhau] = new QuenMatKhauOtpSession
            {
                MaNguoiDung = nguoiDung.MaNguoiDung,
                Email = nguoiDung.Email,
                MaOtp = maOtp,
                HetHanUtc = DateTime.UtcNow.AddMinutes(5),
                SoLanSai = 0
            };

            string emailChe = CheEmail(nguoiDung.Email);
            return Json(new
            {
                success = true,
                maskedEmail = emailChe,
                message = $"Mã xác nhận 6 chữ số đã được gửi tới {emailChe} (hiệu lực 5 phút)."
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult DatLaiMatKhauAjax(DatLaiMatKhauVM vm)
        {
            if (!ModelState.IsValid)
            {
                string loi = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault(m => !string.IsNullOrEmpty(m)) ?? "Thông tin đặt lại mật khẩu không hợp lệ.";
                return Json(new { success = false, message = loi });
            }

            var otpSession = Session[SessionQuenMatKhau] as QuenMatKhauOtpSession;
            if (otpSession == null)
            {
                return Json(new { success = false, expired = true, message = "Phiên khôi phục đã hết hạn hoặc chưa yêu cầu mã. Vui lòng gửi lại mã mới." });
            }

            if (DateTime.UtcNow > otpSession.HetHanUtc)
            {
                Session.Remove(SessionQuenMatKhau);
                return Json(new { success = false, expired = true, message = "Mã xác nhận đã hết hạn (quá 5 phút). Vui lòng gửi lại mã mới." });
            }

            string maNhap = (vm.MaXacNhan ?? "").Trim();
            if (!string.Equals(maNhap, otpSession.MaOtp, StringComparison.Ordinal))
            {
                otpSession.SoLanSai++;
                if (otpSession.SoLanSai >= 5)
                {
                    Session.Remove(SessionQuenMatKhau);
                    return Json(new { success = false, expired = true, message = "Bạn đã nhập sai mã quá 5 lần. Vui lòng yêu cầu mã xác nhận mới." });
                }

                return Json(new
                {
                    success = false,
                    message = $"Mã xác nhận không đúng (còn {5 - otpSession.SoLanSai} lần thử)."
                });
            }

            var nguoiDung = db.NguoiDungs.Find(otpSession.MaNguoiDung);
            if (nguoiDung == null || !nguoiDung.TrangThai)
            {
                Session.Remove(SessionQuenMatKhau);
                return Json(new { success = false, expired = true, message = "Tài khoản không tồn tại hoặc đã bị khóa." });
            }

            nguoiDung.MatKhau = MatKhauHelper.Bam(vm.MatKhauMoi);
            db.SaveChanges();
            Session.Remove(SessionQuenMatKhau);

            return Json(new
            {
                success = true,
                tenDangNhap = nguoiDung.TenDangNhap,
                message = "Đặt lại mật khẩu thành công! Vui lòng đăng nhập bằng mật khẩu mới."
            });
        }

        private static string TaoMaOtp6So()
        {
            byte[] bytes = new byte[4];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }
            uint val = BitConverter.ToUInt32(bytes, 0) % 1000000;
            return val.ToString("D6");
        }

        private static string CheEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return "";
            int at = email.IndexOf('@');
            if (at <= 1) return email;
            string name = email.Substring(0, at);
            string domain = email.Substring(at);
            int show = Math.Min(2, name.Length);
            return name.Substring(0, show) + new string('*', Math.Max(2, name.Length - show)) + domain;
        }

        private static bool GuiEmailOtpQuenMatKhau(string diaChiEmail, string hoVaTen, string maOtp, out string loi)
        {
            loi = null;
            string smtpUser = ConfigurationManager.AppSettings["SmtpUser"];
            string smtpPass = ConfigurationManager.AppSettings["SmtpPassword"];
            if (string.IsNullOrWhiteSpace(smtpUser) || string.IsNullOrWhiteSpace(smtpPass))
            {
                loi = "Hệ thống chưa cấu hình email gửi mã (SmtpUser/SmtpPassword trong Secrets.config).";
                return false;
            }

            string ten = WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(hoVaTen) ? "Quý khách" : hoVaTen);
            string html =
                "<div style='font-family:Arial,sans-serif;max-width:520px;margin:auto;padding:24px;border:1px solid #e5e7eb;border-radius:10px;'>" +
                "<h2 style='margin:0 0 12px;color:#111827;'>NOVEASTORE — Khôi phục mật khẩu</h2>" +
                $"<p style='color:#374151;'>Xin chào <strong>{ten}</strong>,</p>" +
                "<p style='color:#374151;'>Mã xác nhận đặt lại mật khẩu của bạn là:</p>" +
                $"<div style='margin:18px 0;padding:14px;background:#f3f4f6;border-radius:8px;text-align:center;font-size:28px;font-weight:700;letter-spacing:6px;color:#111827;'>{maOtp}</div>" +
                "<p style='color:#6b7280;font-size:13px;'>Mã có hiệu lực trong <strong>5 phút</strong>. Nếu bạn không yêu cầu thao tác này, vui lòng bỏ qua email.</p>" +
                "</div>";

            try
            {
                using (var mail = new MailMessage())
                {
                    mail.To.Add(diaChiEmail);
                    mail.Subject = "[NOVEASTORE] Mã xác nhận đặt lại mật khẩu";
                    mail.Body = html;
                    mail.IsBodyHtml = true;
                    mail.BodyEncoding = Encoding.UTF8;
                    mail.SubjectEncoding = Encoding.UTF8;

                    using (var smtp = new SmtpClient())
                    {
                        smtp.EnableSsl = true;
                        smtp.UseDefaultCredentials = false;
                        smtp.Credentials = new NetworkCredential(smtpUser, smtpPass);
                        smtp.Send(mail);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                loi = "Không thể gửi email xác nhận: " + ex.Message;
                return false;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
