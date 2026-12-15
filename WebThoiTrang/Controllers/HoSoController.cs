using System;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using WebThoiTrang.Helpers;
using WebThoiTrang.Models;
using WebThoiTrang.Models.ViewModel;

namespace WebThoiTrang.Controllers
{
    // Trang tài khoản của người đang đăng nhập: hồ sơ, đổi mật khẩu, đơn hàng của tôi
    public class HoSoController : Controller
    {
        private WebThoiTrangEntities db = new WebThoiTrangEntities();
        private const int CoTrang = 10;

        // Chưa đăng nhập: về Trang chủ, bật popup đăng nhập, đăng nhập xong quay lại đúng trang này.
        // Không dùng [Authorize] vì trang đăng nhập sẽ chuyển ngược về trang này -> lặp chuyển hướng vô hạn.
        protected override void OnAuthorization(AuthorizationContext filterContext)
        {
            if (!AuthHelper.DaDangNhap())
            {
                string quayLai = Request.HttpMethod == "GET" ? Request.RawUrl : Url.Action("Index", "HoSo");
                filterContext.Result = RedirectToAction("Index", "Home", new { auth = "login", returnUrl = quayLai });
                return;
            }
            base.OnAuthorization(filterContext);
        }

        // Lấy người dùng hiện tại; null nếu tài khoản đã bị khóa hoặc không còn
        private NguoiDung NguoiDungHienTai()
        {
            return AuthHelper.LayNguoiDungHienTai(db);
        }

        // Tài khoản bị khóa trong lúc đang đăng nhập: đăng xuất luôn
        private ActionResult BuocDangXuat()
        {
            AuthHelper.DangXuat();
            GioHangHelper.XoaSession(Session);
            return RedirectToAction("Index", "Home");
        }

        // ================== HỒ SƠ ==================

        // GET: /HoSo
        public ActionResult Index()
        {
            var nd = NguoiDungHienTai();
            if (nd == null) return BuocDangXuat();

            return View(new HoSoVM
            {
                TenDangNhap = nd.TenDangNhap,
                NgayTao = nd.NgayTao,
                SoDonHang = nd.DonHangs.Count,
                HoVaTen = nd.HoVaTen,
                Email = nd.Email,
                SoDienThoai = nd.SoDienThoai,
                DiaChi = nd.DiaChi
            });
        }

        // POST: /HoSo
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Index(HoSoVM vm)
        {
            var nd = NguoiDungHienTai();
            if (nd == null) return BuocDangXuat();

            // Phần chỉ hiển thị luôn lấy lại từ DB, không tin dữ liệu gửi lên
            vm.TenDangNhap = nd.TenDangNhap;
            vm.NgayTao = nd.NgayTao;
            vm.SoDonHang = nd.DonHangs.Count;

            if (ModelState.IsValid)
            {
                string email = vm.Email.Trim();
                if (db.NguoiDungs.Any(u => u.Email == email && u.MaNguoiDung != nd.MaNguoiDung))
                    ModelState.AddModelError("Email", "Email này đã được dùng cho tài khoản khác.");
            }
            if (!ModelState.IsValid) return View(vm);

            nd.HoVaTen = vm.HoVaTen.Trim();
            nd.Email = vm.Email.Trim();
            nd.SoDienThoai = string.IsNullOrWhiteSpace(vm.SoDienThoai) ? null : vm.SoDienThoai.Trim();
            nd.DiaChi = string.IsNullOrWhiteSpace(vm.DiaChi) ? null : vm.DiaChi.Trim();
            db.SaveChanges();

            // Cấp lại cookie để tên mới hiện ngay trên header (giữ nguyên lựa chọn "Ghi nhớ")
            var identity = User.Identity as FormsIdentity;
            bool ghiNho = identity != null && identity.Ticket != null && identity.Ticket.IsPersistent;
            AuthHelper.DangNhap(Response, nd, ghiNho);

            TempData["ThanhCong"] = "Đã cập nhật thông tin tài khoản.";
            return RedirectToAction("Index");
        }

        // ================== ĐỔI MẬT KHẨU ==================

        // GET: /HoSo/DoiMatKhau
        public ActionResult DoiMatKhau()
        {
            if (NguoiDungHienTai() == null) return BuocDangXuat();
            return View(new DoiMatKhauVM());
        }

        // POST: /HoSo/DoiMatKhau
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult DoiMatKhau(DoiMatKhauVM vm)
        {
            var nd = NguoiDungHienTai();
            if (nd == null) return BuocDangXuat();

            if (ModelState.IsValid)
            {
                if (!MatKhauHelper.KiemTra(vm.MatKhauCu, nd.MatKhau))
                    ModelState.AddModelError("MatKhauCu", "Mật khẩu hiện tại không đúng.");
                else if (vm.MatKhauMoi == vm.MatKhauCu)
                    ModelState.AddModelError("MatKhauMoi", "Mật khẩu mới phải khác mật khẩu hiện tại.");
            }
            if (!ModelState.IsValid) return View(new DoiMatKhauVM());   // không trả lại mật khẩu đã gõ

            nd.MatKhau = MatKhauHelper.Bam(vm.MatKhauMoi);
            db.SaveChanges();

            TempData["ThanhCong"] = "Đổi mật khẩu thành công. Lần đăng nhập sau hãy dùng mật khẩu mới.";
            return RedirectToAction("DoiMatKhau");
        }

        // ================== ĐƠN HÀNG CỦA TÔI ==================

        // GET: /HoSo/DonHang?trangThai=...&trang=1
        public ActionResult DonHang(string trangThai, int trang = 1)
        {
            ThanhToanHelper.HuyDonQuaHanAnToan();

            var nd = NguoiDungHienTai();
            if (nd == null) return BuocDangXuat();
            if (trang < 1) trang = 1;

            int maNd = nd.MaNguoiDung;
            var donCuaToi = db.DonHangs.Where(d => d.MaNguoiDung == maNd);

            // Đếm theo trạng thái (gộp "Chờ xử lý" cũ vào "Chờ xác nhận")
            var dem = donCuaToi.GroupBy(d => d.TrangThaiDonHang)
                .Select(g => new { g.Key, SoLuong = g.Count() }).ToList();
            var demTheoTrangThai = TrangThaiDon.TatCa.ToDictionary(t => t, t => 0);
            foreach (var x in dem)
            {
                string key = TrangThaiDon.ChuanHoa(x.Key);
                if (demTheoTrangThai.ContainsKey(key)) demTheoTrangThai[key] += x.SoLuong;
            }

            var q = donCuaToi;
            if (!string.IsNullOrEmpty(trangThai))
            {
                if (trangThai == TrangThaiDon.ChoXacNhan)
                    q = q.Where(d => d.TrangThaiDonHang == TrangThaiDon.ChoXacNhan || d.TrangThaiDonHang == TrangThaiDon.ChoXuLyCu);
                else
                    q = q.Where(d => d.TrangThaiDonHang == trangThai);
            }

            int tong = q.Count();
            var items = q.OrderByDescending(d => d.NgayDatHang).ThenByDescending(d => d.MaDonHang)
                .Skip((trang - 1) * CoTrang).Take(CoTrang)
                .Select(d => new DonCuaToiItemVM
                {
                    MaDonHang = d.MaDonHang,
                    NgayDatHang = d.NgayDatHang,
                    TongTien = d.TongTien,
                    PhuongThucThanhToan = d.PhuongThucThanhToan,
                    TrangThaiThanhToan = d.TrangThaiThanhToan,
                    TrangThaiDonHang = d.TrangThaiDonHang,
                    SoSanPham = d.ChiTietDonHangs.Sum(c => (int?)c.SoLuong) ?? 0
                }).ToList();

            return View(new DonCuaToiListVM
            {
                Items = items,
                TrangThai = trangThai,
                Trang = trang,
                TongTrang = (int)Math.Ceiling(tong / (double)CoTrang),
                TongSoDon = dem.Sum(x => x.SoLuong),
                DemTheoTrangThai = demTheoTrangThai
            });
        }

        // GET: /HoSo/ChiTietDon/5
        public ActionResult ChiTietDon(int? id)
        {
            var nd = NguoiDungHienTai();
            if (nd == null) return BuocDangXuat();
            if (id == null) return RedirectToAction("DonHang");

            var don = db.DonHangs.Find(id);
            // Không phải đơn của mình thì báo không tìm thấy (không lộ là đơn có tồn tại)
            if (don == null || don.MaNguoiDung != nd.MaNguoiDung) return HttpNotFound();

            return View(new DonCuaToiChiTietVM
            {
                Don = don,
                ChiTiets = don.ChiTietDonHangs.OrderBy(c => c.MaChiTietDonHang).ToList(),
                // Giống luật ở GioHang/HuyDonHang: chỉ hủy được đơn Chờ xác nhận và chưa thanh toán
                CoTheHuy = TrangThaiDon.ChuanHoa(don.TrangThaiDonHang) == TrangThaiDon.ChoXacNhan
                           && string.Equals((don.TrangThaiThanhToan ?? "").Trim(), "Chưa thanh toán", StringComparison.OrdinalIgnoreCase)
            });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
