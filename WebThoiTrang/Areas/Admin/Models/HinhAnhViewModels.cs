using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebThoiTrang.Areas.Admin.Models
{
    public class HinhAnhItemVM
    {
        public int MaHinhAnh { get; set; }
        public string DuongDanAnh { get; set; }
        public string MauSac { get; set; }
        public int ThuTu { get; set; }
    }

    public class HinhAnhListVM
    {
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public string AnhDaiDien { get; set; }
        public List<HinhAnhItemVM> Items { get; set; }
        public IEnumerable<SelectListItem> MauSacs { get; set; }
    }
}