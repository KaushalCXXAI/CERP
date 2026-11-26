using System.Web;
using CERP.Models;

namespace CERP.Filters
{
    public static class SessionManager
    {
        private const string SessionKey = "ERP_CURRENT_USER";

        public static CurrentUser Current
        {
            get
            {
                var context = HttpContext.Current;
                if (context == null || context.Session == null) return null;
                return context.Session[SessionKey] as CurrentUser;
            }
        }

        public static void SignIn(CurrentUser user)
        {
            var context = HttpContext.Current;
            if (context == null || context.Session == null) return;

            context.Session[SessionKey] = user;
            context.Session.Timeout = 60;
        }

        public static void SignOut()
        {
            var context = HttpContext.Current;
            if (context != null && context.Session != null)
            {
                context.Session.Clear();
                context.Session.Abandon();
            }
        }
    }
}
