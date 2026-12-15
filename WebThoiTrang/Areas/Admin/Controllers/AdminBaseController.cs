using System;
using System.Web.Mvc;
using System.Web.Routing;
using WebThoiTrang.Helpers;

namespace WebThoiTrang.Areas.Admin.Controllers
{
    public class AdminAuthorizeAttribute : AuthorizeAttribute
    {
        public AdminAuthorizeAttribute()
        {
            Roles = AuthHelper.VaiTroAdmin;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            if (filterContext.HttpContext.User != null && filterContext.HttpContext.User.Identity.IsAuthenticated)
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new
                    {
                        area = "",
                        controller = "TaiKhoan",
                        action = "KhongCoQuyen"
                    }));
                return;
            }

            base.HandleUnauthorizedRequest(filterContext);
        }
    }

    public class AdminAreaAuthorizeAttribute : AdminAuthorizeAttribute
    {
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            string area = filterContext.RouteData.DataTokens["area"] as string;
            if (!string.Equals(area, "Admin", StringComparison.OrdinalIgnoreCase))
                return;

            base.OnAuthorization(filterContext);
        }
    }

    [AdminAuthorize]
    public abstract class AdminBaseController : Controller
    {
    }
}