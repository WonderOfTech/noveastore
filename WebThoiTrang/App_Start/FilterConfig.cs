using System.Web;
using System.Web.Mvc;
using WebThoiTrang.Areas.Admin.Controllers;

namespace WebThoiTrang
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
            filters.Add(new AdminAreaAuthorizeAttribute());
        }
    }
}
