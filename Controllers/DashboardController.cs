using System.Web.Mvc;
using CERP.DAL;
using CERP.Filters;

namespace CERP.Controllers
{
    [ErpAuthorize(Roles = "Admin,Faculty")]
    public class DashboardController : Controller
    {
        public ActionResult Index()
        {
            try
            {
                return View(new DashboardDAL().GetDashboard());
            }
            catch (DataAccessException ex)
            {
                TempData["Error"] = ex.Message;
                return View(new CERP.Models.DashboardViewModel());
            }
        }
    }
}
