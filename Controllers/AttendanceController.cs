using System;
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
    public class AttendanceController : Controller
    {
        private readonly AttendanceDAL _attendance = new AttendanceDAL();
        private readonly SubjectDAL _subjects = new SubjectDAL();

        public ActionResult Index(int? subjectId, DateTime? fromDate, DateTime? toDate, string search)
        {
            var current = SessionManager.Current;
            int? facultyId = current.IsFaculty ? current.FacultyId : null;

            var model = new AttendanceListViewModel
            {
                SubjectId = subjectId,
                FromDate = fromDate,
                ToDate = toDate,
                Search = string.IsNullOrWhiteSpace(search) ? null : search.Trim(),
                IsAdmin = current.IsAdmin,
                Subjects = SubjectOptions(facultyId)
            };

            try
            {
                model.Records = _attendance.GetRecords(subjectId, fromDate, toDate, facultyId, model.Search);
                model.Summary = _attendance.GetSummary(subjectId, facultyId);
            }
            catch (DataAccessException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return View(model);
        }

        public ActionResult Mark(int? subjectId, DateTime? attendanceDate)
        {
            var model = new AttendanceFormViewModel
            {
                SubjectId = subjectId,
                AttendanceDate = attendanceDate ?? DateTime.Today
            };

            try
            {
                if (subjectId.HasValue)
                {
                    if (!CanAccessSubject(subjectId.Value))
                    {
                        return RedirectToAction("AccessDenied", "Account");
                    }

                    var subject = _subjects.GetById(subjectId.Value);
                    if (subject == null) return HttpNotFound();

                    model.SelectedSubjectName = subject.SubjectCode + " - " + subject.SubjectName;
                    model.Students = _attendance.GetEnrolledStudents(subjectId.Value, model.AttendanceDate);
                }
            }
            catch (DataAccessException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return View(BuildForm(model));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Mark(AttendanceFormViewModel model)
        {
            if (!model.SubjectId.HasValue)
            {
                ModelState.AddModelError("SubjectId", "Select a subject.");
            }

            if (model.Students == null || model.Students.Count == 0)
            {
                ModelState.AddModelError(string.Empty, "No students are enrolled for the selected subject's department.");
            }

            string dateError;
            if (!AttendanceService.ValidateDate(model.AttendanceDate, out dateError))
            {
                ModelState.AddModelError("AttendanceDate", dateError);
            }

            if (!ModelState.IsValid) return View(BuildForm(model));

            try
            {
                if (!CanAccessSubject(model.SubjectId.Value))
                {
                    return RedirectToAction("AccessDenied", "Account");
                }

                string saveError;
                bool saved = _attendance.Save(model.SubjectId.Value, model.AttendanceDate,
                    SessionManager.Current.UserId, model.Students, out saveError);

                if (!saved)
                {
                    ModelState.AddModelError(string.Empty, saveError);
                    return View(BuildForm(model));
                }

                TempData["Success"] = "Attendance saved successfully.";
                return RedirectToAction("Mark", new
                {
                    subjectId = model.SubjectId.Value,
                    attendanceDate = model.AttendanceDate.ToString("yyyy-MM-dd")
                });
            }
            catch (DataAccessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(BuildForm(model));
            }
        }

        private bool CanAccessSubject(int subjectId)
        {
            var current = SessionManager.Current;
            if (current.IsAdmin) return true;

            var subject = _subjects.GetById(subjectId);
            return subject != null && subject.FacultyId.HasValue && subject.FacultyId.Value == current.FacultyId;
        }

        private AttendanceFormViewModel BuildForm(AttendanceFormViewModel model)
        {
            int? facultyId = SessionManager.Current.IsFaculty ? SessionManager.Current.FacultyId : null;
            model.Subjects = SubjectOptions(facultyId);
            if (model.AttendanceDate == default(DateTime)) model.AttendanceDate = DateTime.Today;
            if (model.Students == null) model.Students = new List<AttendanceMarkItem>();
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
