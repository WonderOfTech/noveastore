using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using WebThoiTrang.Helpers;
using WebThoiTrang.Models;
using WebThoiTrang.Models.ViewModel;
using YDinh = WebThoiTrang.Helpers.ChatBotHelper.YDinh;

namespace WebThoiTrang.Controllers
{
    // Chatbot hỗ trợ khách hàng: trả lời theo luật (từ khóa) và lấy dữ liệu thật từ DB.
    // Không gọi dịch vụ AI bên ngoài nên không cần API key và chạy được khi không có mạng.
    public class ChatBotController : Controller
    {
        private WebThoiTrangEntities db = new WebThoiTrangEntities();
        private const int SoSanPhamToiDa = 4;

        // POST: /ChatBot/Hoi
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Hoi(string cauHoi)
        {
            cauHoi = (cauHoi ?? "").Trim();
            if (cauHoi.Length > 300) cauHoi = cauHoi.Substring(0, 300);

            ChatBotTraLoiVM kq;
            if (cauHoi.Length == 0)
                kq = new ChatBotTraLoiVM { TraLoi = "Bạn cần NOVEA hỗ trợ gì ạ?", GoiY = ChatBotHelper.GoiYMacDinh };
            else
            {
                string s = ChatBotHelper.BoDau(cauHoi);
                switch (ChatBotHelper.NhanDien(s))
                {
                    case YDinh.ChaoHoi:
                        kq = new ChatBotTraLoiVM
                        {
                            TraLoi = "Chào " + TenXungHo() + "! 👋 Mình là trợ lý của NOVEA STORE.\n" +
                                     "Mình có thể giúp tìm sản phẩm theo loại, giá, size, tra cứu đơn hàng, hoặc giải đáp về giao hàng, đổi trả.",
                            GoiY = ChatBotHelper.GoiYMacDinh
                        };
                        break;
                    case YDinh.CamOn:
                        kq = new ChatBotTraLoiVM { TraLoi = "Rất vui được hỗ trợ bạn! 💖 Cần gì cứ nhắn mình nhé.", GoiY = ChatBotHelper.GoiYMacDinh };
                        break;
                    case YDinh.DonHang:
                        kq = TraLoiDonHang(s);
                        break;
                    case YDinh.GiaoHang:
                        kq = new ChatBotTraLoiVM { TraLoi = ChatBotHelper.ChinhSachGiaoHang, GoiY = new[] { "Đổi trả", "Thanh toán", "Tra cứu đơn hàng" } };
                        break;
                    case YDinh.DoiTra:
                        kq = new ChatBotTraLoiVM { TraLoi = ChatBotHelper.ChinhSachDoiTra, GoiY = new[] { "Bảng size", "Liên hệ", "Phí giao hàng" } };
                        break;
                    case YDinh.ThanhToan:
                        kq = new ChatBotTraLoiVM { TraLoi = ChatBotHelper.ChinhSachThanhToan, GoiY = new[] { "Phí giao hàng", "Đổi trả", "Tra cứu đơn hàng" } };
                        break;
                    case YDinh.LienHe:
                        kq = new ChatBotTraLoiVM { TraLoi = ChatBotHelper.ThongTinLienHe, GoiY = new[] { "Phí giao hàng", "Đổi trả" } };
                        break;
                    case YDinh.Size:
                        kq = TraLoiSize(s);
                        break;
                    default:
                        kq = TraLoiSanPham(s);
                        break;
                }
            }
            return Json(kq);
        }

        // ================== TƯ VẤN SIZE ==================
        private ChatBotTraLoiVM TraLoiSize(string s)
        {
            int? kg = ChatBotHelper.TachCanNang(s);
            if (!kg.HasValue)
                return new ChatBotTraLoiVM
                {
                    TraLoi = ChatBotHelper.BangSize + "\nBạn cho mình biết cân nặng (vd: \"em nặng 50kg\") để mình gợi ý size nhé.",
                    GoiY = new[] { "Em nặng 50kg", "Đổi size", "Váy size M" }
                };

            string size = ChatBotHelper.GoiYSizeTheoCanNang(kg.Value);
            return new ChatBotTraLoiVM
            {
                TraLoi = "Với cân nặng khoảng " + kg + " kg, bạn nên chọn size " + size + " nhé! 😊\n" +
                         "(Form rộng có thể lùi 1 size, form ôm nên lên 1 size.)",
                GoiY = new[] { "Váy size " + size, "Áo thun size " + size, "Quần jeans size " + size }
            };
        }

        // ================== ĐƠN HÀNG ==================
        private ChatBotTraLoiVM TraLoiDonHang(string s)
        {
            int? maDon = ChatBotHelper.TachMaDon(s);
            var nd = AuthHelper.LayNguoiDungHienTai(db);

            if (nd != null)
            {
                int maNd = nd.MaNguoiDung;
                if (maDon.HasValue)
                {
                    var don = db.DonHangs.FirstOrDefault(d => d.MaDonHang == maDon.Value && d.MaNguoiDung == maNd);
                    if (don == null)
                        return new ChatBotTraLoiVM
                        {
                            TraLoi = "Mình không tìm thấy đơn #" + maDon + " trong tài khoản của bạn. Bạn kiểm tra lại mã đơn giúp mình nhé.",
                            GoiY = new[] { "Đơn hàng của tôi" }
                        };
                    var kq1 = new ChatBotTraLoiVM { TraLoi = MoTaDon(don), GoiY = new[] { "Đơn hàng của tôi", "Đổi trả" } };
                    kq1.LienKets.Add(new ChatBotLienKetVM { Ten = "Xem chi tiết đơn #" + don.MaDonHang, Url = Url.Action("ChiTietDon", "HoSo", new { id = don.MaDonHang, area = "" }) });
                    return kq1;
                }

                var dons = db.DonHangs.Where(d => d.MaNguoiDung == maNd)
                    .OrderByDescending(d => d.NgayDatHang).ThenByDescending(d => d.MaDonHang)
                    .Take(3).ToList();
                if (dons.Count == 0)
                    return new ChatBotTraLoiVM { TraLoi = "Tài khoản của bạn chưa có đơn hàng nào. Dạo một vòng cửa hàng nhé! 🛍️", GoiY = ChatBotHelper.GoiYMacDinh };

                var kq2 = new ChatBotTraLoiVM
                {
                    TraLoi = "Các đơn gần nhất của bạn:\n" + string.Join("\n", dons.Select(d =>
                        "• #" + d.MaDonHang + " – " + d.NgayDatHang.ToString("dd/MM/yyyy") + " – " +
                        d.TongTien.ToString("N0") + " đ – " + TrangThaiDon.ChuanHoa(d.TrangThaiDonHang))),
                    GoiY = dons.Select(d => "Đơn #" + d.MaDonHang).ToArray()
                };
                kq2.LienKets.Add(new ChatBotLienKetVM { Ten = "Xem tất cả đơn hàng", Url = Url.Action("DonHang", "HoSo", new { area = "" }) });
                return kq2;
            }

            // Khách chưa đăng nhập: cần mã đơn + SĐT đặt hàng để bảo mật
            string sdt = ChatBotHelper.TachSoDienThoai(s);
            if (maDon.HasValue && sdt != null)
            {
                var don = db.DonHangs.FirstOrDefault(d => d.MaDonHang == maDon.Value && d.SoDienThoaiNhan == sdt);
                if (don != null)
                    return new ChatBotTraLoiVM { TraLoi = MoTaDon(don), GoiY = new[] { "Phí giao hàng", "Đổi trả", "Liên hệ" } };
                return new ChatBotTraLoiVM
                {
                    TraLoi = "Mình không tìm thấy đơn #" + maDon + " với số điện thoại này. Bạn kiểm tra lại giúp mình nhé.",
                    GoiY = new[] { "Liên hệ" }
                };
            }

            var kq3 = new ChatBotTraLoiVM
            {
                TraLoi = "Để tra cứu, bạn gửi giúp mình MÃ ĐƠN và SỐ ĐIỆN THOẠI đặt hàng, ví dụ:\n\"Đơn 6 0966112233\"\n" +
                         "Hoặc đăng nhập để xem toàn bộ đơn của bạn.",
                GoiY = new[] { "Liên hệ" }
            };
            kq3.LienKets.Add(new ChatBotLienKetVM { Ten = "Đăng nhập", Url = Url.Action("DangNhap", "TaiKhoan", new { area = "" }) });
            return kq3;
        }

        private static string MoTaDon(DonHang d)
        {
            string trangThai = TrangThaiDon.ChuanHoa(d.TrangThaiDonHang);
            string loiNhan;
            switch (trangThai)
            {
                case TrangThaiDon.ChoXacNhan: loiNhan = "Shop sẽ sớm gọi xác nhận đơn cho bạn."; break;
                case TrangThaiDon.DangGiao: loiNhan = "Đơn đang trên đường đến bạn 🚚"; break;
                case TrangThaiDon.DaGiao: loiNhan = "Đơn đã giao thành công. Cảm ơn bạn đã mua hàng! 💖"; break;
                case TrangThaiDon.DaHuy: loiNhan = "Đơn này đã bị hủy."; break;
                default: loiNhan = ""; break;
            }
            return "📦 Đơn #" + d.MaDonHang + " (đặt ngày " + d.NgayDatHang.ToString("dd/MM/yyyy") + ")\n" +
                   "• Trạng thái: " + trangThai + "\n" +
                   "• Tổng tiền: " + d.TongTien.ToString("N0") + " đ (" + d.PhuongThucThanhToan + " – " + d.TrangThaiThanhToan + ")\n" +
                   loiNhan;
        }

        // ================== TÌM SẢN PHẨM ==================
        // Lớp tạm để lấy dữ liệu từ DB (EF chỉ chiếu được vào thuộc tính có get/set)
        private class BienTheTam
        {
            public string KichCo { get; set; }
            public string MauSac { get; set; }
            public decimal Gia { get; set; }
            public int Ton { get; set; }
        }
        private class SanPhamTam
        {
            public int Ma { get; set; }
            public string Ten { get; set; }
            public string Anh { get; set; }
            public string TenDanhMuc { get; set; }
            public IEnumerable<BienTheTam> BienThes { get; set; }
        }

        private ChatBotTraLoiVM TraLoiSanPham(string s)
        {
            var danhMucs = ChatBotHelper.TachDanhMuc(s);
            var tuKhoa = ChatBotHelper.TuKhoaNoiDung(s);
            string size = ChatBotHelper.TachSize(s);
            decimal? giaTu, giaDen;
            ChatBotHelper.TachGia(s, out giaTu, out giaDen);

            // Không có tiêu chí nào để tìm => không hiểu câu hỏi
            if (danhMucs.Count == 0 && tuKhoa.Count == 0 && size == null && !giaTu.HasValue && !giaDen.HasValue)
                return KhongHieu();

            // Shop chỉ có 37 sản phẩm nên lấy hết lên rồi lọc trong bộ nhớ (để so khớp được cả khi gõ không dấu)
            var tatCa = db.SanPhams
                .Where(sp => sp.TrangThai && sp.DanhMuc.TrangThai)
                .Select(sp => new SanPhamTam
                {
                    Ma = sp.MaSanPham,
                    Ten = sp.TenSanPham,
                    Anh = sp.HinhAnhDaiDien,
                    TenDanhMuc = sp.DanhMuc.TenDanhMuc,
                    BienThes = sp.BienTheSanPhams.Where(b => b.TrangThai)
                        .Select(b => new BienTheTam { KichCo = b.KichCo, MauSac = b.MauSac, Gia = b.GiaBan, Ton = b.SoLuongTon })
                })
                .ToList()
                .Where(sp => sp.BienThes.Any())
                .ToList();

            var ketQua = tatCa.Select(sp =>
            {
                string ten = ChatBotHelper.BoDau(sp.Ten);
                string dm = ChatBotHelper.BoDau(sp.TenDanhMuc);
                string mau = ChatBotHelper.BoDau(string.Join(" ", sp.BienThes.Select(b => b.MauSac)));
                var tuTen = new HashSet<string>(ChatBotHelper.TachTu(ten + " " + mau));
                return new
                {
                    Sp = sp,
                    Ten = ten,
                    DanhMuc = dm,
                    Diem = tuKhoa.Count(t => tuTen.Contains(t))
                };
            });

            // Lọc theo danh mục: khớp từ khóa danh mục với TÊN danh mục hoặc tên sản phẩm (vd "Set ... Chân Váy")
            if (danhMucs.Count > 0)
                ketQua = ketQua.Where(x => danhMucs.Any(k =>
                    ChatBotHelper.CoCum(x.DanhMuc, ChatBotHelper.TuKhoaDanhMuc[k]) ||
                    ChatBotHelper.CoCum(x.Ten, ChatBotHelper.TuKhoaTenSanPham[k])));

            // Có từ khóa nội dung thì phải khớp ít nhất 1 từ (trừ khi đã lọc theo danh mục)
            if (tuKhoa.Count > 0)
            {
                var coKhop = ketQua.Where(x => x.Diem > 0).ToList();
                if (coKhop.Count > 0 || danhMucs.Count == 0) ketQua = coKhop;
            }

            // Lọc giá: có ít nhất 1 biến thể trong khoảng giá
            if (giaTu.HasValue || giaDen.HasValue)
                ketQua = ketQua.Where(x => x.Sp.BienThes.Any(b =>
                    (!giaTu.HasValue || b.Gia >= giaTu.Value) && (!giaDen.HasValue || b.Gia <= giaDen.Value)));

            // Lọc size: còn hàng size đó
            if (size != null)
                ketQua = ketQua.Where(x => x.Sp.BienThes.Any(b => b.KichCo == size && b.Ton > 0));

            var ds = ketQua.OrderByDescending(x => x.Diem)
                           .ThenByDescending(x => x.Sp.BienThes.Sum(b => b.Ton) > 0)
                           .ThenBy(x => x.Sp.BienThes.Min(b => b.Gia))
                           .ToList();

            string moTaTieuChi = MoTaTieuChi(size, giaTu, giaDen);
            // Chỉ có từ lạ, không khớp sản phẩm nào và không có tiêu chí nào khác => coi như không hiểu
            if (ds.Count == 0 && danhMucs.Count == 0 && size == null && !giaTu.HasValue && !giaDen.HasValue)
                return KhongHieu();
            if (ds.Count == 0)
                return new ChatBotTraLoiVM
                {
                    TraLoi = "Tiếc quá, mình chưa tìm thấy sản phẩm phù hợp" + moTaTieuChi + " 😥\n" +
                             "Bạn thử đổi khoảng giá hoặc size khác, hoặc hỏi theo loại: váy, áo thun, sơ mi, quần jeans, áo khoác nhé.",
                    GoiY = new[] { "Váy", "Áo thun", "Quần jeans", "Áo khoác" }
                };

            bool hoiTon = ChatBotHelper.HoiTonKho(s);
            var kq = new ChatBotTraLoiVM
            {
                TraLoi = "Mình tìm được " + ds.Count + " sản phẩm" + moTaTieuChi + ". " +
                         (ds.Count > SoSanPhamToiDa ? "Đây là " + SoSanPhamToiDa + " gợi ý phù hợp nhất:" : "Mời bạn xem:"),
                GoiY = new[] { "Bảng size", "Phí giao hàng", "Đổi trả" }
            };

            for (int i = 0; i < ds.Count && i < SoSanPhamToiDa; i++)
            {
                var sp = ds[i].Sp;
                var bts = sp.BienThes.ToList();
                decimal min = bts.Min(b => b.Gia), max = bts.Max(b => b.Gia);
                string ghiChu;
                if (size != null)
                    ghiChu = "Size " + size + ": còn " + bts.Where(b => b.KichCo == size).Sum(b => b.Ton);
                else if (hoiTon || (i == 0 && ds.Count == 1))
                    ghiChu = string.Join(", ", bts.GroupBy(b => b.KichCo)
                        .OrderBy(g => ThuTuSize(g.Key))
                        .Select(g => g.Key + ": " + (g.Sum(b => b.Ton) > 0 ? g.Sum(b => b.Ton).ToString() : "hết")));
                else
                    ghiChu = bts.Sum(b => b.Ton) > 0 ? "Còn hàng" : "Tạm hết hàng";

                kq.SanPhams.Add(new ChatBotSanPhamVM
                {
                    Ten = sp.Ten,
                    Gia = min == max ? min.ToString("N0") + " đ" : min.ToString("N0") + " – " + max.ToString("N0") + " đ",
                    Anh = string.IsNullOrEmpty(sp.Anh) ? null : Url.Content(sp.Anh.StartsWith("~") || sp.Anh.StartsWith("/") ? sp.Anh : "~/" + sp.Anh),
                    Url = Url.Action("ChiTiet", "SanPham", new { id = sp.Ma, area = "" }),
                    GhiChu = ghiChu
                });
            }
            return kq;
        }

        private static string MoTaTieuChi(string size, decimal? giaTu, decimal? giaDen)
        {
            var phan = new List<string>();
            if (size != null) phan.Add("size " + size);
            if (giaTu.HasValue && giaDen.HasValue) phan.Add("giá " + giaTu.Value.ToString("N0") + " – " + giaDen.Value.ToString("N0") + " đ");
            else if (giaDen.HasValue) phan.Add("giá dưới " + giaDen.Value.ToString("N0") + " đ");
            else if (giaTu.HasValue) phan.Add("giá từ " + giaTu.Value.ToString("N0") + " đ");
            return phan.Count == 0 ? "" : " (" + string.Join(", ", phan) + ")";
        }

        private static int ThuTuSize(string kichCo)
        {
            int i = Array.IndexOf(LuaChonBienThe.KichCo, kichCo);
            return i < 0 ? 99 : i;
        }

        private ChatBotTraLoiVM KhongHieu()
        {
            return new ChatBotTraLoiVM
            {
                TraLoi = "Xin lỗi, mình chưa hiểu ý bạn 😅 Bạn có thể hỏi kiểu:\n" +
                         "• \"Váy dưới 400k\" • \"Quần jeans size M\"\n" +
                         "• \"Đơn hàng của tôi\" • \"Phí ship bao nhiêu?\"\n" +
                         "Hoặc gọi hotline +84 123 456 789 để được hỗ trợ trực tiếp.",
                GoiY = ChatBotHelper.GoiYMacDinh
            };
        }

        private string TenXungHo()
        {
            string ten = AuthHelper.DaDangNhap() ? AuthHelper.LayHoVaTen() : null;
            return string.IsNullOrWhiteSpace(ten) ? "bạn" : ten;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
