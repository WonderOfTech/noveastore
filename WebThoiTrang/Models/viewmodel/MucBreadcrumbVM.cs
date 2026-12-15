namespace WebThoiTrang.Models.ViewModel
{
    /// <summary>Một mục của partial <c>_Breadcrumb</c>. <see cref="Url"/> null/rỗng = mục hiện tại (không có liên kết).</summary>
    public class MucBreadcrumbVM
    {
        public MucBreadcrumbVM() { }

        public MucBreadcrumbVM(string ten, string url = null)
        {
            Ten = ten;
            Url = url;
        }

        public string Ten { get; set; }
        public string Url { get; set; }
    }
}
