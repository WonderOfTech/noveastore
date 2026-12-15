using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Security.Principal;
using System.Web.Security;

namespace WebThoiTrang
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // Bỏ header X-AspNetMvc-Version (không lộ phiên bản MVC).
            MvcHandler.DisableMvcResponseHeader = true;
            // X-Frame-Options đã được thêm cho mọi response trong Web.config;
            // tắt bản anti-forgery tự thêm để không bị trùng header ("SAMEORIGIN, SAMEORIGIN").
            AntiForgeryConfig.SuppressXFrameOptionsHeader = true;
        }

        protected void Application_PreSendRequestHeaders(object sender, EventArgs e)
        {
            // Header "Server" do IIS thêm, không gỡ được bằng Web.config.
            try
            {
                Response.Headers.Remove("Server");
            }
            catch (PlatformNotSupportedException)
            {
                // Pipeline Classic không cho sửa header; bỏ qua.
            }
        }

        protected void Application_PostAuthenticateRequest(object sender, EventArgs e)
        {
            HttpCookie authCookie = Request.Cookies[FormsAuthentication.FormsCookieName];
            if (authCookie == null || string.IsNullOrEmpty(authCookie.Value))
                return;

            try
            {
                FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(authCookie.Value);
                if (ticket == null || ticket.Expired)
                    return;

                string[] parts = (ticket.UserData ?? "").Split('|');
                string[] roles = (parts.Length >= 2 && !string.IsNullOrWhiteSpace(parts[1]))
                    ? new[] { parts[1] }
                    : new string[0];

                HttpContext.Current.User = new GenericPrincipal(new FormsIdentity(ticket), roles);
            }
            catch
            {
                FormsAuthentication.SignOut();
            }
        }
    }
}
