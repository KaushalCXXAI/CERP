using System.Web.Mvc;
using CERP.Filters;

namespace CERP.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            var current = SessionManager.Current;
            if (current == null) return RedirectToAction("Login", "Account");
            return current.IsStudent
                ? RedirectToAction("Index", "StudentPortal")
                : RedirectToAction("Index", "Dashboard");
        }

        public ActionResult Error()
        {
            return View();
        }
    }
}
