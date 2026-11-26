using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace CERP.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class ErpAuthorizeAttribute : AuthorizeAttribute
    {
        public string LoginController { get; set; }

        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            if (filterContext == null) throw new ArgumentNullException("filterContext");

            if (IsAnonymousAllowed(filterContext)) return;

            var user = SessionManager.Current;
            filterContext.HttpContext.Response.Cache.SetCacheability(HttpCacheability.NoCache);

            if (user == null)
            {
                RedirectToLogin(filterContext, "Account");
                return;
            }

            if (!string.IsNullOrWhiteSpace(Roles))
            {
                var allowedRoles = Roles.Split(',').Select(r => r.Trim()).ToList();
                if (!allowedRoles.Contains(user.Role))
                {
                    filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
                    {
                        { "controller", "Account" },
                        { "action", "AccessDenied" }
                    });
                }
            }
        }

        private static bool IsAnonymousAllowed(AuthorizationContext filterContext)
        {
            return filterContext.ActionDescriptor.GetCustomAttributes(typeof(AllowAnonymousAttribute), true).Any()
                || filterContext.ActionDescriptor.ControllerDescriptor
                    .GetCustomAttributes(typeof(AllowAnonymousAttribute), true).Any();
        }

        private static void RedirectToLogin(AuthorizationContext filterContext, string loginController)
        {
            var loginPath = "/" + loginController + "/Login";
            var values = new RouteValueDictionary
            {
                { "controller", loginController },
                { "action", "Login" }
            };

            var rawUrl = filterContext.HttpContext.Request.RawUrl;
            if (!string.IsNullOrEmpty(rawUrl) &&
                !rawUrl.StartsWith(loginPath, StringComparison.OrdinalIgnoreCase))
            {
                values.Add("returnUrl", rawUrl);
            }

            filterContext.Result = new RedirectToRouteResult(values);
        }
    }
}
