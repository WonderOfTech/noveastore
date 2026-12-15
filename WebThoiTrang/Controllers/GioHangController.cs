
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using QRCoder;
using WebThoiTrang.Helpers;
using WebThoiTrang.Models;

namespace WebThoiTrang.Controllers
{
    public class GioHangItem
    {
        public BienTheSanPham BienThe { get; set; }
        public int SoLuong { get; set; }
    }

    public class GioHangController : Controller
    {
        private readonly WebThoiTrangEntities db = new WebThoiTrangEntities();

        // Chưa đăng nhập: về Trang chủ, bật popup đăng nhập, đăng nhập xong quay lại đúng trang.
        // Không dùng [Authorize] vì TaiKhoan/DangNhap chuyển ngược về returnUrl -> lặp chuyển hướng vô hạn
        // (giống cách đã sửa cho HoSoController).
        protected override void OnAuthorization(AuthorizationContext filterContext)
        {
            if (!AuthHelper.DaDangNhap())
            {
                string quayLai = Url.Action("Index", "GioHang");
                if (Request.HttpMethod == "GET")
                    quayLai = Request.RawUrl;
                else if (Request.UrlReferrer != null && Url.IsLocalUrl(Request.UrlReferrer.PathAndQuery))
                    quayLai = Request.UrlReferrer.PathAndQuery;   // vd: bấm "Thêm vào giỏ" ở trang chi tiết

                filterContext.Result = RedirectToAction("Index", "Home", new { auth = "login", returnUrl = quayLai });
                return;
            }
            base.OnAuthorization(filterContext);
        }

        private List<GioHangItem> LayGioHang()
        {
            return GioHangHelper.LayGioHangHienTai(db, Session);
        }

        private int? LayMaKhach()
        {
            return AuthHelper.LayMaNguoiDung();
        }

        private DonHang TimDonCuaKhach(int? maDonHang)
        {
            int? maKhach = LayMaKhach();
            if (!maKhach.HasValue || !maDonHang.HasValue)
                return null;

            return db.DonHangs.FirstOrDefault(x =>
                x.MaDonHang == maDonHang.Value &&
                x.MaNguoiDung == maKhach.Value);
        }

        // ===================== GIỎ HÀNG =====================

        [HttpGet]
        public ActionResult Index()
        {
            return View(LayGioHang());
        }

        [HttpGet]
        public ActionResult ThemVao()
        {
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemVao(int maBienThe, int soLuong)
        {
            int? maKhach = LayMaKhach();
            if (!maKhach.HasValue)
                return RedirectToAction("DangNhap", "TaiKhoan");

            var bt = db.BienTheSanPhams
                .Include(x => x.SanPham)
                .FirstOrDefault(x => x.MaBienThe == maBienThe);

            if (bt == null || !bt.TrangThai ||
                bt.SanPham == null || !bt.SanPham.TrangThai)
            {
                TempData["Loi"] = "Sản phẩm không còn được bán.";
                return RedirectToAction("Index", "GioHang");
            }

            if (soLuong <= 0 || soLuong > bt.SoLuongTon)
            {
                TempData["Loi"] = "Số lượng yêu cầu không hợp lệ hoặc vượt tồn kho.";
                return RedirectToAction("ChiTiet", "SanPham",
                    new { id = bt.MaSanPham });
            }

            try
            {
                GioHangHelper.ThemVaoDb(
                    db, maKhach.Value, maBienThe, soLuong);

                GioHangHelper.NapTuDb(db, Session, maKhach.Value);
                TempData["ThongBao"] = "Đã thêm sản phẩm vào giỏ hàng.";
                return RedirectToAction("Index");
            }
            catch
            {
                TempData["Loi"] = "Không thể thêm sản phẩm. Vui lòng kiểm tra tồn kho.";
                return RedirectToAction("ChiTiet", "SanPham",
                    new { id = bt.MaSanPham });
            }
        }

        [HttpGet]
        public ActionResult Xoa(int maBienThe)
        {
            int? maKhach = LayMaKhach();
            if (!maKhach.HasValue)
                return RedirectToAction("DangNhap", "TaiKhoan");

            GioHangHelper.XoaKhoiDb(db, maKhach.Value, maBienThe);
            GioHangHelper.NapTuDb(db, Session, maKhach.Value);
            return RedirectToAction("Index");
        }

        // ===================== TĂNG / GIẢM SỐ LƯỢNG =====================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThayDoi(int maBienThe, int thayDoi)
        {
            int? maKhach = LayMaKhach();
            if (!maKhach.HasValue)
                return RedirectToAction("DangNhap", "TaiKhoan");

            if (thayDoi != 1 && thayDoi != -1)
            {
                TempData["Loi"] = "Thao tác không hợp lệ.";
                return RedirectToAction("Index");
            }

            try
            {
                using (var tx = db.Database.BeginTransaction(
                    IsolationLevel.Serializable))
                {
                    var gio = db.GioHangs.FirstOrDefault(x =>
                        x.MaNguoiDung == maKhach.Value);

                    if (gio == null)
                    {
                        TempData["Loi"] = "Không tìm thấy giỏ hàng.";
                        return RedirectToAction("Index");
                    }

                    var khoa = db.Database.SqlQuery<int>(
                        "SELECT MaBienThe FROM dbo.BienTheSanPham WITH (UPDLOCK, HOLDLOCK) WHERE MaBienThe = @p0",
                        maBienThe).FirstOrDefault();

                    var bt = db.BienTheSanPhams
                        .Include(x => x.SanPham)
                        .FirstOrDefault(x => x.MaBienThe == maBienThe);

                    var ct = db.ChiTietGioHangs.FirstOrDefault(x =>
                        x.MaGioHang == gio.MaGioHang &&
                        x.MaBienThe == maBienThe);

                    if (khoa == 0 || bt == null || ct == null)
                    {
                        TempData["Loi"] = "Sản phẩm không còn trong giỏ hàng.";
                        return RedirectToAction("Index");
                    }

                    long soLuongMoi = (long)ct.SoLuong + thayDoi;

                    if (soLuongMoi < 1)
                    {
                        TempData["Loi"] =
                            "Số lượng tối thiểu là 1. Hãy nhấn Xóa nếu muốn bỏ sản phẩm.";
                        return RedirectToAction("Index");
                    }

                    if (thayDoi > 0 &&
                        (!bt.TrangThai ||
                         bt.SanPham == null ||
                         !bt.SanPham.TrangThai ||
                         soLuongMoi > bt.SoLuongTon))
                    {
                        TempData["Loi"] =
                            "Sản phẩm ngừng bán hoặc không đủ tồn kho.";
                        return RedirectToAction("Index");
                    }

                    ct.SoLuong = (int)soLuongMoi;
                    gio.NgayCapNhat = DateTime.Now;

                    db.SaveChanges();
                    tx.Commit();
                }

                GioHangHelper.NapTuDb(db, Session, maKhach.Value);
            }
            catch
            {
                TempData["Loi"] =
                    "Không thể cập nhật số lượng. Vui lòng thử lại.";
            }

            return RedirectToAction("Index");
        }

        // ===================== HỦY ĐƠN HÀNG =====================
        // Dùng chung cho trang HoSo/ChiTietDon: chỉ hủy đơn Chờ xác nhận, chưa thanh toán

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult HuyDonHang(int id)
        {
            int? maKhach = LayMaKhach();
            if (!maKhach.HasValue)
                return RedirectToAction("DangNhap", "TaiKhoan");

            try
            {
                using (var tx = db.Database.BeginTransaction(
                    IsolationLevel.Serializable))
                {
                    var khoa = db.Database.SqlQuery<int>(
                        "SELECT MaDonHang FROM dbo.DonHang WITH (UPDLOCK, HOLDLOCK) " +
                        "WHERE MaDonHang = @p0 AND MaNguoiDung = @p1",
                        id, maKhach.Value).FirstOrDefault();

                    var don = db.DonHangs
                        .Include(x => x.ChiTietDonHangs)
                        .FirstOrDefault(x =>
                            x.MaDonHang == id &&
                            x.MaNguoiDung == maKhach.Value);

                    if (khoa == 0 || don == null)
                    {
                        TempData["Loi"] = "Không tìm thấy đơn hàng.";
                        return RedirectToAction("ChiTietDon", "HoSo", new { id });
                    }

                    if (TrangThaiDon.ChuanHoa(don.TrangThaiDonHang)
                            != TrangThaiDon.ChoXacNhan ||
                        !string.Equals(
                            (don.TrangThaiThanhToan ?? "").Trim(),
                            "Chưa thanh toán",
                            StringComparison.OrdinalIgnoreCase))
                    {
                        TempData["Loi"] =
                            "Chỉ được hủy đơn chờ xác nhận và chưa thanh toán.";
                        return RedirectToAction("ChiTietDon", "HoSo", new { id });
                    }

                    if (don.PhuongThucThanhToan == "ZaloPay")
                    {
                        string sessionKey = "ZaloPay_" + don.MaDonHang;
                        string maGiaoDich =
                            Session[sessionKey + "_Ma"] as string;

                        if (!string.IsNullOrWhiteSpace(maGiaoDich))
                        {
                            TempData["Loi"] =
                                "Đơn ZaloPay đã có giao dịch. " +
                                "Vui lòng kiểm tra trạng thái thanh toán trước khi hủy.";
                            return RedirectToAction("ChiTietDon", "HoSo", new { id });
                        }
                    }

                    foreach (var ct in don.ChiTietDonHangs
                        .OrderBy(x => x.MaBienThe))
                    {
                        if (!ct.MaBienThe.HasValue)
                            throw new InvalidOperationException(
                                "Thiếu mã biến thể của sản phẩm.");

                        var bt = db.BienTheSanPhams
                            .FirstOrDefault(x =>
                                x.MaBienThe == ct.MaBienThe.Value);

                        if (bt == null)
                            throw new InvalidOperationException(
                                "Biến thể không tồn tại.");

                        bt.SoLuongTon = checked(
                            bt.SoLuongTon + ct.SoLuong);
                    }

                    don.TrangThaiDonHang = TrangThaiDon.DaHuy;
                    db.SaveChanges();
                    tx.Commit();
                }

                TempData["ThanhCong"] =
                    "Đã hủy đơn hàng #" + id + " và hoàn tồn kho.";
            }
            catch
            {
                TempData["Loi"] =
                    "Không thể hủy đơn hàng. Vui lòng thử lại.";
            }

            return RedirectToAction("ChiTietDon", "HoSo", new { id });
        }

        // ===================== MUA LẠI ĐƠN HÀNG =====================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult MuaLai(int id)
        {
            int? maKhach = LayMaKhach();
            if (!maKhach.HasValue)
                return RedirectToAction("DangNhap", "TaiKhoan");

            try
            {
                using (var tx = db.Database.BeginTransaction(
                    IsolationLevel.Serializable))
                {
                    var don = db.DonHangs
                        .Include(x => x.ChiTietDonHangs)
                        .FirstOrDefault(x =>
                            x.MaDonHang == id &&
                            x.MaNguoiDung == maKhach.Value);

                    if (don == null)
                    {
                        TempData["Loi"] = "Không tìm thấy đơn hàng.";
                        return RedirectToAction("ChiTietDon", "HoSo", new { id });
                    }

                    var chiTiet = don.ChiTietDonHangs.ToList();

                    if (!chiTiet.Any() ||
                        chiTiet.Any(x =>
                            !x.MaBienThe.HasValue || x.SoLuong < 1))
                    {
                        TempData["Loi"] =
                            "Đơn hàng không có sản phẩm hợp lệ để mua lại.";
                        return RedirectToAction("ChiTietDon", "HoSo", new { id });
                    }

                    var ds = chiTiet
                        .GroupBy(x => x.MaBienThe.Value)
                        .Select(g => new
                        {
                            MaBienThe = g.Key,
                            SoLuong = g.Sum(x => (long)x.SoLuong)
                        })
                        .OrderBy(x => x.MaBienThe)
                        .ToList();

                    var gio = db.GioHangs.FirstOrDefault(x =>
                        x.MaNguoiDung == maKhach.Value);

                    foreach (var item in ds)
                    {
                        var khoa = db.Database.SqlQuery<int>(
                            "SELECT MaBienThe FROM dbo.BienTheSanPham " +
                            "WITH (UPDLOCK, HOLDLOCK) WHERE MaBienThe = @p0",
                            item.MaBienThe).FirstOrDefault();

                        var bt = db.BienTheSanPhams
                            .Include(x => x.SanPham)
                            .FirstOrDefault(x =>
                                x.MaBienThe == item.MaBienThe);

                        if (khoa == 0 ||
                            bt == null ||
                            !bt.TrangThai ||
                            bt.SanPham == null ||
                            !bt.SanPham.TrangThai)
                        {
                            TempData["Loi"] =
                                "Một sản phẩm trong đơn cũ đã ngừng bán.";
                            return RedirectToAction("ChiTietDon", "HoSo", new { id });
                        }

                        int trongGio = gio == null ? 0 :
                            (db.ChiTietGioHangs
                                .Where(x =>
                                    x.MaGioHang == gio.MaGioHang &&
                                    x.MaBienThe == item.MaBienThe)
                                .Select(x => (int?)x.SoLuong)
                                .FirstOrDefault() ?? 0);

                        if (item.SoLuong + trongGio > bt.SoLuongTon)
                        {
                            TempData["Loi"] =
                                "Không đủ tồn kho: " +
                                bt.SanPham.TenSanPham +
                                " (" + bt.MauSac + "/" + bt.KichCo + "). " +
                                "Còn " + bt.SoLuongTon + " sản phẩm.";

                            return RedirectToAction("ChiTietDon", "HoSo", new { id });
                        }
                    }

                    if (gio == null)
                    {
                        gio = new GioHang
                        {
                            MaNguoiDung = maKhach.Value,
                            NgayTao = DateTime.Now,
                            NgayCapNhat = DateTime.Now
                        };

                        db.GioHangs.Add(gio);
                        db.SaveChanges();
                    }

                    foreach (var item in ds)
                    {
                        var ct = db.ChiTietGioHangs.FirstOrDefault(x =>
                            x.MaGioHang == gio.MaGioHang &&
                            x.MaBienThe == item.MaBienThe);

                        if (ct == null)
                        {
                            db.ChiTietGioHangs.Add(
                                new ChiTietGioHang
                                {
                                    MaGioHang = gio.MaGioHang,
                                    MaBienThe = item.MaBienThe,
                                    SoLuong = checked((int)item.SoLuong)
                                });
                        }
                        else
                        {
                            ct.SoLuong = checked(
                                ct.SoLuong + (int)item.SoLuong);
                        }
                    }

                    gio.NgayCapNhat = DateTime.Now;
                    db.SaveChanges();
                    tx.Commit();
                }

                GioHangHelper.NapTuDb(
                    db, Session, maKhach.Value);

                TempData["ThongBao"] =
                    "Đã thêm sản phẩm của đơn #" + id +
                    " vào giỏ. Giá được tính theo giá hiện tại.";

                return RedirectToAction("Index");
            }
            catch
            {
                TempData["Loi"] =
                    "Không thể mua lại đơn hàng. Vui lòng thử lại.";

                return RedirectToAction("ChiTietDon", "HoSo", new { id });
            }
        }

        // ===================== TRANG THANH TOÁN =====================

        [HttpGet]
        public ActionResult ThanhToan()
        {
            var gio = LayGioHang();

            if (gio == null || gio.Count == 0)
            {
                TempData["Loi"] = "Giỏ hàng đang trống.";
                return RedirectToAction("Index");
            }

            ViewBag.NguoiDung =
                AuthHelper.LayNguoiDungHienTai(db);

            return View(gio);
        }

        // ===================== ĐẶT HÀNG =====================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DatHang(
            string hoTen,
            string soDienThoai,
            string diaChi,
            string email,
            string ghiChu,
            string phuongThucThanhToan)
        {
            int? maKhach = LayMaKhach();

            if (!maKhach.HasValue)
                return RedirectToAction("DangNhap", "TaiKhoan");

            var gio = LayGioHang();

            if (gio == null || gio.Count == 0)
            {
                TempData["Loi"] = "Giỏ hàng đang trống.";
                return RedirectToAction("Index");
            }

            if (string.IsNullOrWhiteSpace(hoTen) ||
                string.IsNullOrWhiteSpace(soDienThoai) ||
                string.IsNullOrWhiteSpace(diaChi))
            {
                TempData["Loi"] =
                    "Vui lòng nhập đầy đủ thông tin nhận hàng.";

                return RedirectToAction("ThanhToan");
            }

            if (phuongThucThanhToan != "COD" &&
                phuongThucThanhToan != "VNPay" &&
                phuongThucThanhToan != "QR" &&
                phuongThucThanhToan != "Bank" &&
                phuongThucThanhToan != "ZaloPay")
            {
                TempData["Loi"] =
                    "Phương thức thanh toán không hợp lệ.";

                return RedirectToAction("ThanhToan");
            }

            int maDonMoi = 0;

            try
            {
                using (var tx = db.Database.BeginTransaction(
                    IsolationLevel.Serializable))
                {
                    try
                    {
                        var chiTiet = new List<ChiTietDonHang>();
                        decimal tongTien = 0;

                        foreach (var item in gio)
                        {
                            if (item.BienThe == null ||
                                item.SoLuong <= 0)
                            {
                                TempData["Loi"] =
                                    "Giỏ hàng chứa sản phẩm không hợp lệ.";

                                tx.Rollback();
                                return RedirectToAction("Index");
                            }

                            var bt = db.BienTheSanPhams
                                .Include(x => x.SanPham)
                                .FirstOrDefault(x =>
                                    x.MaBienThe ==
                                    item.BienThe.MaBienThe);

                            if (bt == null ||
                                !bt.TrangThai ||
                                bt.SanPham == null ||
                                !bt.SanPham.TrangThai ||
                                bt.SoLuongTon < item.SoLuong)
                            {
                                TempData["Loi"] =
                                    "Có sản phẩm hết hàng hoặc không đủ tồn kho.";

                                tx.Rollback();
                                return RedirectToAction("Index");
                            }

                            decimal thanhTien =
                                bt.GiaBan * item.SoLuong;

                            tongTien += thanhTien;
                            bt.SoLuongTon -= item.SoLuong;

                            chiTiet.Add(new ChiTietDonHang
                            {
                                MaBienThe = bt.MaBienThe,
                                TenSanPham = bt.SanPham.TenSanPham,
                                KichCo = bt.KichCo,
                                MauSac = bt.MauSac,
                                SoLuong = item.SoLuong,
                                DonGia = bt.GiaBan,
                                ThanhTien = thanhTien
                            });
                        }

                        var don = new DonHang
                        {
                            MaNguoiDung = maKhach.Value,
                            TenNguoiNhan = hoTen.Trim(),
                            SoDienThoaiNhan = soDienThoai.Trim(),
                            EmailNguoiNhan =
                                string.IsNullOrWhiteSpace(email)
                                    ? null : email.Trim(),
                            DiaChiGiaoHang = diaChi.Trim(),
                            GhiChu =
                                string.IsNullOrWhiteSpace(ghiChu)
                                    ? null : ghiChu.Trim(),
                            NgayDatHang = DateTime.Now,
                            TongTien = tongTien,
                            PhuongThucThanhToan =
                                phuongThucThanhToan,
                            TrangThaiThanhToan = "Chưa thanh toán",
                            TrangThaiDonHang =
                                TrangThaiDon.ChoXacNhan
                        };

                        foreach (var ct in chiTiet)
                            don.ChiTietDonHangs.Add(ct);

                        db.DonHangs.Add(don);
                        db.SaveChanges();

                        maDonMoi = don.MaDonHang;
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
            catch
            {
                TempData["Loi"] =
                    "Không thể tạo đơn hàng. Vui lòng thử lại.";

                return RedirectToAction("ThanhToan");
            }

            try
            {
                GioHangHelper.XoaTatCaTrongDb(
                    db, maKhach.Value);

                GioHangHelper.NapTuDb(
                    db, Session, maKhach.Value);
            }
            catch
            {
                GioHangHelper.XoaSession(Session);
            }

            if (phuongThucThanhToan == "VNPay")
            {
                return RedirectToAction(
                    "ThanhToanVNPay",
                    new { maDonHang = maDonMoi });
            }

            if (phuongThucThanhToan == "QR" || phuongThucThanhToan == "Bank")
            {
                return RedirectToAction(
                    "ThanhToanQR",
                    new { maDonHang = maDonMoi });
            }

            if (phuongThucThanhToan == "ZaloPay")
            {
                return RedirectToAction(
                    "ThanhToanZaloPay",
                    new { maDonHang = maDonMoi });
            }

            return RedirectToAction(
                "ThanhCong",
                new { maDonHang = maDonMoi });
        }

        // ===================== ZALOPAY =====================

        [HttpGet]
        public async Task<ActionResult> ThanhToanZaloPay(
            int? maDonHang)
        {
            var don = TimDonCuaKhach(maDonHang);

            if (don == null)
                return HttpNotFound();

            if (don.PhuongThucThanhToan != "ZaloPay")
            {
                return RedirectToAction(
                    "ChiTietDonHang",
                    new { id = don.MaDonHang });
            }

            if (don.TrangThaiThanhToan == "Đã thanh toán")
            {
                return RedirectToAction(
                    "ChiTietDonHang",
                    new { id = don.MaDonHang });
            }

            string sessionKey = "ZaloPay_" + don.MaDonHang;

            string maGiaoDich =
                Session[sessionKey + "_Ma"] as string;

            string orderUrl =
                Session[sessionKey + "_Url"] as string;

            DateTime? thoiGianTao =
                Session[sessionKey + "_Time"] as DateTime?;

            if (string.IsNullOrWhiteSpace(maGiaoDich) ||
                string.IsNullOrWhiteSpace(orderUrl) ||
                !thoiGianTao.HasValue ||
                DateTime.UtcNow >=
                    thoiGianTao.Value.AddMinutes(15))
            {
                if (!string.IsNullOrWhiteSpace(maGiaoDich))
                {
                    try
                    {
                        var oldResult =
                            await ZaloPayHelper.KiemTraThanhToan(
                                maGiaoDich);

                        int oldCode =
                            (int?)oldResult["return_code"] ?? 0;

                        long oldAmount =
                            (long?)oldResult["amount"] ?? -1;

                        if (oldCode == 1 &&
                            oldAmount == don.TongTien)
                        {
                            don.TrangThaiThanhToan = "Đã thanh toán";
                            db.SaveChanges();

                            return RedirectToAction(
                                "ChiTietDonHang",
                                new { id = don.MaDonHang });
                        }

                        if (oldCode == 3)
                        {
                            TempData["Loi"] =
                                "Giao dịch cũ vẫn đang xử lý. " +
                                "Vui lòng kiểm tra lại sau.";

                            return RedirectToAction(
                                "ChiTietDonHang",
                                new { id = don.MaDonHang });
                        }
                    }
                    catch
                    {
                        TempData["Loi"] =
                            "Chưa xác minh được giao dịch trước. " +
                            "Vui lòng thử lại sau.";

                        return RedirectToAction(
                            "ChiTietDonHang",
                            new { id = don.MaDonHang });
                    }
                }

                int? maKhach = LayMaKhach();

                if (!maKhach.HasValue)
                    return RedirectToAction(
                        "DangNhap", "TaiKhoan");

                try
                {
                    maGiaoDich =
                        ZaloPayHelper.TaoMaGiaoDich(
                            don.MaDonHang);

                    var result =
                        await ZaloPayHelper.TaoThanhToan(
                            don.MaDonHang,
                            maKhach.Value,
                            don.TongTien,
                            maGiaoDich);

                    int returnCode =
                        (int?)result["return_code"] ?? 0;

                    orderUrl = (string)result["order_url"];

                    if (returnCode != 1 ||
                        string.IsNullOrWhiteSpace(orderUrl))
                    {
                        TempData["Loi"] =
                            "ZaloPay không tạo được giao dịch: " +
                            (string)result["return_message"];

                        return RedirectToAction(
                            "ChiTietDonHang",
                            new { id = don.MaDonHang });
                    }

                    Uri uri;

                    if (!Uri.TryCreate(
                            orderUrl,
                            UriKind.Absolute,
                            out uri) ||
                        uri.Scheme != Uri.UriSchemeHttps ||
                        !(uri.Host.Equals(
                            "zalopay.vn",
                            StringComparison.OrdinalIgnoreCase) ||
                          uri.Host.EndsWith(
                            ".zalopay.vn",
                            StringComparison.OrdinalIgnoreCase)))
                    {
                        TempData["Loi"] =
                            "URL thanh toán không hợp lệ.";

                        return RedirectToAction(
                            "ChiTietDonHang",
                            new { id = don.MaDonHang });
                    }

                    Session[sessionKey + "_Ma"] = maGiaoDich;
                    Session[sessionKey + "_Url"] = orderUrl;
                    Session[sessionKey + "_Time"] = DateTime.UtcNow;
                }
                catch
                {
                    TempData["Loi"] =
                        "Không thể kết nối ZaloPay Sandbox.";

                    return RedirectToAction(
                        "ChiTietDonHang",
                        new { id = don.MaDonHang });
                }
            }

            ViewBag.MaGiaoDich = maGiaoDich;
            ViewBag.ThoiGianTao =
                Session[sessionKey + "_Time"];

            return View(don);
        }

        // ===================== ẢNH QR ZALOPAY =====================

        [HttpGet]
        public ActionResult AnhQRZaloPay(int maDonHang)
        {
            var don = TimDonCuaKhach(maDonHang);

            if (don == null ||
                don.PhuongThucThanhToan != "ZaloPay")
                return HttpNotFound();

            string sessionKey = "ZaloPay_" + don.MaDonHang;

            string orderUrl =
                Session[sessionKey + "_Url"] as string;

            DateTime? thoiGianTao =
                Session[sessionKey + "_Time"] as DateTime?;

            if (string.IsNullOrWhiteSpace(orderUrl) ||
                !thoiGianTao.HasValue ||
                DateTime.UtcNow >=
                    thoiGianTao.Value.AddMinutes(15))
                return HttpNotFound();

            using (var generator = new QRCodeGenerator())
            using (var data = generator.CreateQrCode(
                orderUrl, QRCodeGenerator.ECCLevel.Q))
            using (var qr = new QRCode(data))
            using (var bitmap = qr.GetGraphic(12))
            using (var stream = new MemoryStream())
            {
                bitmap.Save(stream, ImageFormat.Png);

                Response.Cache.SetCacheability(
                    System.Web.HttpCacheability.NoCache);

                return File(
                    stream.ToArray(), "image/png");
            }
        }

        // ===================== KIỂM TRA ZALOPAY =====================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> KiemTraZaloPay(
            int maDonHang)
        {
            var don = TimDonCuaKhach(maDonHang);

            if (don == null)
                return HttpNotFound();

            if (don.PhuongThucThanhToan != "ZaloPay")
                return HttpNotFound();

            if (don.TrangThaiThanhToan == "Đã thanh toán")
            {
                return RedirectToAction(
                    "ChiTietDonHang",
                    new { id = don.MaDonHang });
            }

            string sessionKey = "ZaloPay_" + don.MaDonHang;

            string maGiaoDich =
                Session[sessionKey + "_Ma"] as string;

            if (string.IsNullOrWhiteSpace(maGiaoDich))
            {
                TempData["Loi"] =
                    "Không tìm thấy mã giao dịch. " +
                    "Cần kiểm tra lại giao dịch với cửa hàng.";

                return RedirectToAction(
                    "ChiTietDonHang",
                    new { id = don.MaDonHang });
            }

            try
            {
                var result =
                    await ZaloPayHelper.KiemTraThanhToan(
                        maGiaoDich);

                int returnCode =
                    (int?)result["return_code"] ?? 0;

                long amount =
                    (long?)result["amount"] ?? -1;

                if (returnCode == 1 &&
                    amount == don.TongTien)
                {
                    don.TrangThaiThanhToan =
                        "Đã thanh toán";

                    db.SaveChanges();

                    TempData["ThongBao"] =
                        "Thanh toán ZaloPay Sandbox thành công!";

                    return RedirectToAction(
                        "ChiTietDonHang",
                        new { id = don.MaDonHang });
                }

                if (returnCode == 1)
                {
                    TempData["Loi"] =
                        "Số tiền giao dịch không khớp đơn hàng.";
                }
                else if (returnCode == 3)
                {
                    TempData["Loi"] =
                        "Giao dịch đang xử lý. " +
                        "Vui lòng kiểm tra lại sau.";
                }
                else
                {
                    TempData["Loi"] =
                        "ZaloPay chưa xác nhận thanh toán. " +
                        "Vui lòng quét QR hoặc thử lại.";
                }
            }
            catch
            {
                TempData["Loi"] =
                    "Không kiểm tra được giao dịch lúc này.";
            }

            return RedirectToAction(
                "ThanhToanZaloPay",
                new { maDonHang = don.MaDonHang });
        }

        // ===================== TRANG ĐƠN HÀNG =====================

        [HttpGet]
        public ActionResult ThanhCong(int? maDonHang)
        {
            var don = TimDonCuaKhach(maDonHang);

            if (don == null)
                return HttpNotFound();

            return View(don);
        }

        [HttpGet]
        public ActionResult ThanhToanVNPay(int? maDonHang)
        {
            var don = TimDonCuaKhach(maDonHang);

            if (don == null)
                return HttpNotFound();

            if (don.PhuongThucThanhToan != "VNPay")
                return RedirectToAction(
                    "ChiTietDonHang",
                    new { id = don.MaDonHang });

            if (don.TrangThaiThanhToan == "Đã thanh toán")
                return RedirectToAction("ThanhCong", new { maDonHang = don.MaDonHang });

            ViewBag.VNPayDaCauHinh = VNPayHelper.DaCauHinh();
            return View(don);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChuyenHuongVNPay(int? maDonHang)
        {
            var don = TimDonCuaKhach(maDonHang);

            if (don == null)
                return HttpNotFound();

            if (don.PhuongThucThanhToan != "VNPay")
                return RedirectToAction("ChiTietDonHang", new { id = don.MaDonHang });

            if (don.TrangThaiThanhToan == "Đã thanh toán")
                return RedirectToAction("ThanhCong", new { maDonHang = don.MaDonHang });

            if (!VNPayHelper.DaCauHinh())
            {
                TempData["Loi"] = "Chưa cấu hình VnpTmnCode và VnpHashSecret trong Web.config hoặc Secrets.config.";
                return RedirectToAction("ThanhToanVNPay", new { maDonHang = don.MaDonHang });
            }

            string returnUrl = Url.Action("VNPayReturn", "GioHang", null, Request.Url.Scheme);
            string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"] ?? Request.UserHostAddress;
            string paymentUrl = VNPayHelper.TaoUrlThanhToan(don.MaDonHang, don.TongTien, returnUrl, ip);
            return Redirect(paymentUrl);
        }

        [HttpGet]
        public ActionResult VNPayReturn()
        {
            int maDonHang;
            string responseCode;
            string transactionStatus;
            long soTienVnd;

            if (!VNPayHelper.XacThucChuKy(
                Request.QueryString,
                out maDonHang,
                out responseCode,
                out transactionStatus,
                out soTienVnd))
            {
                TempData["Loi"] = "Chữ ký phản hồi từ VNPay không hợp lệ.";
                return RedirectToAction("DonHang", "HoSo");
            }

            var don = TimDonCuaKhach(maDonHang);
            if (don == null)
                return HttpNotFound();

            if (don.PhuongThucThanhToan != "VNPay")
                return RedirectToAction("ChiTietDonHang", new { id = don.MaDonHang });

            if (soTienVnd != (long)Math.Round(don.TongTien, 0))
            {
                TempData["Loi"] = "Số tiền thanh toán VNPay không khớp với đơn hàng.";
                return RedirectToAction("ThanhToanVNPay", new { maDonHang = don.MaDonHang });
            }

            if (responseCode == "00" && transactionStatus == "00")
            {
                if (don.TrangThaiThanhToan != "Đã thanh toán")
                {
                    don.TrangThaiThanhToan = "Đã thanh toán";
                    db.SaveChanges();
                }

                TempData["ThanhCong"] = "Thanh toán VNPay thành công!";
                return RedirectToAction("ThanhCong", new { maDonHang = don.MaDonHang });
            }

            TempData["Loi"] = "Thanh toán VNPay chưa hoàn tất (mã phản hồi: " + responseCode + ").";
            return RedirectToAction("ThanhToanVNPay", new { maDonHang = don.MaDonHang });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult XacNhanVNPayMoPhong(int? maDonHang)
        {
            var don = TimDonCuaKhach(maDonHang);

            if (don == null)
                return HttpNotFound();

            if (don.PhuongThucThanhToan != "VNPay")
                return RedirectToAction("ChiTietDonHang", new { id = don.MaDonHang });

            if (VNPayHelper.DaCauHinh())
                return RedirectToAction("ThanhToanVNPay", new { maDonHang = don.MaDonHang });

            if (don.TrangThaiThanhToan != "Đã thanh toán")
            {
                don.TrangThaiThanhToan = "Đã thanh toán";
                db.SaveChanges();
            }

            TempData["ThanhCong"] = "Đã xác nhận thanh toán VNPay (chế độ mô phỏng).";
            return RedirectToAction("ThanhCong", new { maDonHang = don.MaDonHang });
        }

        [HttpGet]
        public ActionResult ThanhToanQR(int? maDonHang)
        {
            var don = TimDonCuaKhach(maDonHang);

            if (don == null)
                return HttpNotFound();

            if (don.PhuongThucThanhToan != "QR" &&
                don.PhuongThucThanhToan != "Bank")
                return RedirectToAction(
                    "ChiTietDonHang",
                    new { id = don.MaDonHang });

            return View(don);
        }

        // Lịch sử đơn và chi tiết đơn của khách đã gộp về trang HoSo.
        // Giữ 2 action này để các link/redirect cũ (thanh toán ZaloPay, QR...) vẫn chạy.
        [HttpGet]
        public ActionResult LichSuDonHang()
        {
            return RedirectToAction("DonHang", "HoSo");
        }

        [HttpGet]
        public ActionResult ChiTietDonHang(int id)
        {
            return RedirectToAction("ChiTietDon", "HoSo", new { id });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}
