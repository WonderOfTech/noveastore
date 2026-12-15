using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Reflection;
using System.Web.Mvc;
using System.Web.Script.Serialization;

using WebThoiTrang.Models;

namespace WebThoiTrang.Areas.Admin.Controllers
{
    public class LoiNhuanController : AdminBaseController
    {
        private WebThoiTrangEntities db = new WebThoiTrangEntities();

        private const decimal HeSoGiaBanTrenVon = 1.2m; // Vốn + 20% = Giá sản phẩm

        private string ChuanHoaTrangThai(string trangThai)
        {
            var val = (trangThai ?? "").Trim();
            var lower = val.ToLower();

            if (lower == "đã giao" || lower == "đã hoàn thành")
                return "Đã hoàn thành";
            if (lower == "đã đi đơn" || lower == "đang giao" || lower == "đang giao hàng")
                return "Đang giao hàng";
            if (lower == "đang chờ xử lý" || lower == "chờ xác nhận")
                return "Chờ xác nhận";
            if (lower == "hủy đơn hàng" || lower == "đã hủy")
                return "Đã hủy";

            return string.IsNullOrWhiteSpace(val) ? "Không xác định" : val;
        }

        private bool LaDonHuy(string trangThai)
        {
            return ChuanHoaTrangThai(trangThai).Equals("Đã hủy", StringComparison.OrdinalIgnoreCase);
        }

        private bool LaDonHoanThanh(string trangThai)
        {
            return ChuanHoaTrangThai(trangThai).Equals("Đã hoàn thành", StringComparison.OrdinalIgnoreCase);
        }

        private bool LaDonDaThanhToan(string trangThaiThanhToan)
        {
            var val = (trangThaiThanhToan ?? "").Trim().ToLower();
            return val == "đã thanh toán" || val == "da thanh toan" || val == "paid";
        }

        private decimal? LayGiaVonTuThuocTinh(object obj)
        {
            if (obj == null) return null;
            string[] tenCotGiaVon =
            {
                "GiaVon",
                "GiaNhap",
                "GiaVonNhap",
                "GiaVonSanPham",
                "DonGiaNhap",
                "CostPrice"
            };

            var type = obj.GetType();
            foreach (var tenCot in tenCotGiaVon)
            {
                PropertyInfo prop = type.GetProperty(
                    tenCot,
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase
                );
                if (prop != null && prop.CanRead)
                {
                    object val = prop.GetValue(obj, null);
                    if (val != null)
                    {
                        if (val is decimal d) return d;
                        if (val is double dbVal) return (decimal)dbVal;
                        if (val is float fVal) return (decimal)fVal;
                        if (val is int iVal) return iVal;
                        if (decimal.TryParse(val.ToString(), out decimal parsed)) return parsed;
                    }
                }
            }
            return null;
        }

        private decimal TinhGiaVonDonVi(ChiTietDonHang ct, BienTheSanPham bienThe, out bool tuThuocTinh)
        {
            tuThuocTinh = false;

            decimal? giaVonThuocTinh = LayGiaVonTuThuocTinh(ct);
            if (!giaVonThuocTinh.HasValue && bienThe != null)
            {
                giaVonThuocTinh = LayGiaVonTuThuocTinh(bienThe);
                if (!giaVonThuocTinh.HasValue && bienThe.SanPham != null)
                {
                    giaVonThuocTinh = LayGiaVonTuThuocTinh(bienThe.SanPham);
                }
            }

            if (giaVonThuocTinh.HasValue && giaVonThuocTinh.Value > 0)
            {
                tuThuocTinh = true;
                return Math.Round(giaVonThuocTinh.Value, 0, MidpointRounding.AwayFromZero);
            }

            // Quy tắc: Vốn + 20% = Giá sản phẩm (DonGia) => Vốn = DonGia / 1.2
            decimal giaBan = ct != null ? ct.DonGia : 0m;
            if (giaBan <= 0m) return 0m;

            return Math.Round(giaBan / HeSoGiaBanTrenVon, 0, MidpointRounding.AwayFromZero);
        }

        // GET: Admin/LoiNhuan
        // GET: Admin/LoiNhuan/Index?mode=day|month|year&tuNgay=...&denNgay=...&chiHoanThanh=false
        public ActionResult Index(string mode = "month", DateTime? tuNgay = null, DateTime? denNgay = null, bool chiHoanThanh = false)
        {
            mode = (mode ?? "month").Trim().ToLower();
            if (mode != "day" && mode != "month" && mode != "year")
            {
                mode = "month";
            }

            var tatCaDonHang = db.DonHangs
                .Include(d => d.NguoiDung)
                .Include(d => d.ChiTietDonHangs)
                .ToList();

            var bienTheDict = db.BienTheSanPhams
                .Include(bt => bt.SanPham)
                .ToDictionary(bt => bt.MaBienThe);

            var donLoc = tatCaDonHang.AsEnumerable();
            if (tuNgay.HasValue)
            {
                var start = tuNgay.Value.Date;
                donLoc = donLoc.Where(d => d.NgayDatHang.Date >= start);
            }
            if (denNgay.HasValue)
            {
                var end = denNgay.Value.Date;
                donLoc = donLoc.Where(d => d.NgayDatHang.Date <= end);
            }

            var danhSachDonTrongKy = donLoc.ToList();

            // Thống kê tỷ lệ hủy đơn trên toàn bộ đơn trong phạm vi lọc
            int tongDonTrongKy = danhSachDonTrongKy.Count;
            int soDonHuy = danhSachDonTrongKy.Count(d => LaDonHuy(d.TrangThaiDonHang));
            double tyLeHuyDon = tongDonTrongKy > 0
                ? Math.Round((double)soDonHuy / tongDonTrongKy * 100.0, 2)
                : 0;

            // Bảng tỷ lệ hủy đơn theo kỳ (ngày / tháng / năm)
            var bangTyLeHuyTheoKy = new List<TyLeHuyKyItem>();
            if (mode == "year")
            {
                bangTyLeHuyTheoKy = danhSachDonTrongKy
                    .GroupBy(d => d.NgayDatHang.Year)
                    .OrderByDescending(g => g.Key)
                    .Select(g =>
                    {
                        int tong = g.Count();
                        int huy = g.Count(x => LaDonHuy(x.TrangThaiDonHang));
                        int hopLe = tong - huy;
                        return new TyLeHuyKyItem
                        {
                            KyLabel = "Năm " + g.Key,
                            TongDon = tong,
                            SoDonHuy = huy,
                            SoDonHopLe = hopLe,
                            TyLeHuy = tong > 0 ? Math.Round((double)huy / tong * 100.0, 2) : 0
                        };
                    })
                    .ToList();
            }
            else if (mode == "day")
            {
                bangTyLeHuyTheoKy = danhSachDonTrongKy
                    .GroupBy(d => d.NgayDatHang.Date)
                    .OrderByDescending(g => g.Key)
                    .Select(g =>
                    {
                        int tong = g.Count();
                        int huy = g.Count(x => LaDonHuy(x.TrangThaiDonHang));
                        int hopLe = tong - huy;
                        return new TyLeHuyKyItem
                        {
                            KyLabel = g.Key.ToString("dd/MM/yyyy"),
                            TongDon = tong,
                            SoDonHuy = huy,
                            SoDonHopLe = hopLe,
                            TyLeHuy = tong > 0 ? Math.Round((double)huy / tong * 100.0, 2) : 0
                        };
                    })
                    .ToList();
            }
            else
            {
                bangTyLeHuyTheoKy = danhSachDonTrongKy
                    .GroupBy(d => new { d.NgayDatHang.Year, d.NgayDatHang.Month })
                    .OrderByDescending(g => g.Key.Year).ThenByDescending(g => g.Key.Month)
                    .Select(g =>
                    {
                        int tong = g.Count();
                        int huy = g.Count(x => LaDonHuy(x.TrangThaiDonHang));
                        int hopLe = tong - huy;
                        return new TyLeHuyKyItem
                        {
                            KyLabel = string.Format("{0:00}/{1}", g.Key.Month, g.Key.Year),
                            TongDon = tong,
                            SoDonHuy = huy,
                            SoDonHopLe = hopLe,
                            TyLeHuy = tong > 0 ? Math.Round((double)huy / tong * 100.0, 2) : 0
                        };
                    })
                    .ToList();
            }

            // Lợi nhuận & doanh thu chỉ dựa trên đơn hàng không bị hủy VÀ đã thanh toán
            var donDaThanhToan = danhSachDonTrongKy
                .Where(d => !LaDonHuy(d.TrangThaiDonHang)
                          && LaDonDaThanhToan(d.TrangThaiThanhToan)
                          && (!chiHoanThanh || LaDonHoanThanh(d.TrangThaiDonHang)))
                .ToList();

            // Top 5 sản phẩm được đặt nhiều nhất trên các đơn đã thanh toán & không hủy
            var chiTietDuocDat = donDaThanhToan
                .Where(d => d.ChiTietDonHangs != null)
                .SelectMany(d => d.ChiTietDonHangs.Select(ct => new { DonHang = d, ChiTiet = ct }))
                .ToList();

            var top5SanPhamDatNhieuNhat = chiTietDuocDat
                .GroupBy(x =>
                {
                    BienTheSanPham bt = null;
                    if (x.ChiTiet.MaBienThe.HasValue)
                    {
                        bienTheDict.TryGetValue(x.ChiTiet.MaBienThe.Value, out bt);
                    }
                    string tenSp = !string.IsNullOrWhiteSpace(x.ChiTiet.TenSanPham)
                        ? x.ChiTiet.TenSanPham
                        : (bt != null && bt.SanPham != null ? bt.SanPham.TenSanPham : "Sản phẩm");
                    return tenSp;
                }, StringComparer.OrdinalIgnoreCase)
                .Select(g => new Top5SanPhamDatItem
                {
                    TenSanPham = g.Key,
                    SoLuotDat = g.Select(x => x.DonHang.MaDonHang).Distinct().Count(),
                    TongSoLuongDat = g.Sum(x => x.ChiTiet.SoLuong),
                    DoanhThu = g.Sum(x => x.ChiTiet.SoLuong * x.ChiTiet.DonGia)
                })
                .OrderByDescending(x => x.TongSoLuongDat)
                .ThenByDescending(x => x.SoLuotDat)
                .ThenByDescending(x => x.DoanhThu)
                .Take(5)
                .ToList();

            decimal tongDoanhThu = 0;
            decimal tongGiaVon = 0;
            decimal tongLoiNhuan = 0;
            int soDonHoanThanh = 0;
            bool coGiaVonTuCot = false;

            var chiTietLoiNhuanDonHang = new List<LoiNhuanDonHangItem>();
            var tongHopSanPham = new Dictionary<string, LoiNhuanSanPhamItem>(StringComparer.OrdinalIgnoreCase);

            foreach (var don in donDaThanhToan.OrderByDescending(d => d.NgayDatHang).ThenByDescending(d => d.MaDonHang))
            {
                string trangThaiChuan = ChuanHoaTrangThai(don.TrangThaiDonHang);
                bool daHoanThanh = LaDonHoanThanh(don.TrangThaiDonHang);
                if (daHoanThanh)
                {
                    soDonHoanThanh++;
                }

                var chiTietList = don.ChiTietDonHangs != null
                    ? don.ChiTietDonHangs.ToList()
                    : new List<ChiTietDonHang>();

                decimal doanhThuTuChiTiet = 0;
                decimal vonDon = 0;
                decimal loiNhuanDon = 0;

                foreach (var ct in chiTietList)
                {
                    decimal doanhThuDong = ct.SoLuong * ct.DonGia;
                    doanhThuTuChiTiet += doanhThuDong;

                    BienTheSanPham bienThe = null;
                    if (ct.MaBienThe.HasValue && bienTheDict.TryGetValue(ct.MaBienThe.Value, out var btFound))
                    {
                        bienThe = btFound;
                    }

                    bool tuCot = false;
                    decimal giaVonDonVi = TinhGiaVonDonVi(ct, bienThe, out tuCot);
                    if (tuCot)
                    {
                        coGiaVonTuCot = true;
                    }

                    decimal vonDong = giaVonDonVi * ct.SoLuong;
                    decimal loiNhuanDong = doanhThuDong - vonDong;

                    vonDon += vonDong;
                    loiNhuanDon += loiNhuanDong;

                    string tenSp = !string.IsNullOrWhiteSpace(ct.TenSanPham)
                        ? ct.TenSanPham
                        : (bienThe != null && bienThe.SanPham != null ? bienThe.SanPham.TenSanPham : "Sản phẩm");

                    string phanLoai = (string.IsNullOrWhiteSpace(ct.KichCo) && string.IsNullOrWhiteSpace(ct.MauSac))
                        ? "—"
                        : (ct.KichCo + " / " + ct.MauSac).Trim(' ', '/');

                    string keySp = tenSp + "|" + phanLoai;

                    if (!tongHopSanPham.TryGetValue(keySp, out LoiNhuanSanPhamItem spItem))
                    {
                        spItem = new LoiNhuanSanPhamItem
                        {
                            TenSanPham = tenSp,
                            PhanLoai = phanLoai,
                            SoLuongBan = 0,
                            DoanhThu = 0,
                            GiaVon = 0,
                            LoiNhuan = 0,
                            CoGiaVon = true
                        };
                        tongHopSanPham[keySp] = spItem;
                    }

                    spItem.SoLuongBan += ct.SoLuong;
                    spItem.DoanhThu += doanhThuDong;
                    spItem.GiaVon += vonDong;
                    spItem.LoiNhuan += loiNhuanDong;
                }

                decimal doanhThuDon = don.TongTien > 0 ? don.TongTien : doanhThuTuChiTiet;

                if (chiTietList.Count == 0 && doanhThuDon > 0)
                {
                    vonDon = Math.Round(doanhThuDon / HeSoGiaBanTrenVon, 0, MidpointRounding.AwayFromZero);
                    loiNhuanDon = doanhThuDon - vonDon;
                }

                double tySuatLoiNhuan = doanhThuDon > 0
                    ? Math.Round((double)(loiNhuanDon / doanhThuDon) * 100.0, 2)
                    : 0;

                tongDoanhThu += doanhThuDon;
                tongGiaVon += vonDon;
                tongLoiNhuan += loiNhuanDon;

                chiTietLoiNhuanDonHang.Add(new LoiNhuanDonHangItem
                {
                    MaDonHang = don.MaDonHang,
                    TenNguoiNhan = don.TenNguoiNhan,
                    NgayDatHang = don.NgayDatHang,
                    TrangThaiDonHang = trangThaiChuan,
                    DaHoanThanh = daHoanThanh,
                    DoanhThu = doanhThuDon,
                    GiaVon = vonDon,
                    LoiNhuan = loiNhuanDon,
                    TySuatLoiNhuan = tySuatLoiNhuan,
                    CoGiaVon = true
                });
            }

            double tongTySuatLoiNhuan = tongDoanhThu > 0
                ? Math.Round((double)(tongLoiNhuan / tongDoanhThu) * 100.0, 2)
                : 0;

            List<string> chartLabels = new List<string>();
            List<decimal> chartProfitValues = new List<decimal>();
            List<decimal> chartRevenueValues = new List<decimal>();

            if (mode == "year")
            {
                var groups = chiTietLoiNhuanDonHang
                    .GroupBy(x => x.NgayDatHang.Year)
                    .OrderBy(g => g.Key)
                    .ToList();

                foreach (var g in groups)
                {
                    chartLabels.Add("Năm " + g.Key);
                    chartProfitValues.Add(g.Sum(x => x.LoiNhuan));
                    chartRevenueValues.Add(g.Sum(x => x.DoanhThu));
                }
            }
            else if (mode == "day")
            {
                var groups = chiTietLoiNhuanDonHang
                    .GroupBy(x => x.NgayDatHang.Date)
                    .OrderBy(g => g.Key)
                    .ToList();

                foreach (var g in groups)
                {
                    chartLabels.Add(g.Key.ToString("dd/MM/yyyy"));
                    chartProfitValues.Add(g.Sum(x => x.LoiNhuan));
                    chartRevenueValues.Add(g.Sum(x => x.DoanhThu));
                }
            }
            else
            {
                var groups = chiTietLoiNhuanDonHang
                    .GroupBy(x => new { x.NgayDatHang.Year, x.NgayDatHang.Month })
                    .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                    .ToList();

                foreach (var g in groups)
                {
                    chartLabels.Add(string.Format("{0:00}/{1}", g.Key.Month, g.Key.Year));
                    chartProfitValues.Add(g.Sum(x => x.LoiNhuan));
                    chartRevenueValues.Add(g.Sum(x => x.DoanhThu));
                }
            }

            var danhSachSanPham = tongHopSanPham.Values
                .OrderByDescending(x => x.LoiNhuan)
                .ThenByDescending(x => x.DoanhThu)
                .ToList();

            var serializer = new JavaScriptSerializer();

            ViewBag.Mode = mode;
            ViewBag.TuNgay = tuNgay.HasValue ? tuNgay.Value.ToString("yyyy-MM-dd") : "";
            ViewBag.DenNgay = denNgay.HasValue ? denNgay.Value.ToString("yyyy-MM-dd") : "";
            ViewBag.ChiHoanThanh = chiHoanThanh;

            ViewBag.CoDuLieuGiaVon = true;
            ViewBag.CoGiaVonTuCot = coGiaVonTuCot;
            ViewBag.TongDoanhThu = tongDoanhThu;
            ViewBag.TongGiaVon = tongGiaVon;
            ViewBag.TongLoiNhuan = tongLoiNhuan;
            ViewBag.TongTySuatLoiNhuan = tongTySuatLoiNhuan;
            ViewBag.SoDonHopLe = chiTietLoiNhuanDonHang.Count;
            ViewBag.SoDonHoanThanh = soDonHoanThanh;

            ViewBag.TongDonTrongKy = tongDonTrongKy;
            ViewBag.SoDonHuy = soDonHuy;
            ViewBag.TyLeHuyDon = tyLeHuyDon;
            ViewBag.BangTyLeHuyTheoKy = bangTyLeHuyTheoKy;
            ViewBag.Top5SanPhamDatNhieuNhat = top5SanPhamDatNhieuNhat;

            ViewBag.ChartLabelsJson = serializer.Serialize(chartLabels);
            ViewBag.ChartProfitJson = serializer.Serialize(chartProfitValues);
            ViewBag.ChartRevenueJson = serializer.Serialize(chartRevenueValues);

            ViewBag.DanhSachSanPham = danhSachSanPham;
            ViewBag.DanhSachDonHang = chiTietLoiNhuanDonHang;

            return View();
        }

        // GET: Admin/LoiNhuan/ChiTiet/5
        public ActionResult ChiTiet(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            var donHang = db.DonHangs
                .Include(d => d.NguoiDung)
                .Include(d => d.ChiTietDonHangs)
                .FirstOrDefault(d => d.MaDonHang == id);

            if (donHang == null)
            {
                return HttpNotFound();
            }

            return View(donHang);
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

    public class LoiNhuanDonHangItem
    {
        public int MaDonHang { get; set; }
        public string TenNguoiNhan { get; set; }
        public DateTime NgayDatHang { get; set; }
        public string TrangThaiDonHang { get; set; }
        public bool DaHoanThanh { get; set; }
        public decimal DoanhThu { get; set; }
        public decimal GiaVon { get; set; }
        public decimal LoiNhuan { get; set; }
        public double TySuatLoiNhuan { get; set; }
        public bool CoGiaVon { get; set; }
    }

    public class LoiNhuanSanPhamItem
    {
        public string TenSanPham { get; set; }
        public string PhanLoai { get; set; }
        public int SoLuongBan { get; set; }
        public decimal DoanhThu { get; set; }
        public decimal GiaVon { get; set; }
        public decimal LoiNhuan { get; set; }
        public bool CoGiaVon { get; set; }
    }

    public class TyLeHuyKyItem
    {
        public string KyLabel { get; set; }
        public int TongDon { get; set; }
        public int SoDonHuy { get; set; }
        public int SoDonHopLe { get; set; }
        public double TyLeHuy { get; set; }
    }

    public class Top5SanPhamDatItem
    {
        public string TenSanPham { get; set; }
        public int SoLuotDat { get; set; }
        public int TongSoLuongDat { get; set; }
        public decimal DoanhThu { get; set; }
    }
}