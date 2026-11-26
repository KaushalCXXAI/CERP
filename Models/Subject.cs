using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace CERP.Models
{
    public class Subject
    {
        public int SubjectId { get; set; }

        [Required(ErrorMessage = "Subject code is required.")]
        [StringLength(50)]
        [Display(Name = "Subject Code")]
        public string SubjectCode { get; set; }

        [Required(ErrorMessage = "Subject name is required.")]
        [StringLength(150)]
        [Display(Name = "Subject Name")]
        public string SubjectName { get; set; }

        [Required(ErrorMessage = "Department is required.")]
        public int DepartmentId { get; set; }

        [Range(1, 8, ErrorMessage = "Semester must be between 1 and 8.")]
        public int Semester { get; set; }

        [Display(Name = "Assigned Faculty")]
        public int? FacultyId { get; set; }

        public string DepartmentName { get; set; }
        public string FacultyName { get; set; }
    }

    public class SubjectFormViewModel
    {
        public Subject Subject { get; set; }
        public IEnumerable<SelectListItem> Departments { get; set; }
        public IEnumerable<SelectListItem> Faculties { get; set; }
        public IEnumerable<SelectListItem> Semesters { get; set; }
        public string PageTitle { get; set; }
        public string SubmitText { get; set; }

        public SubjectFormViewModel()
        {
            Subject = new Subject();
            Departments = new List<SelectListItem>();
            Faculties = new List<SelectListItem>();
            Semesters = new List<SelectListItem>();
        }
    }

    public class SubjectListViewModel
    {
        public List<Subject> Subjects { get; set; }
        public string Search { get; set; }
        public int? DepartmentId { get; set; }
        public int? Semester { get; set; }
        public IEnumerable<SelectListItem> Departments { get; set; }
        public IEnumerable<SelectListItem> Semesters { get; set; }
        public bool IsAdmin { get; set; }

        public SubjectListViewModel()
        {
            Subjects = new List<Subject>();
            Departments = new List<SelectListItem>();
            Semesters = new List<SelectListItem>();
        }
    }
}
