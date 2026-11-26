using System;
using System.Linq;
using System.Web.Mvc;
using CERP.BLL;
using CERP.DAL;
using CERP.Filters;
using CERP.Models;

namespace CERP.Controllers
{
    [ErpAuthorize(Roles = "Admin")]
    public class FacultyController : Controller
    {
        private readonly FacultyDAL _faculty = new FacultyDAL();
        private readonly DepartmentDAL _departments = new DepartmentDAL();
        private readonly UserDAL _users = new UserDAL();

        public ActionResult Index(string search, int? departmentId)
        {
            var model = new FacultyListViewModel
            {
                Search = string.IsNullOrWhiteSpace(search) ? null : search.Trim(),
                DepartmentId = departmentId,
                Departments = DepartmentOptions()
            };

            try
            {
                model.Faculty = _faculty.GetAll(model.Search, departmentId);
            }
            catch (DataAccessException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return View(model);
        }

        public ActionResult Create()
        {
            return View("Form", PrepareForm(new FacultyFormViewModel(), "Add Faculty", "Save Faculty"));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(FacultyFormViewModel model)
        {
            if (model.Faculty != null)
            {
                ValidateLogin(model.Faculty, null);
                ValidateEmail(model.Faculty, null);
            }

            if (!ModelState.IsValid) return View("Form", PrepareForm(model, "Add Faculty", "Save Faculty"));

            try
            {
                _faculty.Insert(model.Faculty);
                TempData["Success"] = "Faculty member added successfully.";
                return RedirectToAction("Index");
            }
            catch (DataAccessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("Form", PrepareForm(model, "Add Faculty", "Save Faculty"));
            }
        }

        public ActionResult Edit(int id)
        {
            try
            {
                var faculty = _faculty.GetById(id);
                if (faculty == null) return HttpNotFound();

                var model = new FacultyFormViewModel { Faculty = faculty };
                return View("Form", PrepareForm(model, "Edit Faculty", "Update Faculty"));
            }
            catch (DataAccessException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, FacultyFormViewModel model)
        {
            if (model.Faculty == null) return HttpNotFound();

            Faculty existing;
            try
            {
                existing = _faculty.GetById(id);
                if (existing == null) return HttpNotFound();
            }
            catch (DataAccessException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index");
            }

            model.Faculty.FacultyId = id;
            model.Faculty.UserId = existing.UserId;
            ValidateLogin(model.Faculty, existing);
            ValidateEmail(model.Faculty, id);

            if (!ModelState.IsValid) return View("Form", PrepareForm(model, "Edit Faculty", "Update Faculty"));

            try
            {
                if (!_faculty.Update(model.Faculty)) return HttpNotFound();
                TempData["Success"] = "Faculty member updated successfully.";
                return RedirectToAction("Index");
            }
            catch (DataAccessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("Form", PrepareForm(model, "Edit Faculty", "Update Faculty"));
            }
        }

        public ActionResult Delete(int id)
        {
            try
            {
                var faculty = _faculty.GetById(id);
                if (faculty == null) return HttpNotFound();
                return View(faculty);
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
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                if (!_faculty.Delete(id)) return HttpNotFound();
                TempData["Success"] = "Faculty member deleted successfully.";
            }
            catch (DataAccessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Index");
        }

        private void ValidateEmail(Faculty faculty, int? excludeFacultyId)
        {
            if (string.IsNullOrWhiteSpace(faculty.Email)) return;

            faculty.Email = faculty.Email.Trim();
            if (_faculty.EmailExists(faculty.Email, excludeFacultyId))
            {
                ModelState.AddModelError("Faculty.Email", "This email address is already in use.");
            }
        }

        private void ValidateLogin(Faculty faculty, Faculty existing)
        {
            bool hasUsername = !string.IsNullOrWhiteSpace(faculty.LoginUsername);
            bool hasPassword = !string.IsNullOrWhiteSpace(faculty.LoginPassword);

            if (existing == null)
            {
                if (!hasUsername && !hasPassword) return;

                if (!hasUsername || !hasPassword)
                {
                    ModelState.AddModelError("Faculty.LoginUsername",
                        "Enter both a login username and an initial password, or leave both blank.");
                    return;
                }

                faculty.LoginUsername = faculty.LoginUsername.Trim();
                if (_users.UsernameExists(faculty.LoginUsername, null))
                {
                    ModelState.AddModelError("Faculty.LoginUsername", "This login username is already in use.");
                    return;
                }

                if (faculty.LoginPassword.Trim().Length < 8)
                {
                    ModelState.AddModelError("Faculty.LoginPassword", "Password must be at least 8 characters.");
                    return;
                }

                byte[] hash;
                byte[] salt;
                PasswordHasher.CreateHash(faculty.LoginPassword, out hash, out salt);
                faculty.PasswordHash = hash;
                faculty.PasswordSalt = salt;
                return;
            }

            faculty.LoginUsername = hasUsername ? faculty.LoginUsername.Trim() : existing.LoginUsername;

            if (!string.Equals(faculty.LoginUsername, existing.LoginUsername, StringComparison.OrdinalIgnoreCase) &&
                _users.UsernameExists(faculty.LoginUsername, existing.UserId))
            {
                ModelState.AddModelError("Faculty.LoginUsername", "This login username is already in use.");
                return;
            }

            if (!hasPassword)
            {
                faculty.PasswordHash = null;
                faculty.PasswordSalt = null;
                return;
            }

            if (faculty.LoginPassword.Trim().Length < 8)
            {
                ModelState.AddModelError("Faculty.LoginPassword", "Password must be at least 8 characters.");
                return;
            }

            byte[] newHash;
            byte[] newSalt;
            PasswordHasher.CreateHash(faculty.LoginPassword, out newHash, out newSalt);
            faculty.PasswordHash = newHash;
            faculty.PasswordSalt = newSalt;
        }

        private FacultyFormViewModel PrepareForm(FacultyFormViewModel model, string title, string submitText)
        {
            model.Departments = DepartmentOptions();
            model.PageTitle = title;
            model.SubmitText = submitText;
            return model;
        }

        private System.Collections.Generic.IEnumerable<SelectListItem> DepartmentOptions()
        {
            return _departments.GetAll().Select(d => new SelectListItem
            {
                Value = d.DepartmentId.ToString(),
                Text = d.DepartmentName
            });
        }
    }
}
