using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Web;

namespace WebThoiTrang.Helpers
{
    public static class AnhHelper
    {
        public const string ThuMucUpload = "/Content/images/uploads/";
        public const int DungLuongToiDaMB = 2;
        private static readonly string[] DuoiChoPhep = { ".jpg", ".jpeg", ".png" };

        // Trả về null nếu hợp lệ, ngược lại trả về câu thông báo lỗi
        public static string KiemTra(HttpPostedFileBase file)
        {
            if (file == null || file.ContentLength == 0)
                return "Chưa chọn file ảnh.";

            string tenFile = Path.GetFileName(file.FileName ?? "");
            if (file.ContentLength > DungLuongToiDaMB * 1024 * 1024)
                return "Ảnh \"" + tenFile + "\" vượt quá " + DungLuongToiDaMB + " MB.";

            string duoi = Path.GetExtension(tenFile).ToLowerInvariant();
            if (!DuoiChoPhep.Contains(duoi))
                return "Ảnh \"" + tenFile + "\" không đúng định dạng (chỉ nhận .jpg, .jpeg, .png).";

            // Đuôi file có thể bị đổi tên giả, nên đọc thử nội dung để chắc đây là ảnh thật
            try
            {
                using (var img = Image.FromStream(file.InputStream, false, true))
                {
                    bool laJpg = img.RawFormat.Equals(ImageFormat.Jpeg);
                    bool laPng = img.RawFormat.Equals(ImageFormat.Png);
                    if (!laJpg && !laPng)
                        return "File \"" + tenFile + "\" không phải ảnh JPG/PNG hợp lệ.";
                }
            }
            catch (Exception)
            {
                return "File \"" + tenFile + "\" không phải ảnh hợp lệ.";
            }
            finally
            {
                file.InputStream.Position = 0;
            }
            return null;
        }

        // Lưu file với tên ngẫu nhiên (không dùng tên do người dùng gửi), trả về đường dẫn lưu vào DB
        public static string Luu(HttpPostedFileBase file)
        {
            string duoi = Path.GetExtension(Path.GetFileName(file.FileName)).ToLowerInvariant();
            string ten = Guid.NewGuid().ToString("N") + duoi;
            string thuMuc = HttpContext.Current.Server.MapPath("~" + ThuMucUpload);
            Directory.CreateDirectory(thuMuc);
            file.SaveAs(Path.Combine(thuMuc, ten));
            return ThuMucUpload + ten;
        }

        // Chỉ xóa file do admin upload. Ảnh mẫu trong /Content/images/sanpham/ không bao giờ bị xóa
        public static void Xoa(string duongDan)
        {
            if (string.IsNullOrEmpty(duongDan)) return;
            if (!duongDan.StartsWith(ThuMucUpload, StringComparison.OrdinalIgnoreCase)) return;

            string ten = Path.GetFileName(duongDan);
            string full = Path.Combine(HttpContext.Current.Server.MapPath("~" + ThuMucUpload), ten);
            if (File.Exists(full)) File.Delete(full);
        }
    }
}