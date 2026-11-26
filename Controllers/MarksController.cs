using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CERP.BLL;
using CERP.DAL;
using CERP.Filters;
using CERP.Models;

namespace CERP.Controllers
{
    [ErpAuthorize(Roles = "Admin,Faculty")]
    public class MarksController : Controller
    {
        private readonly MarksDAL _marks = new MarksDAL();
        private readonly StudentDAL _students = new StudentDAL();
        private readonly SubjectDAL _subjects = new SubjectDAL();

        public ActionResult Index(int? subjectId, string search)
        {
            var current = SessionManager.Current;
            int? facultyId = current.IsFaculty ? current.FacultyId : null;

            var model = new MarkListViewModel
            {
                SubjectId = subjectId,
                Search = string.IsNullOrWhiteSpace(search) ? null : search.Trim(),
                IsAdmin = current.IsAdmin,
                Subjects = SubjectOptions(facultyId)
            };

            try
            {
                model.Marks = _marks.GetRecords(subjectId, facultyId, model.Search);
            }
            catch (DataAccessException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return View(model);
        }

        public ActionResult Create(int? subjectId)
        {
            var model = new MarkFormViewModel();
            if (subjectId.HasValue) model.Mark.SubjectId = subjectId.Value;

            return View("Form", PrepareForm(model, "Enter Marks", "Save Marks", subjectId));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MarkFormViewModel model)
        {
            int? selectedSubjectId = model.Mark != null && model.Mark.SubjectId > 0 ? model.Mark.SubjectId : (int?)null;
            if (model.Mark == null) return View("Form", PrepareForm(model, "Enter Marks", "Save Marks", selectedSubjectId));

            ValidateMarks(model.Mark);

            if (!ModelState.IsValid) return View("Form", PrepareForm(model, "Enter Marks", "Save Marks", selectedSubjectId));

            try
            {
                if (!IsEligibleStudentSubject(model.Mark.StudentId, model.Mark.SubjectId))
                {
                    ModelState.AddModelError(string.Empty, "The selected student is not enrolled in the selected subject.");
                    return View("Form", PrepareForm(model, "Enter Marks", "Save Marks", selectedSubjectId));
                }

                if (_marks.StudentSubjectExists(model.Mark.StudentId, model.Mark.SubjectId, null))
                {
                    ModelState.AddModelError(string.Empty, "Marks for this student and subject already exist. Use Edit instead.");
                    return View("Form", PrepareForm(model, "Enter Marks", "Save Marks", selectedSubjectId));
                }

                _marks.Insert(model.Mark, SessionManager.Current.UserId);
                TempData["Success"] = "Marks saved successfully.";
                return RedirectToAction("Index");
            }
            catch (DataAccessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("Form", PrepareForm(model, "Enter Marks", "Save Marks", selectedSubjectId));
            }
        }

        public ActionResult Edit(int id)
        {
            try
            {
                var mark = _marks.GetById(id);
                if (mark == null) return HttpNotFound();

                var current = SessionManager.Current;
                if (current.IsFaculty && !_marks.IsMarkAllowedForFaculty(id, current.FacultyId.Value))
                {
                    return RedirectToAction("AccessDenied", "Account");
                }

                return View("Form", PrepareForm(new MarkFormViewModel { Mark = mark }, "Edit Marks", "Update Marks", mark.SubjectId));
            }
            catch (DataAccessException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MarkFormViewModel model)
        {
            if (model.Mark == null) return HttpNotFound();
            model.Mark.MarkId = id;
            int? selectedSubjectId = model.Mark.SubjectId > 0 ? model.Mark.SubjectId : (int?)null;

            ValidateMarks(model.Mark);

            if (!ModelState.IsValid) return View("Form", PrepareForm(model, "Edit Marks", "Update Marks", selectedSubjectId));

            try
            {
                var current = SessionManager.Current;
                if (current.IsFaculty && !_marks.IsMarkAllowedForFaculty(id, current.FacultyId.Value))
                {
                    return RedirectToAction("AccessDenied", "Account");
                }

                if (!IsEligibleStudentSubject(model.Mark.StudentId, model.Mark.SubjectId))
                {
                    ModelState.AddModelError(string.Empty, "The selected student is not enrolled in the selected subject.");
                    return View("Form", PrepareForm(model, "Edit Marks", "Update Marks", selectedSubjectId));
                }

                if (_marks.StudentSubjectExists(model.Mark.StudentId, model.Mark.SubjectId, id))
                {
                    ModelState.AddModelError(string.Empty, "Another marks record already exists for this student and subject.");
                    return View("Form", PrepareForm(model, "Edit Marks", "Update Marks", selectedSubjectId));
                }

                if (!_marks.Update(model.Mark, current.UserId)) return HttpNotFound();
                TempData["Success"] = "Marks updated successfully.";
                return RedirectToAction("Index");
            }
            catch (DataAccessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("Form", PrepareForm(model, "Edit Marks", "Update Marks", selectedSubjectId));
            }
        }

        private void ValidateMarks(Mark mark)
        {
            string error;
            if (!MarksService.Validate(mark, out error))
            {
                ModelState.AddModelError(string.Empty, error);
            }
        }

        private bool IsEligibleStudentSubject(int studentId, int subjectId)
        {
            return studentId > 0 && subjectId > 0 && _students.IsEnrolledInSubject(studentId, subjectId);
        }

        private MarkFormViewModel PrepareForm(MarkFormViewModel model, string title, string submitText, int? subjectId)
        {
            int? facultyId = SessionManager.Current.IsFaculty ? SessionManager.Current.FacultyId : null;

            var students = subjectId.HasValue && subjectId.Value > 0
                ? _students.GetBySubjectId(subjectId.Value)
                : _students.GetAll(null, null, null, facultyId);

            model.Students = students.Select(s => new SelectListItem
            {
                Value = s.StudentId.ToString(),
                Text = s.EnrollmentNumber + " - " + s.FullName
            });

            model.Subjects = SubjectOptions(facultyId);
            model.PageTitle = title;
            model.SubmitText = submitText;
            return model;
        }

        private IEnumerable<SelectListItem> SubjectOptions(int? facultyId)
        {
            return _subjects.GetAll(null, null, null, facultyId).Select(s => new SelectListItem
            {
                Value = s.SubjectId.ToString(),
                Text = s.SubjectCode + " - " + s.SubjectName
            });
        }
    }
}
