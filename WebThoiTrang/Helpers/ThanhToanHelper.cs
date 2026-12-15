using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using WebThoiTrang.Models;

namespace WebThoiTrang.Helpers
{
    public enum KetQuaGhiNhan
    {
        DaGhiNhan,
        DaGhiNhanTruoc,          // gọi lại lần 2 (IPN/callback lặp) -> không đổi dữ liệu
        GiaoDichKhongThanhCong,  // cổng báo thất bại -> giữ "Chưa thanh toán" để khách thử lại
        KhongTimThay,
        SaiSoTien,
        DonDaHuy,                // không ghi nhận (chế độ mô phỏng, không có tiền thật)
        DaThuTienDonDaHuy        // tiền thật về sau khi đơn bị tự hủy -> ghi nhận để admin hoàn tiền
    }

    // Trạng thái thanh toán của đơn online: ghi nhận tiền về và tự hủy đơn treo.
    // Mỗi hàm tự mở DbContext riêng để luôn đọc dữ liệu mới nhất sau khi khóa dòng
    // (DbContext của controller có thể đang giữ bản DonHang cũ).
    public static class ThanhToanHelper
    {
        public const string ChuaThanhToan = "Chưa thanh toán";
        public const string DaThanhToan = "Đã thanh toán";

        private const int SoPhutGiuDonMacDinh = 30;
        private static readonly TimeSpan ChuKyHenGio = TimeSpan.FromMinutes(5);

        // QR/Bank: khách chuyển khoản, admin xác nhận; vẫn giữ kho có hạn như cổng online
        private static readonly string[] PhuongThucOnline = { "VNPay", "ZaloPay", "QR", "Bank" };

        private static Timer henGio;
        private static int dangChay;

        public static int SoPhutGiuDon
        {
            get
            {
                int soPhut;
                return int.TryParse(ConfigurationManager.AppSettings["PhutGiuDonOnline"], out soPhut) && soPhut > 0
                    ? soPhut
                    : SoPhutGiuDonMacDinh;
            }
        }

        public static bool LaChuaThanhToan(DonHang don)
        {
            return string.Equals((don.TrangThaiThanhToan ?? "").Trim(), ChuaThanhToan,
                StringComparison.OrdinalIgnoreCase);
        }

        public static bool LaDaThanhToan(DonHang don)
        {
            return string.Equals((don.TrangThaiThanhToan ?? "").Trim(), DaThanhToan,
                StringComparison.OrdinalIgnoreCase);
        }

        public static DateTime HanThanhToan(DonHang don)
        {
            return don.NgayDatHang.AddMinutes(SoPhutGiuDon);
        }

        public static bool DaQuaHan(DonHang don)
        {
            return PhuongThucOnline.Contains(don.PhuongThucThanhToan) &&
                   LaChuaThanhToan(don) &&
                   TrangThaiDon.ChuanHoa(don.TrangThaiDonHang) == TrangThaiDon.ChoXacNhan &&
                   DateTime.Now >= HanThanhToan(don);
        }

        // ===================== GHI NHẬN THANH TOÁN =====================
        // Idempotent: khóa dòng DonHang, kiểm lại trạng thái rồi mới đổi.
        // laTienThat = false cho chế độ mô phỏng (không ghi nhận vào đơn đã hủy).
        public static KetQuaGhiNhan GhiNhanThanhToan(
            int maDonHang,
            string phuongThuc,
            Func<decimal, bool> soTienKhop,
            bool giaoDichThanhCong,
            bool laTienThat)
        {
            using (var db = new WebThoiTrangEntities())
            using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                KhoaDonHang(db, maDonHang);

                var don = db.DonHangs.FirstOrDefault(x => x.MaDonHang == maDonHang);

                if (don == null || don.PhuongThucThanhToan != phuongThuc)
                    return KetQuaGhiNhan.KhongTimThay;

                if (!soTienKhop(don.TongTien))
                    return KetQuaGhiNhan.SaiSoTien;

                if (LaDaThanhToan(don))
                    return KetQuaGhiNhan.DaGhiNhanTruoc;

                if (!giaoDichThanhCong)
                    return KetQuaGhiNhan.GiaoDichKhongThanhCong;

                bool daHuy = TrangThaiDon.ChuanHoa(don.TrangThaiDonHang) == TrangThaiDon.DaHuy;
                if (daHuy && !laTienThat)
                    return KetQuaGhiNhan.DonDaHuy;

                don.TrangThaiThanhToan = DaThanhToan;
                db.SaveChanges();
                tx.Commit();

                if (daHuy)
                {
                    Trace.TraceWarning(
                        "Đơn #{0} đã hủy nhưng nhận tiền qua {1}: cần hoàn tiền thủ công.",
                        maDonHang, phuongThuc);
                    return KetQuaGhiNhan.DaThuTienDonDaHuy;
                }

                return KetQuaGhiNhan.DaGhiNhan;
            }
        }

        // ===================== TỰ HỦY ĐƠN TREO =====================

        // Gọi từ trang danh sách đơn (kiểm tra "lười") và từ hẹn giờ; không bao giờ ném lỗi ra ngoài.
        // Nếu một lượt khác đang chạy thì bỏ qua để không hủy chồng.
        public static void HuyDonQuaHanAnToan()
        {
            if (Interlocked.CompareExchange(ref dangChay, 1, 0) != 0)
                return;

            try
            {
                HuyDonQuaHan();
            }
            catch (Exception ex)
            {
                Trace.TraceError("Tự hủy đơn quá hạn thất bại: " + ex);
            }
            finally
            {
                Interlocked.Exchange(ref dangChay, 0);
            }
        }

        public static void BatDauHenGio()
        {
            if (henGio != null)
                return;

            // Giữ tham chiếu tĩnh để Timer không bị GC thu hồi
            henGio = new Timer(_ => HuyDonQuaHanAnToan(), null, TimeSpan.FromMinutes(1), ChuKyHenGio);
        }

        private static int HuyDonQuaHan()
        {
            DateTime moc = DateTime.Now.AddMinutes(-SoPhutGiuDon);
            List<int> dsMaDon;

            using (var db = new WebThoiTrangEntities())
            {
                dsMaDon = db.DonHangs
                    .Where(d => PhuongThucOnline.Contains(d.PhuongThucThanhToan) &&
                                d.TrangThaiThanhToan == ChuaThanhToan &&
                                (d.TrangThaiDonHang == TrangThaiDon.ChoXacNhan ||
                                 d.TrangThaiDonHang == TrangThaiDon.ChoXuLyCu) &&
                                d.NgayDatHang < moc)
                    .OrderBy(d => d.MaDonHang)
                    .Select(d => d.MaDonHang)
                    .Take(200)
                    .ToList();
            }

            int soDonDaHuy = 0;
            foreach (int maDonHang in dsMaDon)
            {
                try
                {
                    if (HuyMotDon(maDonHang, moc))
                        soDonDaHuy++;
                }
                catch (Exception ex)
                {
                    // Lỗi một đơn (vd. deadlock) không chặn các đơn còn lại; lượt sau sẽ thử lại
                    Trace.TraceError("Không tự hủy được đơn #" + maDonHang + ": " + ex);
                }
            }

            if (soDonDaHuy > 0)
                Trace.TraceInformation("Đã tự hủy {0} đơn quá hạn thanh toán.", soDonDaHuy);

            return soDonDaHuy;
        }

        // DbContext riêng cho từng đơn để tồn kho biến thể luôn được đọc lại sau khi khóa
        private static bool HuyMotDon(int maDonHang, DateTime moc)
        {
            using (var db = new WebThoiTrangEntities())
            using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                KhoaDonHang(db, maDonHang);

                var don = db.DonHangs
                    .Include(x => x.ChiTietDonHangs)
                    .FirstOrDefault(x => x.MaDonHang == maDonHang);

                // Kiểm lại sau khi khóa: IPN/callback hoặc admin có thể vừa đổi trạng thái
                if (don == null ||
                    !PhuongThucOnline.Contains(don.PhuongThucThanhToan) ||
                    !LaChuaThanhToan(don) ||
                    TrangThaiDon.ChuanHoa(don.TrangThaiDonHang) != TrangThaiDon.ChoXacNhan ||
                    don.NgayDatHang >= moc)
                    return false;

                foreach (var ct in don.ChiTietDonHangs.OrderBy(x => x.MaBienThe))
                {
                    var bt = ct.MaBienThe.HasValue
                        ? db.BienTheSanPhams.FirstOrDefault(x => x.MaBienThe == ct.MaBienThe.Value)
                        : null;

                    // Biến thể đã bị xóa thì không còn kho để hoàn, vẫn hủy đơn
                    if (bt == null)
                    {
                        Trace.TraceWarning("Đơn #{0}: không tìm thấy biến thể để hoàn kho ({1}).",
                            maDonHang, ct.MaBienThe);
                        continue;
                    }

                    bt.SoLuongTon = checked(bt.SoLuongTon + ct.SoLuong);
                }

                don.TrangThaiDonHang = TrangThaiDon.DaHuy;
                db.SaveChanges();
                tx.Commit();
                return true;
            }
        }

        private static void KhoaDonHang(WebThoiTrangEntities db, int maDonHang)
        {
            db.Database.SqlQuery<int>(
                "SELECT MaDonHang FROM dbo.DonHang WITH (UPDLOCK, HOLDLOCK) WHERE MaDonHang = @p0",
                maDonHang).FirstOrDefault();
        }
    }
}
