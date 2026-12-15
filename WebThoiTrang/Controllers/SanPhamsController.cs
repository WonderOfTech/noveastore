using System;
using System.Linq;
using System.Web.Mvc;
using WebThoiTrang.Models;
using WebThoiTrang.Models.ViewModel;

namespace WebThoiTrang.Controllers
{
    public class SanPhamController : Controller
    {
        private WebThoiTrangEntities db = new WebThoiTrangEntities();

        // GET: /SanPham/ChiTiet/5
        public ActionResult ChiTiet(int id)
        {
            var sp = db.SanPhams.Find(id);
            // Sản phẩm đã ẩn, hoặc thuộc danh mục đã ẩn, thì khách không xem được
            if (sp == null || !sp.TrangThai || (sp.DanhMuc != null && !sp.DanhMuc.TrangThai))
                return HttpNotFound();

            var bienThes = sp.BienTheSanPhams
                .Where(b => b.TrangThai)
                .OrderBy(b => ThuTuSize(b.KichCo)).ThenBy(b => b.MauSac)
                .Select(b => new BienTheChiTietVM
                {
                    MaBienThe = b.MaBienThe,
                    KichCo = b.KichCo,
                    MauSac = b.MauSac,
                    GiaBan = b.GiaBan,
                    SoLuongTon = b.SoLuongTon
                }).ToList();

            var anhs = sp.HinhAnhSanPhams
                .OrderBy(h => h.ThuTu).ThenBy(h => h.MaHinhAnh)
                .Select(h => new AnhChiTietVM { DuongDan = h.DuongDanAnh, MauSac = h.MauSac })
                .ToList();
            // Chưa có bộ ảnh thì dùng ảnh đại diện
            if (anhs.Count == 0 && !string.IsNullOrEmpty(sp.HinhAnhDaiDien))
                anhs.Add(new AnhChiTietVM { DuongDan = sp.HinhAnhDaiDien });

            var lienQuan = db.SanPhams
                .Where(s => s.MaDanhMuc == sp.MaDanhMuc && s.MaSanPham != sp.MaSanPham && s.TrangThai)
                .OrderByDescending(s => s.MaSanPham)
                .Take(4)
                .Select(s => new SanPhamLienQuanVM
                {
                    MaSanPham = s.MaSanPham,
                    TenSanPham = s.TenSanPham,
                    HinhAnh = s.HinhAnhDaiDien,
                    GiaTu = s.BienTheSanPhams.Where(b => b.TrangThai).Min(b => (decimal?)b.GiaBan)
                }).ToList();

            return View("~/Views/sanphams/Details.cshtml", new SanPhamChiTietVM
            {
                MaSanPham = sp.MaSanPham,
                TenSanPham = sp.TenSanPham,
                MoTa = sp.MoTa,
                MaDanhMuc = sp.MaDanhMuc,
                TenDanhMuc = sp.DanhMuc != null ? sp.DanhMuc.TenDanhMuc : "",
                HinhAnhDaiDien = sp.HinhAnhDaiDien,
                Anhs = anhs,
                BienThes = bienThes,
                MauSacs = bienThes.Select(b => b.MauSac).Distinct().ToList(),
                KichCos = bienThes.Select(b => b.KichCo).Distinct().ToList(),
                LienQuan = lienQuan,
                GiaThapNhat = bienThes.Count > 0 ? bienThes.Min(b => b.GiaBan) : (decimal?)null,
                GiaCaoNhat = bienThes.Count > 0 ? bienThes.Max(b => b.GiaBan) : (decimal?)null,
                TongTon = bienThes.Sum(b => b.SoLuongTon)
            });
        }

        public ActionResult Detail(int id)
        {
            return ChiTiet(id);
        }

        // Xếp size theo thứ tự XS, S, M, L, XL, 2XL, Free size; size lạ xếp cuối
        private static int ThuTuSize(string kichCo)
        {
            int i = Array.IndexOf(LuaChonBienThe.KichCo, kichCo);
            return i < 0 ? 99 : i;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
