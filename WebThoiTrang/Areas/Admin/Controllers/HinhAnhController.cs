using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebThoiTrang.Areas.Admin.Models;
using WebThoiTrang.Helpers;
using WebThoiTrang.Models;

namespace WebThoiTrang.Areas.Admin.Controllers
{
    public class HinhAnhController : AdminBaseController
    {
        // GET: Admin/HinhAnh

        private WebThoiTrangEntities db = new WebThoiTrangEntities();
        private const int SoAnhToiDa = 5;
        public ActionResult Index(int? maSanPham)
        {
            if (maSanPham == null) return new HttpStatusCodeResult(400);
            var sp = db.SanPhams.Find(maSanPham);
            if (sp == null) return HttpNotFound();

            int ma = maSanPham.Value;
            var items = db.HinhAnhSanPhams
                .Where(h => h.MaSanPham == ma)
                .OrderBy(h => h.ThuTu).ThenBy(h => h.MaHinhAnh)
                .Select(h => new HinhAnhItemVM
                {
                    MaHinhAnh = h.MaHinhAnh,
                    DuongDanAnh = h.DuongDanAnh,
                    MauSac = h.MauSac,
                    ThuTu = h.ThuTu
                }).ToList();

            return View(new HinhAnhListVM
            {
                MaSanPham = sp.MaSanPham,
                TenSanPham = sp.TenSanPham,
                AnhDaiDien = sp.HinhAnhDaiDien,
                Items = items,
                MauSacs = DsMau(ma)
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Upload(int maSanPham, string mauSac, IEnumerable<HttpPostedFileBase> files)
        {
            var sp = db.SanPhams.Find(maSanPham);
            if (sp == null) return HttpNotFound();

            var ds = (files ?? Enumerable.Empty<HttpPostedFileBase>())
                .Where(f => f != null && f.ContentLength > 0).ToList();

            if (ds.Count == 0)
            {
                TempData["Loi"] = "Vui lòng chọn ít nhất một ảnh.";
                return RedirectToAction("Index", new { maSanPham = maSanPham });
            }
            if (ds.Count > SoAnhToiDa)
            {
                TempData["Loi"] = "Mỗi lần chỉ được tải tối đa " + SoAnhToiDa + " ảnh.";
                return RedirectToAction("Index", new { maSanPham = maSanPham });
            }

            string mau = string.IsNullOrWhiteSpace(mauSac) ? null : mauSac.Trim();
            if (mau != null && mau.Length > 50) return new HttpStatusCodeResult(400);

            // Kiểm tra TẤT CẢ ảnh trước khi lưu, để không lưu dở dang
            foreach (var f in ds)
            {
                string loi = AnhHelper.KiemTra(f);
                if (loi != null)
                {
                    TempData["Loi"] = loi;
                    return RedirectToAction("Index", new { maSanPham = maSanPham });
                }
            }

            int thuTu = db.HinhAnhSanPhams.Where(h => h.MaSanPham == maSanPham).Max(h => (int?)h.ThuTu) ?? 0;
            foreach (var f in ds)
            {
                thuTu++;
                db.HinhAnhSanPhams.Add(new HinhAnhSanPham
                {
                    MaSanPham = maSanPham,
                    MauSac = mau,
                    DuongDanAnh = AnhHelper.Luu(f),
                    ThuTu = thuTu
                });
            }
            db.SaveChanges();

            // Sản phẩm chưa có ảnh đại diện thì lấy ảnh đầu tiên
            if (string.IsNullOrEmpty(sp.HinhAnhDaiDien))
            {
                sp.HinhAnhDaiDien = db.HinhAnhSanPhams
                    .Where(h => h.MaSanPham == maSanPham)
                    .OrderBy(h => h.ThuTu)
                    .Select(h => h.DuongDanAnh).FirstOrDefault();
                db.SaveChanges();
            }

            TempData["ThanhCong"] = "Đã tải lên " + ds.Count + " ảnh.";
            return RedirectToAction("Index", new { maSanPham = maSanPham });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult DatDaiDien(int id)
        {
            var h = db.HinhAnhSanPhams.Find(id);
            if (h == null) return HttpNotFound();

            var sp = db.SanPhams.Find(h.MaSanPham);
            sp.HinhAnhDaiDien = h.DuongDanAnh;
            db.SaveChanges();

            TempData["ThanhCong"] = "Đã đặt làm ảnh đại diện.";
            return RedirectToAction("Index", new { maSanPham = h.MaSanPham });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Xoa(int id)
        {
            var h = db.HinhAnhSanPhams.Find(id);
            if (h == null) return HttpNotFound();

            int maSp = h.MaSanPham;
            string duongDan = h.DuongDanAnh;
            var sp = db.SanPhams.Find(maSp);

            db.HinhAnhSanPhams.Remove(h);
            db.SaveChanges();

            // Nếu vừa xóa đúng ảnh đang là ảnh đại diện thì chuyển sang ảnh khác (hoặc để trống)
            if (sp != null && sp.HinhAnhDaiDien == duongDan)
            {
                sp.HinhAnhDaiDien = db.HinhAnhSanPhams
                    .Where(x => x.MaSanPham == maSp)
                    .OrderBy(x => x.ThuTu)
                    .Select(x => x.DuongDanAnh).FirstOrDefault();
                db.SaveChanges();
            }

            // Chỉ xóa file khi không còn chỗ nào dùng đường dẫn này
            bool conDung = db.HinhAnhSanPhams.Any(x => x.DuongDanAnh == duongDan)
                        || db.SanPhams.Any(x => x.HinhAnhDaiDien == duongDan);
            if (!conDung) AnhHelper.Xoa(duongDan);

            TempData["ThanhCong"] = "Đã xóa ảnh.";
            return RedirectToAction("Index", new { maSanPham = maSp });
        }

        // Màu của chính sản phẩm xếp trước, rồi tới danh sách màu chung
        private IEnumerable<SelectListItem> DsMau(int maSanPham)
        {
            var mauCuaSp = db.BienTheSanPhams.Where(b => b.MaSanPham == maSanPham)
                .Select(b => b.MauSac).Distinct().ToList();
            return LuaChonBienThe.Tao(mauCuaSp.Concat(LuaChonBienThe.MauSac).Distinct(), null);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}