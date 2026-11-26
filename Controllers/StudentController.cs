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
    public class StudentController : Controller
    {
        private readonly StudentDAL _students = new StudentDAL();
        private readonly DepartmentDAL _departments = new DepartmentDAL();
        private readonly UserDAL _users = new UserDAL();

        [ErpAuthorize(Roles = "Admin")]
        public ActionResult Index(string search, int? departmentId, int? semester)
        {
            var model = new StudentListViewModel
            {
                Search = string.IsNullOrWhiteSpace(search) ? null : search.Trim(),
                DepartmentId = departmentId,
                Semester = semester,
                Departments = DepartmentOptions(),
                Semesters = LookupHelper.SemesterOptions(),
                IsAdmin = true,
                PageTitle = "Students"
            };

            try
            {
                model.Students = _students.GetAll(model.Search, departmentId, semester, null);
            }
            catch (DataAccessException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return View(model);
        }

        [ErpAuthorize(Roles = "Faculty")]
        public ActionResult AssignedStudents(string search)
        {
            var current = SessionManager.Current;
            var model = new StudentListViewModel
            {
                Search = string.IsNullOrWhiteSpace(search) ? null : search.Trim(),
                Departments = DepartmentOptions(),
                Semesters = LookupHelper.SemesterOptions(),
                IsAdmin = false,
                PageTitle = "My Students"
            };

            try
            {
                model.Students = _students.GetAll(model.Search, null, null, current.FacultyId);
            }
            catch (DataAccessException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return View("Index", model);
        }

        [ErpAuthorize(Roles = "Admin,Faculty")]
        public ActionResult Details(int id)
        {
            try
            {
                var student = _students.GetById(id);
                if (student == null) return HttpNotFound();

                var current = SessionManager.Current;
                if (current.IsFaculty && !_students.IsAssignedToFaculty(id, current.FacultyId.Value))
                {
                    return RedirectToAction("AccessDenied", "Account");
                }

                return View(student);
            }
            catch (DataAccessException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(currentIndexAction());
            }
        }

        [ErpAuthorize(Roles = "Admin")]
        public ActionResult Create()
        {
            return View("Form", PrepareForm(new StudentFormViewModel(), "Add Student", "Save Student"));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ErpAuthorize(Roles = "Admin")]
        public ActionResult Create(StudentFormViewModel model)
        {
            Validate(model, null);
            ValidateLogin(model, null);

            if (!ModelState.IsValid) return View("Form", PrepareForm(model, "Add Student", "Save Student"));

            try
            {
                _students.Insert(model.Student);
                TempData["Success"] = "Student added successfully.";
                return RedirectToAction("Index");
            }
            catch (DataAccessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("Form", PrepareForm(model, "Add Student", "Save Student"));
            }
        }

        [ErpAuthorize(Roles = "Admin")]
        public ActionResult Edit(int id)
        {
            try
            {
                var student = _students.GetById(id);
                if (student == null) return HttpNotFound();

                var model = new StudentFormViewModel { Student = student };
                return View("Form", PrepareForm(model, "Edit Student", "Update Student"));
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
        public ActionResult Edit(int id, StudentFormViewModel model)
        {
            if (model.Student == null) return HttpNotFound();

            Student existing;
            try
            {
                existing = _students.GetById(id);
                if (existing == null) return HttpNotFound();
            }
            catch (DataAccessException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index");
            }

            model.Student.StudentId = id;
            model.Student.UserId = existing.UserId;

            Validate(model, id);
            ValidateLogin(model, existing);

            if (!ModelState.IsValid) return View("Form", PrepareForm(model, "Edit Student", "Update Student"));

            try
            {
                if (!_students.Update(model.Student)) return HttpNotFound();
                TempData["Success"] = "Student updated successfully.";
                return RedirectToAction("Index");
            }
            catch (DataAccessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("Form", PrepareForm(model, "Edit Student", "Update Student"));
            }
        }

        [ErpAuthorize(Roles = "Admin")]
        public ActionResult Delete(int id)
        {
            try
            {
                var student = _students.GetById(id);
                if (student == null) return HttpNotFound();
                return View(student);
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
                if (!_students.Delete(id)) return HttpNotFound();
                TempData["Success"] = "Student deleted successfully.";
            }
            catch (DataAccessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Index");
        }

        private void Validate(StudentFormViewModel model, int? excludeStudentId)
        {
            if (model.Student == null) return;

            var student = model.Student;
            student.EnrollmentNumber = student.EnrollmentNumber == null ? null : student.EnrollmentNumber.Trim();
            student.Email = student.Email == null ? null : student.Email.Trim();

            if (!string.IsNullOrWhiteSpace(student.EnrollmentNumber) &&
                _students.EnrollmentExists(student.EnrollmentNumber, excludeStudentId))
            {
                ModelState.AddModelError("Student.EnrollmentNumber", "This enrollment number is already in use.");
            }

            if (!string.IsNullOrWhiteSpace(student.Email) &&
                _students.EmailExists(student.Email, excludeStudentId))
            {
                ModelState.AddModelError("Student.Email", "This email address is already in use.");
            }

            if (student.AdmissionDate > DateTime.Today)
            {
                ModelState.AddModelError("Student.AdmissionDate", "Admission date cannot be in the future.");
            }
        }

        private void ValidateLogin(StudentFormViewModel model, Student existing)
        {
            var student = model.Student;
            if (student == null) return;

            bool hasUsername = !string.IsNullOrWhiteSpace(student.LoginUsername);
            bool hasPassword = !string.IsNullOrWhiteSpace(student.LoginPassword);

            if (existing == null)
            {
                if (!hasUsername && !hasPassword) return;

                if (!hasUsername || !hasPassword)
                {
                    ModelState.AddModelError("Student.LoginUsername",
                        "Enter both a login username and an initial password, or leave both blank.");
                    return;
                }
            }
            else
            {
                student.LoginUsername = hasUsername ? student.LoginUsername.Trim() : existing.LoginUsername;

                if (!hasUsername && !existing.UserId.HasValue && hasPassword)
                {
                    ModelState.AddModelError("Student.LoginUsername", "Enter a login username for this student.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(student.LoginUsername) && !hasPassword) return;

                if (!string.Equals(student.LoginUsername, existing.LoginUsername, StringComparison.OrdinalIgnoreCase) &&
                    _users.UsernameExists(student.LoginUsername, existing.UserId))
                {
                    ModelState.AddModelError("Student.LoginUsername", "This login username is already in use.");
                    return;
                }

                if (!hasPassword && !existing.UserId.HasValue)
                {
                    ModelState.AddModelError("Student.LoginPassword", "Enter a password for the new student login.");
                    return;
                }
            }

            student.LoginUsername = student.LoginUsername.Trim();

            if (existing == null && _users.UsernameExists(student.LoginUsername, null))
            {
                ModelState.AddModelError("Student.LoginUsername", "This login username is already in use.");
                return;
            }

            if (!hasPassword)
            {
                student.PasswordHash = null;
                student.PasswordSalt = null;
                return;
            }

            if (student.LoginPassword.Trim().Length < 8)
            {
                ModelState.AddModelError("Student.LoginPassword", "Password must be at least 8 characters.");
                return;
            }

            byte[] hash;
            byte[] salt;
            PasswordHasher.CreateHash(student.LoginPassword, out hash, out salt);
            student.PasswordHash = hash;
            student.PasswordSalt = salt;
        }

        private StudentFormViewModel PrepareForm(StudentFormViewModel model, string title, string submitText)
        {
            model.Departments = DepartmentOptions();
            model.Semesters = LookupHelper.SemesterOptions();
            model.PageTitle = title;
            model.SubmitText = submitText;
            return model;
        }

        private IEnumerable<SelectListItem> DepartmentOptions()
        {
            return _departments.GetAll().Select(d => new SelectListItem
            {
                Value = d.DepartmentId.ToString(),
                Text = d.DepartmentName
            });
        }

        private string currentIndexAction()
        {
            return SessionManager.Current != null && SessionManager.Current.IsFaculty
                ? "AssignedStudents"
                : "Index";
        }
    }
}
