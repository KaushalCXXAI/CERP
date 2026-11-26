using System.Web.Mvc;
using CERP.BLL;
using CERP.DAL;
using CERP.Filters;
using CERP.Models;

namespace CERP.Controllers
{
    [AllowAnonymous]
    public class StudentAccountController : Controller
    {
        public ActionResult Login(string returnUrl)
        {
            var current = SessionManager.Current;
            if (current != null) return RedirectAfterLogin(current);

            return RedirectToAction("Login", "Account", new { returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(StudentLoginViewModel model)
        {
            var current = SessionManager.Current;
            if (current != null) return RedirectAfterLogin(current);

            if (!ModelState.IsValid)
            {
                TempData["LoginError"] = "Enter both username and password.";
                return RedirectToAction("Login", "Account", new { returnUrl = model.ReturnUrl });
            }

            try
            {
                var result = new AuthService().Authenticate(model.UserName, model.Password);
                if (!result.Succeeded)
                {
                    TempData["LoginError"] = result.ErrorMessage;
                    return RedirectToAction("Login", "Account", new { returnUrl = model.ReturnUrl });
                }

                SessionManager.SignIn(result.User);

                if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                {
                    return Redirect(model.ReturnUrl);
                }

                return RedirectAfterLogin(result.User);
            }
            catch (DataAccessException ex)
            {
                TempData["LoginError"] = ex.Message;
                return RedirectToAction("Login", "Account", new { returnUrl = model.ReturnUrl });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            SessionManager.SignOut();
            return RedirectToAction("Login", "Account");
        }

        private ActionResult RedirectAfterLogin(CurrentUser user)
        {
            return user.IsStudent
                ? RedirectToAction("Index", "StudentPortal")
                : RedirectToAction("Index", "Dashboard");
        }
    }
}
