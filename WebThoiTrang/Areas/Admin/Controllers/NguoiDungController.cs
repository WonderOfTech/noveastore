using System;
using System.Linq;
using System.Web.Mvc;
using WebThoiTrang.Areas.Admin.Models;
using WebThoiTrang.Helpers;
using WebThoiTrang.Models;

namespace WebThoiTrang.Areas.Admin.Controllers
{
    public class NguoiDungController : AdminBaseController
    {
        private WebThoiTrangEntities db = new WebThoiTrangEntities();
        private const int CoTrang = 10;

        // GET: Admin/NguoiDung?tuKhoa=&vaiTro=&trangThai=&trang=1
        public ActionResult Index(string tuKhoa, string vaiTro, string trangThai, int trang = 1)
        {
            if (trang < 1) trang = 1;
            var q = db.NguoiDungs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string tk = tuKhoa.Trim();
                q = q.Where(u => u.TenDangNhap.Contains(tk) || u.HoVaTen.Contains(tk)
                              || u.Email.Contains(tk) || u.SoDienThoai.Contains(tk));
            }
            if (vaiTro == AuthHelper.VaiTroAdmin || vaiTro == AuthHelper.VaiTroKhachHang)
                q = q.Where(u => u.VaiTro == vaiTro);
            if (trangThai == "hoatdong") q = q.Where(u => u.TrangThai);
            else if (trangThai == "khoa") q = q.Where(u => !u.TrangThai);

            int tong = q.Count();
            var items = q.OrderByDescending(u => u.NgayTao).ThenByDescending(u => u.MaNguoiDung)
                .Skip((trang - 1) * CoTrang).Take(CoTrang)
                .Select(u => new NguoiDungItemVM
                {
                    MaNguoiDung = u.MaNguoiDung,
                    TenDangNhap = u.TenDangNhap,
                    HoVaTen = u.HoVaTen,
                    Email = u.Email,
                    SoDienThoai = u.SoDienThoai,
                    VaiTro = u.VaiTro,
                    TrangThai = u.TrangThai,
                    NgayTao = u.NgayTao,
                    SoDonHang = u.DonHangs.Count()
                }).ToList();

            return View(new NguoiDungListVM
            {
                Items = items,
                TuKhoa = tuKhoa,
                VaiTro = vaiTro,
                TrangThai = trangThai,
                Trang = trang,
                TongTrang = (int)Math.Ceiling(tong / (double)CoTrang),
                TongSo = db.NguoiDungs.Count(),
                SoAdmin = db.NguoiDungs.Count(u => u.VaiTro == AuthHelper.VaiTroAdmin),
                SoKhachHang = db.NguoiDungs.Count(u => u.VaiTro == AuthHelper.VaiTroKhachHang),
                SoBiKhoa = db.NguoiDungs.Count(u => !u.TrangThai),
                MaNguoiDungHienTai = AuthHelper.LayMaNguoiDung()
            });
        }

        // GET: Admin/NguoiDung/ChiTiet/5
        public ActionResult ChiTiet(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(400);
            var nd = db.NguoiDungs.Find(id);
            if (nd == null) return HttpNotFound();

            var donHangs = nd.DonHangs.ToList();
            return View(new NguoiDungChiTietVM
            {
                NguoiDung = nd,
                LaChinhMinh = nd.MaNguoiDung == AuthHelper.LayMaNguoiDung(),
                LaAdminCuoiCung = LaAdminCuoiCung(nd),
                SoDonHang = donHangs.Count,
                TongChiTieu = donHangs.Where(d => TrangThaiDon.ChuanHoa(d.TrangThaiDonHang) != TrangThaiDon.DaHuy).Sum(d => d.TongTien),
                DonGanDay = donHangs.OrderByDescending(d => d.NgayDatHang).Take(5)
                    .Select(d => new DonHangItemVM
                    {
                        MaDonHang = d.MaDonHang,
                        NgayDatHang = d.NgayDatHang,
                        TongTien = d.TongTien,
                        PhuongThucThanhToan = d.PhuongThucThanhToan,
                        TrangThaiThanhToan = d.TrangThaiThanhToan,
                        TrangThaiDonHang = d.TrangThaiDonHang
                    }).ToList()
            });
        }

        // GET: Admin/NguoiDung/TaoMoi
        public ActionResult TaoMoi()
        {
            return View(new TaoNguoiDungVM { VaiTro = AuthHelper.VaiTroAdmin });
        }

        // POST: Admin/NguoiDung/TaoMoi
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult TaoMoi(TaoNguoiDungVM vm)
        {
            string tenDangNhap = (vm.TenDangNhap ?? "").Trim();
            string email = (vm.Email ?? "").Trim();

            if (vm.VaiTro != AuthHelper.VaiTroAdmin && vm.VaiTro != AuthHelper.VaiTroKhachHang)
                ModelState.AddModelError("VaiTro", "Vai trò không hợp lệ.");
            if (db.NguoiDungs.Any(u => u.TenDangNhap == tenDangNhap))
                ModelState.AddModelError("TenDangNhap", "Tên đăng nhập này đã có người dùng.");
            if (db.NguoiDungs.Any(u => u.Email == email))
                ModelState.AddModelError("Email", "Email này đã được dùng cho tài khoản khác.");

            if (!ModelState.IsValid) return View(vm);

            var nd = new NguoiDung
            {
                TenDangNhap = tenDangNhap,
                MatKhau = MatKhauHelper.Bam(vm.MatKhau),
                HoVaTen = vm.HoVaTen.Trim(),
                Email = email,
                SoDienThoai = string.IsNullOrWhiteSpace(vm.SoDienThoai) ? null : vm.SoDienThoai.Trim(),
                DiaChi = string.IsNullOrWhiteSpace(vm.DiaChi) ? null : vm.DiaChi.Trim(),
                VaiTro = vm.VaiTro,
                TrangThai = true,
                NgayTao = DateTime.Now
            };
            db.NguoiDungs.Add(nd);
            db.SaveChanges();

            TempData["ThanhCong"] = "Đã tạo tài khoản \"" + nd.TenDangNhap + "\".";
            return RedirectToAction("ChiTiet", new { id = nd.MaNguoiDung });
        }

        // POST: Admin/NguoiDung/DoiTrangThai/5  (khóa / mở khóa)
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult DoiTrangThai(int id)
        {
            var nd = db.NguoiDungs.Find(id);
            if (nd == null) return HttpNotFound();

            if (nd.TrangThai)
            {
                if (nd.MaNguoiDung == AuthHelper.LayMaNguoiDung())
                    return Loi(id, "Bạn không thể tự khóa tài khoản của chính mình.");
                if (LaAdminCuoiCung(nd))
                    return Loi(id, "Đây là tài khoản Admin cuối cùng đang hoạt động, không thể khóa.");
            }

            nd.TrangThai = !nd.TrangThai;
            db.SaveChanges();

            TempData["ThanhCong"] = nd.TrangThai
                ? "Đã mở khóa tài khoản \"" + nd.TenDangNhap + "\"."
                : "Đã khóa tài khoản \"" + nd.TenDangNhap + "\". Người này không thể đăng nhập nữa.";
            return RedirectToAction("ChiTiet", new { id });
        }

        // POST: Admin/NguoiDung/DoiVaiTro/5
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult DoiVaiTro(int id, string vaiTroMoi)
        {
            var nd = db.NguoiDungs.Find(id);
            if (nd == null) return HttpNotFound();

            if (vaiTroMoi != AuthHelper.VaiTroAdmin && vaiTroMoi != AuthHelper.VaiTroKhachHang)
                return Loi(id, "Vai trò không hợp lệ.");
            if (vaiTroMoi == nd.VaiTro)
                return RedirectToAction("ChiTiet", new { id });

            if (vaiTroMoi == AuthHelper.VaiTroKhachHang)
            {
                if (nd.MaNguoiDung == AuthHelper.LayMaNguoiDung())
                    return Loi(id, "Bạn không thể tự hạ quyền của chính mình.");
                if (LaAdminCuoiCung(nd))
                    return Loi(id, "Đây là tài khoản Admin cuối cùng đang hoạt động, không thể hạ quyền.");
            }

            nd.VaiTro = vaiTroMoi;
            db.SaveChanges();

            TempData["ThanhCong"] = "Đã đổi vai trò của \"" + nd.TenDangNhap + "\" thành "
                + (vaiTroMoi == AuthHelper.VaiTroAdmin ? "Admin" : "Khách hàng")
                + ". Thay đổi có hiệu lực từ lần đăng nhập kế tiếp của người đó.";
            return RedirectToAction("ChiTiet", new { id });
        }

        // POST: Admin/NguoiDung/DatLaiMatKhau/5
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult DatLaiMatKhau(int id, string matKhauMoi, string xacNhanMatKhau)
        {
            var nd = db.NguoiDungs.Find(id);
            if (nd == null) return HttpNotFound();

            if (string.IsNullOrEmpty(matKhauMoi) || matKhauMoi.Length < 6 || matKhauMoi.Length > 100)
                return Loi(id, "Mật khẩu mới phải từ 6 đến 100 ký tự.");
            if (matKhauMoi != xacNhanMatKhau)
                return Loi(id, "Mật khẩu xác nhận không khớp.");

            nd.MatKhau = MatKhauHelper.Bam(matKhauMoi);
            db.SaveChanges();

            TempData["ThanhCong"] = "Đã đặt lại mật khẩu cho \"" + nd.TenDangNhap + "\".";
            return RedirectToAction("ChiTiet", new { id });
        }

        // Tài khoản này là Admin đang hoạt động duy nhất còn lại?
        private bool LaAdminCuoiCung(NguoiDung nd)
        {
            if (nd.VaiTro != AuthHelper.VaiTroAdmin || !nd.TrangThai) return false;
            return db.NguoiDungs.Count(u => u.VaiTro == AuthHelper.VaiTroAdmin && u.TrangThai) <= 1;
        }

        private ActionResult Loi(int id, string thongBao)
        {
            TempData["Loi"] = thongBao;
            return RedirectToAction("ChiTiet", new { id });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
