
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using WebThoiTrang.Models;
using WebThoiTrang.Models.ViewModel;

namespace WebThoiTrang.Controllers
{
    public class HomeController : Controller
    {
        private WebThoiTrangEntities db =
            new WebThoiTrangEntities();

        public ActionResult Index(
            string searchTerm,
            int? page,
            string category)
        {
            var model = new HomeProductVM();

            string danhMuc = (category ?? "").Trim();
            string tuKhoa = (searchTerm ?? "").Trim();

            bool dangLocDanhMuc =
                !string.IsNullOrWhiteSpace(danhMuc);

            bool dangTimKiem =
                !string.IsNullOrWhiteSpace(tuKhoa);

            model.SearchTerm = tuKhoa;

            if (dangLocDanhMuc)
            {
                ViewBag.CategoryHienTai = danhMuc;
            }

            // Chỉ lấy sản phẩm đang được bán.
            var products = db.SanPhams
                .Where(p => p.TrangThai == true);

            // LỌC ĐÚNG DANH MỤC
            if (dangLocDanhMuc)
            {
                if (danhMuc.Equals(
                    "Áo",
                    StringComparison.OrdinalIgnoreCase))
                {
                    products = products.Where(p =>
                        p.DanhMuc.TenDanhMuc.Contains("Áo")
                        && !p.DanhMuc.TenDanhMuc.Contains("Áo Khoác"));
                }
                else
                {
                    products = products.Where(p =>
                        p.DanhMuc.TenDanhMuc.Contains(danhMuc));
                }
            }

            // TÌM KIẾM TRONG DANH SÁCH ĐÃ LỌC
            if (dangTimKiem)
            {
                products = products.Where(p =>
                    p.TenSanPham.Contains(tuKhoa));
            }

            int pageNumber = page.GetValueOrDefault(1);

            if (pageNumber < 1)
            {
                pageNumber = 1;
            }

            // TRANG DANH MỤC HOẶC TÌM KIẾM
            if (dangLocDanhMuc || dangTimKiem)
            {
                model.FeaturedProducts =
                    new List<SanPham>();

                // Danh mục hiển thị tối đa 50 sản phẩm/trang.
                // Nếu nhiều hơn sẽ có phân trang.
                int pageSize = dangLocDanhMuc ? 50 : 24;

                model.PageNumber = pageNumber;
                model.PageSize = pageSize;

                model.NewProducts = products
                    .OrderByDescending(p => p.MaSanPham)
                    .ToPagedList(pageNumber, pageSize);

                return View(model);
            }

            // TRANG CHỦ: LẤY 4 SẢN PHẨM NỔI BẬT
            model.FeaturedProducts = products
                .OrderByDescending(p => p.NgayTao)
                .ThenByDescending(p => p.MaSanPham)
                .Take(4)
                .ToList();

            // LẤY ID CỦA 4 SẢN PHẨM ĐÃ HIỂN THỊ
            var featuredIds = model.FeaturedProducts
                .Select(p => p.MaSanPham)
                .ToList();

            var newProducts = products
                .Where(p => !featuredIds.Contains(p.MaSanPham));

            int homePageSize = 8;

            model.PageNumber = pageNumber;
            model.PageSize = homePageSize;

            model.NewProducts = newProducts
                .OrderByDescending(p => p.MaSanPham)
                .ToPagedList(pageNumber, homePageSize);

            return View(model);
        }

        public ActionResult DanhSachSanPham(
            string searchTerm,
            int? page)
        {
            var products = db.SanPhams
                .Where(p => p.TrangThai == true);

            string tuKhoa = (searchTerm ?? "").Trim();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                products = products.Where(p =>
                    p.TenSanPham.Contains(tuKhoa));

                ViewBag.SearchTerm = tuKhoa;
            }

            int pageNumber = page.GetValueOrDefault(1);

            if (pageNumber < 1)
            {
                pageNumber = 1;
            }

            int pageSize = 12;

            var pagedProducts = products
                .OrderByDescending(p => p.MaSanPham)
                .ToPagedList(pageNumber, pageSize);

            return View(pagedProducts);
        }

        /// <summary>
        /// Trang mẫu design system (token + thành phần). Chỉ quản trị viên được xem.
        /// </summary>
        [HttpGet]
        public ActionResult StyleGuide()
        {
            if (!WebThoiTrang.Helpers.AuthHelper.DaDangNhap())
            {
                return RedirectToAction("DangNhap", "TaiKhoan", new { returnUrl = Url.Action("StyleGuide", "Home") });
            }

            if (!WebThoiTrang.Helpers.AuthHelper.LaAdmin())
            {
                return RedirectToAction("KhongCoQuyen", "TaiKhoan");
            }

            return View();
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
