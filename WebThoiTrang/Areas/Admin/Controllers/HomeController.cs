using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using WebThoiTrang.Areas.Admin.Models;
using WebThoiTrang.Helpers;
using WebThoiTrang.Models;

namespace WebThoiTrang.Areas.Admin.Controllers
{
    // Trang Tổng quan (dashboard) của Admin: /Admin hoặc /Admin/Home
    public class HomeController : AdminBaseController
    {
        private WebThoiTrangEntities db = new WebThoiTrangEntities();
        private const int NguongSapHet = 5;   // tồn kho <= 5 thì coi là sắp hết

        public ActionResult Index()
        {
            DateTime homNay = DateTime.Today;
            DateTime dauThang = new DateTime(homNay.Year, homNay.Month, 1);
            DateTime tuNgay = homNay.AddDays(-6);   // 7 ngày gần nhất, tính cả hôm nay

            var vm = new TongQuanVM { NguongSapHet = NguongSapHet };

            // ---- Đơn hàng theo trạng thái ----
            var dem = db.DonHangs.GroupBy(d => d.TrangThaiDonHang)
                .Select(g => new { g.Key, SoLuong = g.Count() }).ToList();
            vm.DemTheoTrangThai = TrangThaiDon.TatCa.ToDictionary(t => t, t => 0);
            foreach (var x in dem)
            {
                string key = TrangThaiDon.ChuanHoa(x.Key);
                if (vm.DemTheoTrangThai.ContainsKey(key)) vm.DemTheoTrangThai[key] += x.SoLuong;
            }
            vm.TongSoDon = dem.Sum(x => x.SoLuong);

            // ---- Doanh thu: chỉ tính đơn đã giao ----
            var donDaGiao = db.DonHangs.Where(d => d.TrangThaiDonHang == TrangThaiDon.DaGiao);
            vm.DoanhThu = donDaGiao.Sum(d => (decimal?)d.TongTien) ?? 0;
            vm.DoanhThuThangNay = donDaGiao.Where(d => d.NgayDatHang >= dauThang)
                                           .Sum(d => (decimal?)d.TongTien) ?? 0;

            // ---- Sản phẩm, khách hàng ----
            vm.TongSoSanPham = db.SanPhams.Count();
            vm.SoSanPhamDangBan = db.SanPhams.Count(s => s.TrangThai);
            vm.SoKhachHang = db.NguoiDungs.Count(n => n.VaiTro == AuthHelper.VaiTroKhachHang);
            vm.SoTaiKhoanBiKhoa = db.NguoiDungs.Count(n => !n.TrangThai);

            // ---- Biểu đồ 7 ngày: số đơn và giá trị đơn đặt (không tính đơn đã hủy) ----
            var donBayNgay = db.DonHangs
                .Where(d => d.NgayDatHang >= tuNgay && d.TrangThaiDonHang != TrangThaiDon.DaHuy)
                .Select(d => new { d.NgayDatHang, d.TongTien })
                .ToList();   // ít dữ liệu nên gom nhóm theo ngày ở bộ nhớ cho đơn giản
            vm.BayNgay = Enumerable.Range(0, 7).Select(i =>
            {
                DateTime ngay = tuNgay.AddDays(i);
                var trongNgay = donBayNgay.Where(d => d.NgayDatHang.Date == ngay).ToList();
                return new TongQuanNgayVM
                {
                    Ngay = ngay,
                    SoDon = trongNgay.Count,
                    GiaTri = trongNgay.Sum(d => d.TongTien)
                };
            }).ToList();

            // ---- 5 đơn mới nhất ----
            vm.DonMoiNhat = db.DonHangs
                .OrderByDescending(d => d.NgayDatHang).ThenByDescending(d => d.MaDonHang)
                .Take(5)
                .Select(d => new TongQuanDonVM
                {
                    MaDonHang = d.MaDonHang,
                    TenNguoiNhan = d.TenNguoiNhan,
                    NgayDatHang = d.NgayDatHang,
                    TongTien = d.TongTien,
                    TrangThaiDonHang = d.TrangThaiDonHang
                }).ToList();

            // ---- Biến thể sắp hết hàng (chỉ biến thể và sản phẩm đang bán) ----
            var sapHet = db.BienTheSanPhams
                .Where(b => b.TrangThai && b.SanPham.TrangThai && b.SoLuongTon <= NguongSapHet);
            vm.SoBienTheSapHet = sapHet.Count();
            vm.SapHetHang = sapHet
                .OrderBy(b => b.SoLuongTon).ThenBy(b => b.SanPham.TenSanPham)
                .Take(8)
                .Select(b => new TongQuanSapHetVM
                {
                    MaBienThe = b.MaBienThe,
                    MaSanPham = b.MaSanPham,
                    TenSanPham = b.SanPham.TenSanPham,
                    MauSac = b.MauSac,
                    KichCo = b.KichCo,
                    SoLuongTon = b.SoLuongTon
                }).ToList();

            // ---- Top 5 sản phẩm bán chạy (từ chi tiết các đơn không bị hủy) ----
            vm.BanChay = db.ChiTietDonHangs
                .Where(c => c.DonHang.TrangThaiDonHang != TrangThaiDon.DaHuy)
                .GroupBy(c => c.TenSanPham)
                .Select(g => new TongQuanBanChayVM
                {
                    TenSanPham = g.Key,
                    SoLuongBan = g.Sum(c => c.SoLuong),
                    DoanhThu = g.Sum(c => c.DonGia * c.SoLuong)
                })
                .OrderByDescending(x => x.SoLuongBan)
                .Take(5)
                .ToList();

            return View(vm);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
