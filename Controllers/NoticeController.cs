using System;
using System.Web.Mvc;
using CERP.DAL;
using CERP.Filters;
using CERP.Models;

namespace CERP.Controllers
{
    [ErpAuthorize(Roles = "Admin,Faculty")]
    public class NoticeController : Controller
    {
        private readonly NoticeDAL _notices = new NoticeDAL();

        public ActionResult Index()
        {
            var model = new NoticeListViewModel
            {
                IsAdmin = SessionManager.Current.IsAdmin
            };

            try
            {
                model.Notices = _notices.GetAll();
            }
            catch (DataAccessException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return View(model);
        }

        [ErpAuthorize(Roles = "Admin")]
        public ActionResult Create()
        {
            return View("Form", PrepareForm(new Notice { PublishedDate = DateTime.Today },
                "Publish Notice", "Publish"));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ErpAuthorize(Roles = "Admin")]
        public ActionResult Create(Notice notice)
        {
            if (notice.PublishedDate > DateTime.Today.AddYears(1))
            {
                ModelState.AddModelError("PublishedDate", "Published date is not valid.");
            }

            if (!ModelState.IsValid) return View("Form", PrepareForm(notice, "Publish Notice", "Publish"));

            try
            {
                notice.CreatedByUserId = SessionManager.Current.UserId;
                _notices.Insert(notice);
                TempData["Success"] = "Notice published successfully.";
                return RedirectToAction("Index");
            }
            catch (DataAccessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("Form", PrepareForm(notice, "Publish Notice", "Publish"));
            }
        }

        [ErpAuthorize(Roles = "Admin")]
        public ActionResult Edit(int id)
        {
            try
            {
                var notice = _notices.GetById(id);
                if (notice == null) return HttpNotFound();
                return View("Form", PrepareForm(notice, "Edit Notice", "Update Notice"));
            }
            catch (DataAccessException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ErpAuthorize(Roles = "Admin")]
        public ActionResult Edit(int id, Notice notice)
        {
            notice.NoticeId = id;

            if (!ModelState.IsValid) return View("Form", PrepareForm(notice, "Edit Notice", "Update Notice"));

            try
            {
                if (!_notices.Update(notice)) return HttpNotFound();
                TempData["Success"] = "Notice updated successfully.";
                return RedirectToAction("Index");
            }
            catch (DataAccessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("Form", PrepareForm(notice, "Edit Notice", "Update Notice"));
            }
        }

        [ErpAuthorize(Roles = "Admin")]
        public ActionResult Delete(int id)
        {
            try
            {
                var notice = _notices.GetById(id);
                if (notice == null) return HttpNotFound();
                return View(notice);
            }
            catch (DataAccessException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [ErpAuthorize(Roles = "Admin")]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                if (!_notices.Delete(id)) return HttpNotFound();
                TempData["Success"] = "Notice deleted successfully.";
            }
            catch (DataAccessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Index");
        }

        private Notice PrepareForm(Notice notice, string title, string submitText)
        {
            ViewBag.PageTitle = title;
            ViewBag.SubmitText = submitText;
            return notice;
        }
    }
}
