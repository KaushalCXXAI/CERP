using System.Web.Mvc;

namespace CERP
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new CERP.Filters.ErpAuthorizeAttribute());
            filters.Add(new HandleErrorAttribute());
        }
    }
}
