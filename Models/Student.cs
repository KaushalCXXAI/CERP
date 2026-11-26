using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace CERP.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Enrollment number is required.")]
        [StringLength(50)]
        [Display(Name = "Enrollment Number")]
        public string EnrollmentNumber { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(150)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Enter a valid phone number.")]
        [StringLength(20)]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Department is required.")]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }

        [Range(1, 8, ErrorMessage = "Semester must be between 1 and 8.")]
        public int Semester { get; set; }

        [Required(ErrorMessage = "Admission date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Admission Date")]
        public DateTime AdmissionDate { get; set; }

        [StringLength(50)]
        [Display(Name = "Login Username")]
        public string LoginUsername { get; set; }

        [StringLength(100)]
        [DataType(DataType.Password)]
        [Display(Name = "Initial / New Password")]
        public string LoginPassword { get; set; }

        public int? UserId { get; set; }
        public string DepartmentName { get; set; }
        public bool IsActive { get; set; }
        public byte[] PasswordHash { get; set; }
        public byte[] PasswordSalt { get; set; }
    }

    public class StudentFormViewModel
    {
        public Student Student { get; set; }
        public IEnumerable<SelectListItem> Departments { get; set; }
        public IEnumerable<SelectListItem> Semesters { get; set; }
        public string PageTitle { get; set; }
        public string SubmitText { get; set; }

        public StudentFormViewModel()
        {
            Student = new Student { AdmissionDate = DateTime.Today };
            Departments = new List<SelectListItem>();
            Semesters = new List<SelectListItem>();
        }
    }

    public class StudentListViewModel
    {
        public List<Student> Students { get; set; }
        public string Search { get; set; }
        public int? DepartmentId { get; set; }
        public int? Semester { get; set; }
        public IEnumerable<SelectListItem> Departments { get; set; }
        public IEnumerable<SelectListItem> Semesters { get; set; }
        public bool IsAdmin { get; set; }
        public string PageTitle { get; set; }

        public StudentListViewModel()
        {
            Students = new List<Student>();
            Departments = new List<SelectListItem>();
            Semesters = new List<SelectListItem>();
        }
    }
}
