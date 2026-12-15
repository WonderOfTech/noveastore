using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace WebThoiTrang.Areas.Admin.Models
{
    public class BienTheItemVM
    {
        public int MaBienThe { get; set; }
        public string MaSKU { get; set; }
        public string KichCo { get; set; }
        public string MauSac { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuongTon { get; set; }
        public bool TrangThai { get; set; }
    }

    public class BienTheListVM
    {
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public List<BienTheItemVM> Items { get; set; }
    }

    public class BienTheFormVM
    {
        public int MaBienThe { get; set; }
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã SKU")]
        [StringLength(50, ErrorMessage = "Tối đa 50 ký tự")]
        [RegularExpression(@"^[A-Za-z0-9_\-]+$", ErrorMessage = "SKU chỉ gồm chữ không dấu, số, gạch ngang, gạch dưới")]
        [Display(Name = "Mã SKU")]
        public string MaSKU { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn kích cỡ")]
        [StringLength(20)]
        [Display(Name = "Kích cỡ")]
        public string KichCo { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn màu sắc")]
        [StringLength(50)]
        [Display(Name = "Màu sắc")]
        public string MauSac { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá bán")]
        [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "Giá bán không hợp lệ")]
        [Display(Name = "Giá bán (đ)")]
        public decimal? GiaBan { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số lượng tồn")]
        [Range(0, 1000000, ErrorMessage = "Số lượng tồn không hợp lệ")]
        [Display(Name = "Số lượng tồn")]
        public int? SoLuongTon { get; set; }

        [Display(Name = "Đang bán")]
        public bool TrangThai { get; set; }

        public IEnumerable<SelectListItem> KichCos { get; set; }
        public IEnumerable<SelectListItem> MauSacs { get; set; }
    }
}