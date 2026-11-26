using System;
using System.Web.Mvc;
using CERP.BLL;
using CERP.DAL;
using CERP.Filters;
using CERP.Models;

namespace CERP.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        public ActionResult Login(string returnUrl)
        {
            if (SessionManager.Current != null) return RedirectAfterLogin(SessionManager.Current);

            var error = TempData["LoginError"] as string;
            if (!string.IsNullOrEmpty(error)) ModelState.AddModelError(string.Empty, error);

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (SessionManager.Current != null) return RedirectAfterLogin(SessionManager.Current);

            if (!ModelState.IsValid) return View(model);

            try
            {
                var result = new AuthService().Authenticate(model.UserName, model.Password);
                if (!result.Succeeded)
                {
                    ModelState.AddModelError(string.Empty, result.ErrorMessage);
                    return View(model);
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
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            SessionManager.SignOut();
            return RedirectToAction("Login");
        }

        public ActionResult AccessDenied()
        {
            return View();
        }

        private ActionResult RedirectAfterLogin(CurrentUser user)
        {
            return user.IsStudent
                ? RedirectToAction("Index", "StudentPortal")
                : RedirectToAction("Index", "Dashboard");
        }
    }
}
