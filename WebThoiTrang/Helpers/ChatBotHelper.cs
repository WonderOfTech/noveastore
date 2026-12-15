using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace WebThoiTrang.Helpers
{
    // Xử lý câu chữ cho chatbot: bỏ dấu, tách giá, size, số điện thoại, mã đơn, nhận dạng ý định.
    // Không đụng DB, nên dễ đọc và dễ test.
    public static class ChatBotHelper
    {
        // ===== Nội dung chính sách: NỘI DUNG MẪU, nhóm sửa lại cho đúng với cửa hàng =====
        public const string ChinhSachGiaoHang =
            "🚚 Giao hàng toàn quốc:\n" +
            "• Nội thành TP.HCM: 1–2 ngày, các tỉnh khác: 2–4 ngày.\n" +
            "• Phí ship 30.000 đ, MIỄN PHÍ cho đơn từ 500.000 đ.";
        public const string ChinhSachDoiTra =
            "🔄 Đổi trả:\n" +
            "• Đổi size/mẫu trong 7 ngày kể từ khi nhận hàng.\n" +
            "• Sản phẩm còn tem mác, chưa qua sử dụng/giặt.\n" +
            "• Hàng lỗi do shop: đổi miễn phí, shop chịu phí ship.";
        public const string ChinhSachThanhToan =
            "💳 Thanh toán:\n" +
            "• COD – trả tiền mặt khi nhận hàng.\n" +
            "• Chuyển khoản / quét mã QR.\n" +
            "• Thanh toán online qua VNPay.";
        public const string ThongTinLienHe =
            "📍 828 Sư Vạn Hạnh, Quận 10, TP.HCM\n" +
            "📞 +84 123 456 789\n" +
            "✉️ contact" + "\u0040" + "noveastore.com\n" +
            "🕗 Mở cửa 8:00 – 22:00 mỗi ngày.";
        public const string BangSize =
            "📏 Bảng size tham khảo (theo cân nặng):\n" +
            "• XS: dưới 43 kg\n• S: 43–48 kg\n• M: 48–53 kg\n• L: 53–58 kg\n• XL: 58–65 kg\n• 2XL: trên 65 kg\n" +
            "Nếu bạn ở giữa 2 size, nên chọn size lớn hơn cho thoải mái nhé.";

        public static readonly string[] GoiYMacDinh =
            { "Váy dưới 400k", "Áo thun", "Quần jeans size M", "Tra cứu đơn hàng", "Phí giao hàng", "Đổi trả" };

        // ===== Bỏ dấu tiếng Việt, chữ thường, gom khoảng trắng =====
        public static string BoDau(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            string d = s.Trim().ToLowerInvariant().Replace('đ', 'd').Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(d.Length);
            foreach (char c in d)
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
            return Regex.Replace(sb.ToString().Normalize(NormalizationForm.FormC), @"\s+", " ");
        }

        // Tách thành các từ (chỉ chữ và số)
        public static List<string> TachTu(string daBoDau)
        {
            return Regex.Matches(daBoDau, @"[a-z0-9]+").Cast<Match>().Select(m => m.Value).ToList();
        }

        public static bool CoCum(string daBoDau, params string[] cums)
        {
            string s = " " + Regex.Replace(daBoDau, @"[^a-z0-9#]+", " ") + " ";
            return cums.Any(c => s.Contains(" " + c + " "));
        }

        // ===== Số điện thoại VN (10 số, bắt đầu bằng 0) =====
        public static string TachSoDienThoai(string daBoDau)
        {
            // Cho phép viết có dấu cách/chấm/gạch: "0966 112 233", "0966.112.233"
            var m = Regex.Match(daBoDau, @"(?<!\d)0(?:[\s.\-]?\d){9}(?!\d)");
            return m.Success ? Regex.Replace(m.Value, @"\D", "") : null;
        }

        // ===== Mã đơn: "#6", "don 6", "don so 6", "ma don 6" =====
        public static int? TachMaDon(string daBoDau)
        {
            var m = Regex.Match(daBoDau, @"#\s*(\d{1,7})(?!\d)");
            if (!m.Success) m = Regex.Match(daBoDau, @"\b(?:don|don hang|ma don|ma|so)\s*(?:so\s*)?#?\s*(\d{1,7})(?!\d)");
            int ma;
            return m.Success && int.TryParse(m.Groups[1].Value, out ma) ? ma : (int?)null;
        }

        // ===== Size: "size m", "sz xl", "co size l", hoặc các size dài viết riêng (xl, 2xl, xs, freesize) =====
        public static string TachSize(string daBoDau)
        {
            var m = Regex.Match(daBoDau, @"\b(?:size|sz|sai|co)\s*(xxl|2xl|xl|xs|s|m|l|free\s*size)\b");
            if (!m.Success) m = Regex.Match(daBoDau, @"\b(xxl|2xl|xl|xs|free\s*size|freesize)\b");
            if (!m.Success) return null;
            string v = m.Groups[1].Value.Replace(" ", "");
            switch (v)
            {
                case "xxl": case "2xl": return "2XL";
                case "freesize": return "Free size";
                default: return v.ToUpperInvariant();
            }
        }

        // ===== Cân nặng (kg) để tư vấn size =====
        public static int? TachCanNang(string daBoDau)
        {
            var m = Regex.Match(daBoDau, @"(\d{2,3})\s*(?:kg|ky|kilo|can)\b");
            int kg;
            return m.Success && int.TryParse(m.Groups[1].Value, out kg) && kg >= 30 && kg <= 150 ? kg : (int?)null;
        }

        public static string GoiYSizeTheoCanNang(int kg)
        {
            if (kg < 43) return "XS";
            if (kg < 48) return "S";
            if (kg < 53) return "M";
            if (kg < 58) return "L";
            if (kg < 65) return "XL";
            return "2XL";
        }

        // ===== Giá: "duoi 300k", "tren 500 nghin", "tu 200k den 400k", "200-400k", "khoang 300k" =====
        public static void TachGia(string daBoDau, out decimal? giaTu, out decimal? giaDen)
        {
            giaTu = null; giaDen = null;
            // Bỏ số điện thoại để không nhầm thành giá
            string s = Regex.Replace(daBoDau, @"(?<!\d)0(?:[\s.\-]?\d){9}(?!\d)", " ");
            var ms = Regex.Matches(s, @"(\d+(?:[.,]\d+)*)\s*(k|nghin|ngan|tr|trieu|d|dong|vnd)?(?![a-z0-9])");
            var gias = new List<decimal>();
            foreach (Match m in ms)
            {
                decimal? g = DocGia(m.Groups[1].Value, m.Groups[2].Value);
                if (g.HasValue) gias.Add(g.Value);
            }
            if (gias.Count == 0) return;

            bool coKhoang = Regex.IsMatch(s, @"\btu\b.*\bden\b") || Regex.IsMatch(s, @"\d\s*(k|nghin|tr)?\s*(-|toi|den)\s*\d");
            if (gias.Count >= 2 && coKhoang)
            {
                giaTu = Math.Min(gias[0], gias[1]);
                giaDen = Math.Max(gias[0], gias[1]);
            }
            else if (CoCum(s, "duoi", "it hon", "khong qua", "toi da", "re hon", "nho hon", "max"))
                giaDen = gias[0];
            else if (CoCum(s, "tren", "hon", "tu", "tro len", "lon hon", "min"))
                giaTu = gias[0];
            else
            {
                // "khoảng 300k" hoặc chỉ ghi một con số: lấy khoảng ±20%
                giaTu = Math.Round(gias[0] * 0.8m, 0);
                giaDen = Math.Round(gias[0] * 1.2m, 0);
            }
        }

        private static decimal? DocGia(string so, string donVi)
        {
            string chuan;
            // "300.000" hoặc "1,200,000": dấu chấm/phẩy là phân cách hàng nghìn
            if (Regex.IsMatch(so, @"^\d{1,3}([.,]\d{3})+$")) chuan = so.Replace(".", "").Replace(",", "");
            else chuan = so.Replace(",", ".");
            decimal v;
            if (!decimal.TryParse(chuan, NumberStyles.Number, CultureInfo.InvariantCulture, out v)) return null;

            switch (donVi)
            {
                case "k": case "nghin": case "ngan": v *= 1000; break;
                case "tr": case "trieu": v *= 1000000; break;
                case "d": case "dong": case "vnd": break;
                default:
                    if (v < 1000) v *= 1000;     // "duoi 300" hiểu là 300.000
                    break;
            }
            // Ngoài khoảng giá hợp lý của shop thì bỏ qua (tránh nhầm mã đơn, size 2XL...)
            return v >= 10000 && v <= 50000000 ? v : (decimal?)null;
        }

        // ===== Danh mục: từ khóa -> mã danh mục (theo dữ liệu mẫu 5 danh mục) =====
        // Dùng TÊN danh mục trong DB để so khớp, nên đổi mã danh mục cũng không sao.
        public static readonly Dictionary<string, string[]> TuKhoaDanhMuc = new Dictionary<string, string[]>
        {
            { "vay",      new[] { "vay", "dam", "chan vay", "set vay" } },
            { "so mi",    new[] { "so mi", "somi", "ao kieu", "ao so mi" } },
            { "khoac",    new[] { "khoac", "ao khoac", "hoodie", "sweater", "cardigan", "jacket" } },
            { "quan",     new[] { "quan", "jeans", "jean", "quan dai", "quan jeans" } },
            { "thun",     new[] { "ao thun", "thun", "polo", "ao phong", "t shirt", "tshirt" } }
        };

        // Từ để nhận ra danh mục trong TÊN sản phẩm. Không dùng "dam" vì "đầm" và "đậm" bỏ dấu đều thành "dam".
        public static readonly Dictionary<string, string[]> TuKhoaTenSanPham = new Dictionary<string, string[]>
        {
            { "vay",   new[] { "vay" } },
            { "so mi", new[] { "so mi" } },
            { "khoac", new[] { "khoac", "hoodie", "sweater", "cardigan" } },
            { "quan",  new[] { "quan", "jeans" } },
            { "thun",  new[] { "thun", "polo" } }
        };

        // Trả về các "khóa" danh mục tìm thấy trong câu (vay, so mi, khoac, quan, thun)
        public static List<string> TachDanhMuc(string daBoDau)
        {
            var kq = new List<string>();
            foreach (var kv in TuKhoaDanhMuc)
                if (CoCum(daBoDau, kv.Value)) kq.Add(kv.Key);
            // "ao thun", "ao khoac", "ao so mi" đã cụ thể thì không cần thêm gì; "quan" trong "ao quan" hiếm gặp
            return kq;
        }

        // Từ không mang nghĩa tìm kiếm
        private static readonly HashSet<string> TuDung = new HashSet<string>
        {
            "toi","minh","em","anh","chi","ban","shop","oi","a","ah","nhe","nha","voi","cho","xem","tim","kiem","muon","mua",
            "can","co","khong","ko","k","gi","nao","cai","chiec","bo","loai","san","pham","sp","hang","gia","re","dep","duoi",
            "tren","tu","khoang","tam","hon","it","nhieu","nhat","va","hoac","la","thi","ma","de","cua","size","sz","con",
            "het","ton","kho","bao","vnd","dong","nghin","ngan","tr","trieu","vay","ok","nay","duoc","the","sao","ai",
            "mau","nhung","cac","may","khach","hien","hok","hem","ha","ne","di","coi","thu","ra","vao","trong","ngoai",
            "len","xuong","day","mot","hai","ba","bon","xs","xl","xxl","2xl","free","freesize"
        };

        // Từ khóa nội dung (dùng để so tên sản phẩm). "vay" là từ dừng vì đã xử lý qua danh mục.
        public static List<string> TuKhoaNoiDung(string daBoDau)
        {
            // "200k den 400k": chữ "den" ở đây là "đến", không phải màu đen
            string s = Regex.Replace(daBoDau, @"(\d\s*(k|nghin|ngan|tr|trieu)?\s*)den(\s*\d)", "$1 - $3");
            s = Regex.Replace(s, @"\btu\b", " ");
            return TachTu(s)
                .Where(t => t.Length >= 2 && !TuDung.Contains(t) && !Regex.IsMatch(t, @"^\d+[a-z]*$"))
                .Distinct().ToList();
        }

        // ===== Nhận dạng ý định =====
        public enum YDinh { ChaoHoi, CamOn, DonHang, GiaoHang, DoiTra, ThanhToan, LienHe, Size, TimSanPham }

        public static YDinh NhanDien(string s)
        {
            // Chỉ là lời chào khi ngoài từ chào ra không còn từ nào khác (tránh nhầm "hello kitty")
            var tuChao = new[] { "xin", "chao", "hi", "hello", "helo", "alo", "hey", "ad", "admin" };
            if (s.Length <= 25 && Regex.IsMatch(s, @"^(xin chao|chao|hi|hello|helo|alo|hey|shop oi|ad oi|admin oi)\b")
                && TuKhoaNoiDung(s).All(t => tuChao.Contains(t)) && TachDanhMuc(s).Count == 0)
                return YDinh.ChaoHoi;
            if (CoCum(s, "cam on", "thank", "thanks", "tks", "ok cam on"))
                return YDinh.CamOn;
            if (CoCum(s, "don hang", "don cua toi", "don cua minh", "ma don", "kiem tra don", "tra cuu", "tinh trang don",
                         "trang thai don", "theo doi don", "huy don", "da dat", "dat hang roi", "giao chua", "toi dau roi")
                || Regex.IsMatch(s, @"#\s*\d+") || Regex.IsMatch(s, @"\bdon\s*(so\s*)?\d+"))
                return YDinh.DonHang;
            if (CoCum(s, "ship", "phi ship", "giao hang", "van chuyen", "bao lau", "may ngay", "freeship", "phi giao"))
                return YDinh.GiaoHang;
            if (CoCum(s, "doi tra", "doi hang", "tra hang", "hoan tien", "doi size", "bao hanh", "loi"))
                return YDinh.DoiTra;
            if (CoCum(s, "thanh toan", "vnpay", "cod", "chuyen khoan", "the ngan hang", "tra gop", "momo", "qr"))
                return YDinh.ThanhToan;
            if (CoCum(s, "lien he", "hotline", "so dien thoai", "sdt", "dia chi", "o dau", "gio mo cua", "mo cua", "email", "zalo", "facebook"))
                return YDinh.LienHe;
            if (CoCum(s, "bang size", "chon size", "tu van size", "mac size", "size nao", "size gi", "vua size")
                || TachCanNang(s).HasValue)
                return YDinh.Size;
            return YDinh.TimSanPham;
        }

        public static bool HoiTonKho(string s)
        {
            return CoCum(s, "con hang", "con khong", "con ko", "con size", "het hang", "ton kho", "con bao nhieu", "con k");
        }
    }
}
