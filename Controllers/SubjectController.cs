using System.Linq;
using System.Web.Mvc;
using CERP.DAL;
using CERP.Filters;
using CERP.Models;

namespace CERP.Controllers
{
    public class SubjectController : Controller
    {
        private readonly SubjectDAL _subjects = new SubjectDAL();
        private readonly DepartmentDAL _departments = new DepartmentDAL();
        private readonly FacultyDAL _faculty = new FacultyDAL();

        [ErpAuthorize(Roles = "Admin,Faculty")]
        public ActionResult Index(string search, int? departmentId, int? semester)
        {
            var current = SessionManager.Current;
            var model = new SubjectListViewModel
            {
                Search = string.IsNullOrWhiteSpace(search) ? null : search.Trim(),
                DepartmentId = departmentId,
                Semester = semester,
                Departments = DepartmentOptions(),
                Semesters = LookupHelper.SemesterOptions(),
                IsAdmin = current.IsAdmin
            };

            try
            {
                model.Subjects = _subjects.GetAll(model.Search, departmentId, semester,
                    current.IsFaculty ? current.FacultyId : null);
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
            return View("Form", PrepareForm(new SubjectFormViewModel(), "Add Subject", "Save Subject"));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ErpAuthorize(Roles = "Admin")]
        public ActionResult Create(SubjectFormViewModel model)
        {
            if (model.Subject != null) Validate(model.Subject, null);

            if (!ModelState.IsValid) return View("Form", PrepareForm(model, "Add Subject", "Save Subject"));

            try
            {
                _subjects.Insert(model.Subject);
                TempData["Success"] = "Subject added successfully.";
                return RedirectToAction("Index");
            }
            catch (DataAccessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("Form", PrepareForm(model, "Add Subject", "Save Subject"));
            }
        }

        [ErpAuthorize(Roles = "Admin")]
        public ActionResult Edit(int id)
        {
            try
            {
                var subject = _subjects.GetById(id);
                if (subject == null) return HttpNotFound();

                return View("Form", PrepareForm(new SubjectFormViewModel { Subject = subject },
                    "Edit Subject", "Update Subject"));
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
        public ActionResult Edit(int id, SubjectFormViewModel model)
        {
            if (model.Subject == null) return HttpNotFound();
            model.Subject.SubjectId = id;
            Validate(model.Subject, id);

            if (!ModelState.IsValid)
                return View("Form", PrepareForm(model, "Edit Subject", "Update Subject"));

            try
            {
                if (!_subjects.Update(model.Subject)) return HttpNotFound();
                TempData["Success"] = "Subject updated successfully.";
                return RedirectToAction("Index");
            }
            catch (DataAccessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("Form", PrepareForm(model, "Edit Subject", "Update Subject"));
            }
        }

        [ErpAuthorize(Roles = "Admin")]
        public ActionResult Delete(int id)
        {
            try
            {
                var subject = _subjects.GetById(id);
                if (subject == null) return HttpNotFound();
                return View(subject);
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
                if (!_subjects.Delete(id)) return HttpNotFound();
                TempData["Success"] = "Subject deleted successfully.";
            }
            catch (DataAccessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Index");
        }

        private void Validate(Subject subject, int? excludeSubjectId)
        {
            if (string.IsNullOrWhiteSpace(subject.SubjectCode)) return;
            subject.SubjectCode = subject.SubjectCode.Trim();

            if (_subjects.CodeExists(subject.SubjectCode, excludeSubjectId))
            {
                ModelState.AddModelError("Subject.SubjectCode", "This subject code is already in use.");
            }
        }

        private SubjectFormViewModel PrepareForm(SubjectFormViewModel model, string title, string submitText)
        {
            model.Departments = DepartmentOptions();
            model.Faculties = FacultyOptions();
            model.Semesters = LookupHelper.SemesterOptions();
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

        private System.Collections.Generic.IEnumerable<SelectListItem> FacultyOptions()
        {
            return _faculty.GetAll(null, null).Select(f => new SelectListItem
            {
                Value = f.FacultyId.ToString(),
                Text = f.FacultyName
            });
        }
    }
}
