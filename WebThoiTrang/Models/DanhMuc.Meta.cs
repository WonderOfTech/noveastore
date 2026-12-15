using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace WebThoiTrang.Models
{
    [MetadataType(typeof(DanhMucMeta))]
    public partial class DanhMuc { }

    public class DanhMucMeta
    {
        [Required(ErrorMessage = "Vui lòng nhập tên danh mục")]
        [StringLength(100, ErrorMessage = "Tối đa 100 ký tự")]
        [Display(Name = "Tên danh mục")]
        public string TenDanhMuc { get; set; }

        [StringLength(500, ErrorMessage = "Tối đa 500 ký tự")]
        [Display(Name = "Mô tả")]
        public string MoTa { get; set; }
    }
}