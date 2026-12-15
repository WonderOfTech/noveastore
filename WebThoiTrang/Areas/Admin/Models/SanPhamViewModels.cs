using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace WebThoiTrang.Areas.Admin.Models
{
    public class SanPhamItemVM
    {
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public string TenDanhMuc { get; set; }
        public decimal? GiaTu { get; set; }
        public int SoBienThe { get; set; }
        public int TongTon { get; set; }
        public bool TrangThai { get; set; }
        public DateTime NgayTao { get; set; }
        public string HinhAnh { get; set; }
    }

    public class SanPhamListVM
    {
        public List<SanPhamItemVM> Items { get; set; }
        public string TuKhoa { get; set; }
        public int? MaDanhMuc { get; set; }
        public int Trang { get; set; }
        public int TongTrang { get; set; }
        public IEnumerable<SelectListItem> DanhMucs { get; set; }
    }

    public class SanPhamFormVM
    {
        public int MaSanPham { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
        [StringLength(250, ErrorMessage = "Tối đa 250 ký tự")]
        [Display(Name = "Tên sản phẩm")]
        public string TenSanPham { get; set; }

        [Display(Name = "Mô tả")]
        public string MoTa { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn danh mục")]
        [Display(Name = "Danh mục")]
        public int? MaDanhMuc { get; set; }

        [Display(Name = "Đang bán")]
        public bool TrangThai { get; set; }

        [Display(Name = "Ảnh đại diện")]
        public string HinhAnhDaiDien { get; set; }   // đường dẫn ảnh hiện tại, chỉ để hiển thị
        public IEnumerable<SelectListItem> DanhMucs { get; set; }
    }
}