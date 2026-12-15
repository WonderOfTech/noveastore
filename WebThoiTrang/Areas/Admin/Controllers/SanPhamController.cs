using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using WebThoiTrang.Areas.Admin.Models;
using WebThoiTrang.Models;
using WebThoiTrang.Helpers;
using System.Web;

namespace WebThoiTrang.Areas.Admin.Controllers
{
    public class SanPhamController : AdminBaseController
    {
        private WebThoiTrangEntities db = new WebThoiTrangEntities();
        private const int CoTrang = 10;

        public ActionResult Index(string tuKhoa, int? maDanhMuc, int trang = 1)
        {
            if (trang < 1) trang = 1;

            var q = db.SanPhams.AsQueryable();
            if (!string.IsNullOrWhiteSpace(tuKhoa))
                q = q.Where(s => s.TenSanPham.Contains(tuKhoa));
            if (maDanhMuc.HasValue)
                q = q.Where(s => s.MaDanhMuc == maDanhMuc.Value);

            int tong = q.Count();
            var items = q.OrderByDescending(s => s.MaSanPham)
                .Skip((trang - 1) * CoTrang).Take(CoTrang)
                .Select(s => new SanPhamItemVM
                {
                    MaSanPham = s.MaSanPham,
                    TenSanPham = s.TenSanPham,
                    TenDanhMuc = s.DanhMuc.TenDanhMuc,
                    HinhAnh = s.HinhAnhDaiDien,
                    GiaTu = s.BienTheSanPhams.Where(b => b.TrangThai).Min(b => (decimal?)b.GiaBan),
                    SoBienThe = s.BienTheSanPhams.Count(),
                    TongTon = s.BienTheSanPhams.Sum(b => (int?)b.SoLuongTon) ?? 0,
                    TrangThai = s.TrangThai,
                    NgayTao = s.NgayTao
                }).ToList();

            return View(new SanPhamListVM
            {
                Items = items,
                TuKhoa = tuKhoa,
                MaDanhMuc = maDanhMuc,
                Trang = trang,
                TongTrang = (int)Math.Ceiling(tong / (double)CoTrang),
                DanhMucs = DsDanhMuc(maDanhMuc)
            });
        }

        public ActionResult Create()
        {
            return View(new SanPhamFormVM { TrangThai = true, DanhMucs = DsDanhMuc(null) });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Create(SanPhamFormVM vm, HttpPostedFileBase fileAnhDaiDien)
        {
            KiemTraDanhMuc(vm);
            bool coAnh = fileAnhDaiDien != null && fileAnhDaiDien.ContentLength > 0;
            if (coAnh)
            {
                var loi = AnhHelper.KiemTra(fileAnhDaiDien);
                if (loi != null) ModelState.AddModelError("HinhAnhDaiDien", loi);
            }
            if (!ModelState.IsValid)
            {
                vm.DanhMucs = DsDanhMuc(vm.MaDanhMuc);
                return View(vm);
            }

            var sp = new SanPham
            {
                TenSanPham = vm.TenSanPham.Trim(),
                MoTa = vm.MoTa,
                MaDanhMuc = vm.MaDanhMuc.Value,
                TrangThai = vm.TrangThai,
                HinhAnhDaiDien = coAnh ? AnhHelper.Luu(fileAnhDaiDien) : null,
                NgayTao = DateTime.Now
            };
            db.SanPhams.Add(sp);
            db.SaveChanges();
            TempData["ThanhCong"] = "Đã thêm sản phẩm.";
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(400);
            var sp = db.SanPhams.Find(id);
            if (sp == null) return HttpNotFound();

            return View(new SanPhamFormVM
            {
                MaSanPham = sp.MaSanPham,
                TenSanPham = sp.TenSanPham,
                MoTa = sp.MoTa,
                MaDanhMuc = sp.MaDanhMuc,
                HinhAnhDaiDien = sp.HinhAnhDaiDien,
                TrangThai = sp.TrangThai,
                DanhMucs = DsDanhMuc(sp.MaDanhMuc)
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Edit(SanPhamFormVM vm, HttpPostedFileBase fileAnhDaiDien)
        {
            var sp = db.SanPhams.Find(vm.MaSanPham);
            if (sp == null) return HttpNotFound();

            KiemTraDanhMuc(vm);
            bool coAnh = fileAnhDaiDien != null && fileAnhDaiDien.ContentLength > 0;
            if (coAnh)
            {
                var loi = AnhHelper.KiemTra(fileAnhDaiDien);
                if (loi != null) ModelState.AddModelError("HinhAnhDaiDien", loi);
            }
            if (!ModelState.IsValid)
            {
                vm.HinhAnhDaiDien = sp.HinhAnhDaiDien;     // hiển thị lại ảnh hiện tại
                vm.DanhMucs = DsDanhMuc(vm.MaDanhMuc);
                return View(vm);
            }

            string anhCu = sp.HinhAnhDaiDien;
            sp.TenSanPham = vm.TenSanPham.Trim();
            sp.MoTa = vm.MoTa;
            sp.MaDanhMuc = vm.MaDanhMuc.Value;
            sp.TrangThai = vm.TrangThai;
            if (coAnh) sp.HinhAnhDaiDien = AnhHelper.Luu(fileAnhDaiDien);
            db.SaveChanges();

            // Xóa ảnh cũ nếu đã thay và ảnh đó không còn nằm trong bộ ảnh
            if (coAnh && !string.IsNullOrEmpty(anhCu) && !db.HinhAnhSanPhams.Any(h => h.DuongDanAnh == anhCu))
                AnhHelper.Xoa(anhCu);

            TempData["ThanhCong"] = "Đã cập nhật sản phẩm.";
            return RedirectToAction("Index");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult DoiTrangThai(int id)
        {
            var sp = db.SanPhams.Find(id);
            if (sp == null) return HttpNotFound();
            sp.TrangThai = !sp.TrangThai;
            db.SaveChanges();
            TempData["ThanhCong"] = sp.TrangThai ? "Đã mở bán sản phẩm." : "Đã ẩn sản phẩm.";
            return RedirectToAction("Index");
        }

        private void KiemTraDanhMuc(SanPhamFormVM vm)
        {
            if (vm.MaDanhMuc.HasValue && !db.DanhMucs.Any(d => d.MaDanhMuc == vm.MaDanhMuc.Value))
                ModelState.AddModelError("MaDanhMuc", "Danh mục không hợp lệ");
        }

        private IEnumerable<SelectListItem> DsDanhMuc(int? chon)
        {
            return db.DanhMucs.OrderBy(d => d.TenDanhMuc).ToList().Select(d => new SelectListItem
            {
                Value = d.MaDanhMuc.ToString(),
                Text = d.TenDanhMuc + (d.TrangThai ? "" : " (đang ẩn)"),
                Selected = chon == d.MaDanhMuc
            });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}