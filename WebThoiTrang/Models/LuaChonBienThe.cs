using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace WebThoiTrang.Models
{
    public static class LuaChonBienThe
    {
        public static readonly string[] KichCo = { "XS", "S", "M", "L", "XL", "2XL", "Free size" };
        public static readonly string[] MauSac = { "Tiêu chuẩn", "Đen", "Trắng", "Xám", "Be", "Nâu", "Đỏ", "Hồng", "Xanh navy", "Xanh dương", "Xanh lá", "Vàng" };
        public static IEnumerable<SelectListItem> Tao(IEnumerable<string> ds, string chon)
        {
            var list = ds.ToList();
            if (!string.IsNullOrEmpty(chon) && !list.Contains(chon)) list.Add(chon);
            return list.Select(x => new SelectListItem { Value = x, Text = x, Selected = x == chon });
        }
    }
}