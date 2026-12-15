using System;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.Mvc;

using WebThoiTrang.Models;

namespace WebThoiTrang.Areas.Admin.Controllers
{
    public class DonHangsController : Controller
    {
        private WebThoiTrangEntities db = new WebThoiTrangEntities();

        private static bool LaTrangThaiHoanThanh(string trangThai)
        {
            if (string.IsNullOrWhiteSpace(trangThai)) return false;
            string tt = trangThai.Trim().ToLower();
            return tt == "đã hoàn thành" || tt == "đã giao";
        }

        private static bool LaTrangThaiHuy(string trangThai)
        {
            if (string.IsNullOrWhiteSpace(trangThai)) return false;
            string tt = trangThai.Trim().ToLower();
            return tt == "đã hủy" || tt == "hủy đơn hàng";
        }

        private static DateTime LayNgayGiaoThanhCong(DonHang donHang)
        {
            if (donHang != null)
            {
                try
                {
                    var type = donHang.GetType();
                    string[] propCandidates = { "NgayGiaoThanhCong", "NgayGiaoHang", "NgayGiao", "NgayHoanThanh", "NgayCapNhat" };
                    foreach (var propName in propCandidates)
                    {
                        var prop = type.GetProperty(propName);
                        if (prop != null)
                        {
                            var val = prop.GetValue(donHang, null);
                            if (val is DateTime dt && dt != DateTime.MinValue)
                            {
                                return dt;
                            }
                            if (val != null && DateTime.TryParse(val.ToString(), out DateTime parsedDt) && parsedDt != DateTime.MinValue)
                            {
                                return parsedDt;
                            }
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(donHang.GhiChu))
                    {
                        const string prefix = "Giao thành công lúc";
                        var parts = donHang.GhiChu.Split('|');
                        foreach (var rawPart in parts)
                        {
                            var part = rawPart.Trim();
                            if (part.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                            {
                                var dateText = part.Substring(prefix.Length).Trim();
                                if (DateTime.TryParse(dateText, out DateTime noteDate) && noteDate != DateTime.MinValue)
                                {
                                    return noteDate;
                                }
                            }
                        }
                    }
                }
                catch
                {
                    // Fallback về thời điểm hiện tại nếu không đọc được ngày riêng
                }
            }

            return DateTime.Now;
        }

        // 1. DANH SÁCH ĐƠN HÀNG + THỐNG KÊ + LỌC & TÌM KIẾM
        // GET: DonHangs
        public ActionResult Index(string trangThai, string tuKhoa)
        {
            WebThoiTrang.Helpers.ThanhToanHelper.HuyDonQuaHanAnToan();

            ViewBag.TongDonHang = db.DonHangs.Count();
            ViewBag.SoGiaoThanhCong = db.DonHangs.Count(d => d.TrangThaiDonHang == "Đã hoàn thành" || d.TrangThaiDonHang == "Đã giao");
            ViewBag.SoDonChoXuLy = db.DonHangs.Count(d => d.TrangThaiDonHang == "Chờ xác nhận" || d.TrangThaiDonHang == "Đang chờ xử lý");
            ViewBag.SoDangGiaoHang = db.DonHangs.Count(d => d.TrangThaiDonHang == "Đã đi đơn" ||
                                                           d.TrangThaiDonHang == "Đang giao" ||
                                                           d.TrangThaiDonHang == "Đang giao hàng");
            ViewBag.SoDonHuy = db.DonHangs.Count(d => d.TrangThaiDonHang == "Đã hủy" || d.TrangThaiDonHang == "Hủy đơn hàng");
            ViewBag.TrangThaiHienTai = trangThai;
            ViewBag.TuKhoa = tuKhoa;

            var query = db.DonHangs
                .Include(d => d.NguoiDung)
                .Include(d => d.ChiTietDonHangs)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(trangThai))
            {
                var ttKey = trangThai.Trim().ToLower();
                if (ttKey == "đơn hàng chờ xử lý" || ttKey == "đang chờ xử lý" || ttKey == "chờ xác nhận")
                {
                    query = query.Where(d => d.TrangThaiDonHang != null &&
                                             (d.TrangThaiDonHang.ToLower() == "đang chờ xử lý" ||
                                              d.TrangThaiDonHang.ToLower() == "chờ xác nhận"));
                }
                else if (ttKey == "đã hoàn thành" || ttKey == "đã giao")
                {
                    query = query.Where(d => d.TrangThaiDonHang != null &&
                                             (d.TrangThaiDonHang.ToLower() == "đã hoàn thành" ||
                                              d.TrangThaiDonHang.ToLower() == "đã giao"));
                }
                else if (ttKey == "đã hủy" || ttKey == "hủy đơn hàng")
                {
                    query = query.Where(d => d.TrangThaiDonHang != null &&
                                             (d.TrangThaiDonHang.ToLower() == "đã hủy" ||
                                              d.TrangThaiDonHang.ToLower() == "hủy đơn hàng"));
                }
                else if (ttKey == "đang giao hàng" || ttKey == "đang giao" || ttKey == "đã đi đơn")
                {
                    query = query.Where(d => d.TrangThaiDonHang != null &&
                                             (d.TrangThaiDonHang.ToLower() == "đang giao hàng" ||
                                              d.TrangThaiDonHang.ToLower() == "đang giao" ||
                                              d.TrangThaiDonHang.ToLower() == "đã đi đơn"));
                }
                else
                {
                    query = query.Where(d => d.TrangThaiDonHang != null &&
                                             d.TrangThaiDonHang.ToLower() == ttKey);
                }
            }

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var key = tuKhoa.Trim().ToLower();
                bool timTheoMaDon = key.StartsWith("#");
                int parsedId;
                int? idTimKiem = (timTheoMaDon && key.Length > 1 && int.TryParse(key.Substring(1).Trim(), out parsedId))
                    ? (int?)parsedId
                    : null;

                if (timTheoMaDon)
                {
                    if (idTimKiem.HasValue)
                    {
                        int targetId = idTimKiem.Value;
                        query = query.Where(d => d.MaDonHang == targetId);
                    }
                    else
                    {
                        query = query.Where(d => false);
                    }
                }
                else
                {
                    query = query.Where(d =>
                        (d.TenNguoiNhan != null && d.TenNguoiNhan.ToLower().Contains(key)) ||
                        (d.SoDienThoaiNhan != null && d.SoDienThoaiNhan.ToLower().Contains(key)) ||
                        (d.EmailNguoiNhan != null && d.EmailNguoiNhan.ToLower().Contains(key)) ||
                        (d.DiaChiGiaoHang != null && d.DiaChiGiaoHang.ToLower().Contains(key)) ||
                        (d.TrangThaiDonHang != null && d.TrangThaiDonHang.ToLower().Contains(key)) ||
                        (d.PhuongThucThanhToan != null && d.PhuongThucThanhToan.ToLower().Contains(key)) ||
                        (d.TrangThaiThanhToan != null && d.TrangThaiThanhToan.ToLower().Contains(key)) ||
                        (d.GhiChu != null && d.GhiChu.ToLower().Contains(key)) ||
                        db.ChiTietDonHangs.Any(ct => ct.MaDonHang == d.MaDonHang &&
                                                     ct.TenSanPham != null &&
                                                     ct.TenSanPham.ToLower().Contains(key))
                    );
                }
            }

            return View(query.OrderByDescending(d => d.NgayDatHang).ToList());
        }

        // 2. XEM CHI TIẾT ĐƠN HÀNG + SẢN PHẨM
        // GET: DonHangs/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DonHang donHang = db.DonHangs
                .Include(d => d.NguoiDung)
                .Include(d => d.ChiTietDonHangs)
                .FirstOrDefault(d => d.MaDonHang == id);

            if (donHang == null)
            {
                return HttpNotFound();
            }
            return View(donHang);
        }

        // 2b. XUẤT / XEM HÓA ĐƠN ĐƠN HÀNG
        // GET: DonHangs/Invoice/5
        public ActionResult Invoice(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            DonHang donHang = db.DonHangs
                .Include(d => d.NguoiDung)
                .Include(d => d.ChiTietDonHangs)
                .FirstOrDefault(d => d.MaDonHang == id);

            if (donHang == null)
            {
                return HttpNotFound();
            }

            return View(donHang);
        }

        // 3. CẬP NHẬT TRẠNG THÁI ĐƠN HÀNG 
        // POST: DonHangs/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateStatus(int id, string trangThaiMoi, string ghiChu, string returnUrl)
        {
            var donHang = db.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .FirstOrDefault(d => d.MaDonHang == id);

            if (donHang == null)
            {
                return HttpNotFound();
            }

            string trangThaiCu = donHang.TrangThaiDonHang;
            string trangThaiDich = string.IsNullOrWhiteSpace(trangThaiMoi) ? trangThaiCu : trangThaiMoi.Trim();
            bool coThayDoi = !string.Equals(trangThaiCu, trangThaiDich, StringComparison.OrdinalIgnoreCase);
            bool laHoanThanh = LaTrangThaiHoanThanh(trangThaiDich);

            if (coThayDoi)
            {
                // Hoàn lại tồn kho nếu đơn chuyển sang Đã hủy (và trước đó chưa hủy)
                if (LaTrangThaiHuy(trangThaiDich) && !LaTrangThaiHuy(trangThaiCu))
                {
                    foreach (var ct in donHang.ChiTietDonHangs)
                    {
                        if (ct.MaBienThe.HasValue)
                        {
                            var bt = db.BienTheSanPhams.Find(ct.MaBienThe.Value);
                            if (bt != null)
                            {
                                bt.SoLuongTon += ct.SoLuong;
                            }
                        }
                    }
                }

                // Tự động đánh dấu Đã thanh toán khi hoàn thành đơn (với đơn COD đang Chưa thanh toán)
                if (laHoanThanh && donHang.TrangThaiThanhToan == "Chưa thanh toán")
                {
                    donHang.TrangThaiThanhToan = "Đã thanh toán";
                }

                donHang.TrangThaiDonHang = trangThaiDich;
            }

            // Chỉ lưu ghi chú do người dùng nhập trực tiếp (nếu có), không nối log hệ thống vào GhiChu
            if (!string.IsNullOrWhiteSpace(ghiChu))
            {
                donHang.GhiChu = ghiChu.Trim().Trim('|').Trim();
            }
            else if (!string.IsNullOrWhiteSpace(donHang.GhiChu))
            {
                donHang.GhiChu = donHang.GhiChu.Trim().Trim('|').Trim();
            }

            db.SaveChanges();

            DateTime ngayGiaoThanhCong = LayNgayGiaoThanhCong(donHang);
            TempData["SuccessMessage"] = laHoanThanh
                ? $"Đã cập nhật đơn hàng #{id} sang {trangThaiDich}. Ngày giao thành công: {ngayGiaoThanhCong:dd/MM/yyyy HH:mm}."
                : $"Đã cập nhật đơn hàng #{id} sang trạng thái: {trangThaiDich}.";

            if (!string.IsNullOrEmpty(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index");
        }

        // 4. TẠO MỚI ĐƠN HÀNG (CREATE)
        // GET: DonHangs/Create
        public ActionResult Create()
        {
            ViewBag.MaNguoiDung = new SelectList(db.NguoiDungs, "MaNguoiDung", "TenDangNhap");
            return View();
        }

        // POST: DonHangs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MaDonHang,MaNguoiDung,TenNguoiNhan,SoDienThoaiNhan,EmailNguoiNhan,DiaChiGiaoHang,TongTien,PhuongThucThanhToan,TrangThaiThanhToan,GhiChu,NgayDatHang,TrangThaiDonHang")] DonHang donHang)
        {
            if (ModelState.IsValid)
            {
                if (donHang.NgayDatHang == default(DateTime))
                {
                    donHang.NgayDatHang = DateTime.Now;
                }
                if (string.IsNullOrEmpty(donHang.TrangThaiDonHang))
                {
                    donHang.TrangThaiDonHang = "Chờ xác nhận";
                }
                if (string.IsNullOrEmpty(donHang.TrangThaiThanhToan))
                {
                    donHang.TrangThaiThanhToan = "Chưa thanh toán";
                }
                if (!string.IsNullOrWhiteSpace(donHang.GhiChu))
                {
                    donHang.GhiChu = donHang.GhiChu.Trim().Trim('|').Trim();
                }

                db.DonHangs.Add(donHang);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.MaNguoiDung = new SelectList(db.NguoiDungs, "MaNguoiDung", "TenDangNhap", donHang.MaNguoiDung);
            return View(donHang);
        }

        // 5. CHỈNH SỬA ĐƠN HÀNG (EDIT)
        // GET: DonHangs/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DonHang donHang = db.DonHangs.Find(id);
            if (donHang == null)
            {
                return HttpNotFound();
            }
            ViewBag.MaNguoiDung = new SelectList(db.NguoiDungs, "MaNguoiDung", "TenDangNhap", donHang.MaNguoiDung);
            return View(donHang);
        }

        // POST: DonHangs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaDonHang,MaNguoiDung,TenNguoiNhan,SoDienThoaiNhan,EmailNguoiNhan,DiaChiGiaoHang,TongTien,PhuongThucThanhToan,TrangThaiThanhToan,GhiChu,NgayDatHang,TrangThaiDonHang")] DonHang donHang)
        {
            if (ModelState.IsValid)
            {
                if (LaTrangThaiHoanThanh(donHang.TrangThaiDonHang) && donHang.TrangThaiThanhToan == "Chưa thanh toán")
                {
                    donHang.TrangThaiThanhToan = "Đã thanh toán";
                }
                if (!string.IsNullOrWhiteSpace(donHang.GhiChu))
                {
                    donHang.GhiChu = donHang.GhiChu.Trim().Trim('|').Trim();
                }

                db.Entry(donHang).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.MaNguoiDung = new SelectList(db.NguoiDungs, "MaNguoiDung", "TenDangNhap", donHang.MaNguoiDung);
            return View(donHang);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SendInvoiceEmail(int id, string emailNhan)
        {
            var donHang = db.DonHangs
                .Include(d => d.NguoiDung)
                .Include(d => d.ChiTietDonHangs)
                .FirstOrDefault(d => d.MaDonHang == id);

            if (donHang == null)
            {
                return HttpNotFound();
            }

            string diaChiEmail = !string.IsNullOrWhiteSpace(emailNhan)
                ? emailNhan.Trim()
                : (!string.IsNullOrWhiteSpace(donHang.EmailNguoiNhan)
                    ? donHang.EmailNguoiNhan.Trim()
                    : (donHang.NguoiDung != null ? donHang.NguoiDung.Email : ""));

            if (string.IsNullOrWhiteSpace(diaChiEmail))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập địa chỉ email khách hàng trước khi gửi hóa đơn.";
                return RedirectToAction("Invoice", new { id = id });
            }

            try
            {
                var addr = new MailAddress(diaChiEmail);
                diaChiEmail = addr.Address;
            }
            catch
            {
                TempData["ErrorMessage"] = "Địa chỉ email không hợp lệ: " + diaChiEmail;
                return RedirectToAction("Invoice", new { id = id });
            }

            bool daHuy = LaTrangThaiHuy(donHang.TrangThaiDonHang);
            bool daHoanThanh = LaTrangThaiHoanThanh(donHang.TrangThaiDonHang);
            DateTime ngayGiao = LayNgayGiaoThanhCong(donHang);

            string sdt = !string.IsNullOrWhiteSpace(donHang.SoDienThoaiNhan)
                ? donHang.SoDienThoaiNhan
                : (donHang.NguoiDung != null ? donHang.NguoiDung.SoDienThoai : "—");

            string ghiChuSach = "Không có";
            if (!string.IsNullOrWhiteSpace(donHang.GhiChu))
            {
                var parts = donHang.GhiChu.Split('|')
                    .Select(p => p.Trim())
                    .Where(p => !string.IsNullOrWhiteSpace(p)
                             && !p.StartsWith("Admin cập nhật", StringComparison.OrdinalIgnoreCase)
                             && !p.StartsWith("Giao thành công lúc", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                if (parts.Count > 0)
                {
                    ghiChuSach = string.Join(" | ", parts);
                }
            }

            var sb = new StringBuilder();
            sb.Append("<div style='font-family:Segoe UI,Arial,sans-serif;max-width:720px;margin:0 auto;border:1px solid #cbd5e1;border-radius:12px;padding:24px;color:#0f172a;'>");
            sb.Append("<div style='display:flex;justify-content:space-between;border-bottom:2px solid #0f172a;padding-bottom:14px;margin-bottom:16px;'>");
            sb.Append("<div><h2 style='margin:0;color:#354fc4;'>NOVEASTORE</h2><div style='font-size:13px;color:#475569;'>Hóa đơn điện tử / Xác nhận đơn hàng</div></div>");
            sb.Append("<div style='text-align:right;font-size:13px;line-height:1.6;'>");
            sb.Append($"<div><strong>Mã hóa đơn:</strong> #HD-{donHang.MaDonHang}</div>");
            sb.Append($"<div><strong>Mã đơn hàng:</strong> #{donHang.MaDonHang}</div>");
            sb.Append($"<div><strong>Ngày đặt:</strong> {donHang.NgayDatHang:dd/MM/yyyy HH:mm}</div>");
            if (daHoanThanh)
            {
                sb.Append($"<div><strong>Ngày giao thành công:</strong> <span style='color:#15803d;font-weight:700;'>{ngayGiao:dd/MM/yyyy HH:mm}</span></div>");
            }
            sb.Append($"<div><strong>Trạng thái:</strong> {HttpUtility.HtmlEncode(donHang.TrangThaiDonHang)}</div>");
            sb.Append("</div></div>");

            sb.Append("<table style='width:100%;margin-bottom:16px;font-size:13.5px;'><tr>");
            sb.Append("<td style='vertical-align:top;width:50%;'>");
            sb.Append("<strong>Thông tin khách hàng</strong><br/>");
            sb.Append($"Người nhận: {HttpUtility.HtmlEncode(donHang.TenNguoiNhan)}<br/>");
            sb.Append($"SĐT: {HttpUtility.HtmlEncode(sdt)}<br/>");
            sb.Append($"Địa chỉ: {HttpUtility.HtmlEncode(donHang.DiaChiGiaoHang ?? "—")}");
            sb.Append("</td><td style='vertical-align:top;width:50%;'>");
            sb.Append("<strong>Thanh toán &amp; ghi chú</strong><br/>");
            sb.Append($"Phương thức: {HttpUtility.HtmlEncode(donHang.PhuongThucThanhToan ?? "—")}<br/>");
            sb.Append($"Tình trạng: {HttpUtility.HtmlEncode(donHang.TrangThaiThanhToan ?? "—")}<br/>");
            sb.Append($"Ghi chú: {HttpUtility.HtmlEncode(ghiChuSach)}");
            sb.Append("</td></tr></table>");

            sb.Append("<table style='width:100%;border-collapse:collapse;font-size:13px;margin-bottom:16px;'>");
            sb.Append("<thead><tr style='background:#f1f5f9;'>");
            sb.Append("<th style='padding:8px;border-bottom:2px solid #0f172a;text-align:left;'>STT</th>");
            sb.Append("<th style='padding:8px;border-bottom:2px solid #0f172a;text-align:left;'>Sản phẩm</th>");
            sb.Append("<th style='padding:8px;border-bottom:2px solid #0f172a;text-align:left;'>Size / Màu</th>");
            sb.Append("<th style='padding:8px;border-bottom:2px solid #0f172a;text-align:center;'>SL</th>");
            sb.Append("<th style='padding:8px;border-bottom:2px solid #0f172a;text-align:right;'>Đơn giá</th>");
            sb.Append("<th style='padding:8px;border-bottom:2px solid #0f172a;text-align:right;'>Thành tiền</th>");
            sb.Append("</tr></thead><tbody>");

            int stt = 1;
            foreach (var ct in donHang.ChiTietDonHangs)
            {
                decimal thanhTien = ct.SoLuong * ct.DonGia;
                sb.Append("<tr>");
                sb.Append($"<td style='padding:8px;border-bottom:1px solid #e2e8f0;'>{stt++}</td>");
                sb.Append($"<td style='padding:8px;border-bottom:1px solid #e2e8f0;'>{HttpUtility.HtmlEncode(ct.TenSanPham)}</td>");
                sb.Append($"<td style='padding:8px;border-bottom:1px solid #e2e8f0;'>{HttpUtility.HtmlEncode(ct.KichCo)} / {HttpUtility.HtmlEncode(ct.MauSac)}</td>");
                sb.Append($"<td style='padding:8px;border-bottom:1px solid #e2e8f0;text-align:center;'>{ct.SoLuong}</td>");
                sb.Append($"<td style='padding:8px;border-bottom:1px solid #e2e8f0;text-align:right;'>{ct.DonGia:N0} đ</td>");
                sb.Append($"<td style='padding:8px;border-bottom:1px solid #e2e8f0;text-align:right;'>{thanhTien:N0} đ</td>");
                sb.Append("</tr>");
            }
            sb.Append("</tbody></table>");

            string tongTienText = daHuy ? "0 đ (Đơn đã hủy)" : $"{donHang.TongTien:N0} đ";
            sb.Append($"<div style='text-align:right;font-size:16px;'><strong>Tổng cộng thanh toán: <span style='color:#354fc4;font-size:20px;'>{tongTienText}</span></strong></div>");
            sb.Append("<p style='margin-top:20px;font-size:12.5px;color:#64748b;text-align:center;'>Cảm ơn quý khách đã mua sắm tại NOVEASTORE!</p>");
            sb.Append("</div>");

            // Tài khoản gửi mail lấy từ Secrets.config (không lên git), xem Secrets.example.config
            string smtpUser = ConfigurationManager.AppSettings["SmtpUser"];
            string smtpPass = ConfigurationManager.AppSettings["SmtpPassword"];
            if (string.IsNullOrWhiteSpace(smtpUser) || string.IsNullOrWhiteSpace(smtpPass))
            {
                TempData["ErrorMessage"] = "Chưa cấu hình email gửi hóa đơn: tạo Secrets.config từ Secrets.example.config và điền SmtpPassword.";
                return RedirectToAction("Invoice", new { id = id });
            }

            try
            {
                using (var mail = new MailMessage())
                {
                    mail.To.Add(diaChiEmail);
                    mail.Subject = $"[NOVEASTORE] Hóa đơn điện tử đơn hàng #{donHang.MaDonHang}";
                    mail.Body = sb.ToString();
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

                TempData["SuccessMessage"] = $"Đã gửi hóa đơn điện tử #{donHang.MaDonHang} tới email {diaChiEmail} thành công.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Gửi email thất bại (kiểm tra SmtpUser/SmtpPassword trong Secrets.config): " + ex.Message;
            }

            return RedirectToAction("Invoice", new { id = id });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}