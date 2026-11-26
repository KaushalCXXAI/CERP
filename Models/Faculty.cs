using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace CERP.Models
{
    public class Faculty
    {
        public int FacultyId { get; set; }

        [Required(ErrorMessage = "Faculty name is required.")]
        [StringLength(100)]
        [Display(Name = "Faculty Name")]
        public string FacultyName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(150)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Enter a valid phone number.")]
        [StringLength(20)]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Department is required.")]
        public int DepartmentId { get; set; }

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

    public class FacultyFormViewModel
    {
        public Faculty Faculty { get; set; }
        public IEnumerable<SelectListItem> Departments { get; set; }
        public string PageTitle { get; set; }
        public string SubmitText { get; set; }

        public FacultyFormViewModel()
        {
            Faculty = new Faculty();
            Departments = new List<SelectListItem>();
        }
    }

    public class FacultyListViewModel
    {
        public List<Faculty> Faculty { get; set; }
        public string Search { get; set; }
        public int? DepartmentId { get; set; }
        public IEnumerable<SelectListItem> Departments { get; set; }

        public FacultyListViewModel()
        {
            Faculty = new List<Faculty>();
            Departments = new List<SelectListItem>();
        }
    }
}
