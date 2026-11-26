using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CERP.DAL;
using CERP.Filters;
using CERP.Models;

namespace CERP.Controllers
{
    [ErpAuthorize(Roles = "Student")]
    public class StudentPortalController : Controller
    {
        private readonly StudentDAL _students = new StudentDAL();
        private readonly AttendanceDAL _attendance = new AttendanceDAL();
        private readonly MarksDAL _marks = new MarksDAL();
        private readonly NoticeDAL _notices = new NoticeDAL();
        private readonly SubjectDAL _subjects = new SubjectDAL();

        public ActionResult Index()
        {
            int? studentId = CurrentStudentId();
            if (!studentId.HasValue) return RedirectToAction("AccessDenied", "Account");

            var model = new StudentDashboardViewModel();
            ViewBag.Title = "My Dashboard";
            ViewBag.PageTitle = "My Dashboard";

            try
            {
                model.Student = _students.GetById(studentId.Value);
                if (model.Student == null) return HttpNotFound();

                model.AttendanceSummary = _attendance.GetSummary(null, null, studentId);
                foreach (var item in model.AttendanceSummary)
                {
                    model.TotalClasses += item.TotalClasses;
                    model.PresentClasses += item.PresentCount;
                    model.AbsentClasses += item.TotalClasses - item.PresentCount;
                }

                model.Marks = _marks.GetRecords(null, null, null, studentId);
                model.RecentNotices = _notices.GetRecent(4);
            }
            catch (DataAccessException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return View(model);
        }

        public ActionResult Attendance(int? subjectId, DateTime? fromDate, DateTime? toDate)
        {
            int? studentId = CurrentStudentId();
            if (!studentId.HasValue) return RedirectToAction("AccessDenied", "Account");

            var model = new StudentAttendanceViewModel
            {
                SubjectId = subjectId,
                FromDate = fromDate,
                ToDate = toDate
            };
            ViewBag.Title = "My Attendance";
            ViewBag.PageTitle = "My Attendance";

            try
            {
                var student = _students.GetById(studentId.Value);
                if (student == null) return HttpNotFound();

                model.Subjects = SubjectOptions(student.DepartmentId);
                model.Records = _attendance.GetRecords(subjectId, fromDate, toDate, null, null, studentId);
                model.Summary = _attendance.GetSummary(subjectId, null, studentId);
            }
            catch (DataAccessException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return View(model);
        }

        public ActionResult Marks()
        {
            int? studentId = CurrentStudentId();
            if (!studentId.HasValue) return RedirectToAction("AccessDenied", "Account");

            var model = new StudentMarksViewModel();
            ViewBag.Title = "My Marks";
            ViewBag.PageTitle = "My Marks";

            try
            {
                model.Marks = _marks.GetRecords(null, null, null, studentId);
            }
            catch (DataAccessException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return View(model);
        }

        public ActionResult Notices()
        {
            int? studentId = CurrentStudentId();
            if (!studentId.HasValue) return RedirectToAction("AccessDenied", "Account");

            var model = new StudentNoticesViewModel();
            ViewBag.Title = "College Notices";
            ViewBag.PageTitle = "College Notices";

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

        private IEnumerable<SelectListItem> SubjectOptions(int departmentId)
        {
            return _subjects.GetAll(null, departmentId, null, null).Select(s => new SelectListItem
            {
                Value = s.SubjectId.ToString(),
                Text = s.SubjectCode + " - " + s.SubjectName
            });
        }

        private static int? CurrentStudentId()
        {
            var current = SessionManager.Current;
            return current != null && current.IsStudent ? current.StudentId : null;
        }
    }
}
