using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace CERP.Models
{
    public class Mark
    {
        public int MarkId { get; set; }

        [Required(ErrorMessage = "Student is required.")]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Subject is required.")]
        public int SubjectId { get; set; }

        [Required(ErrorMessage = "Maximum marks are required.")]
        [Range(typeof(decimal), "0.01", "10000", ErrorMessage = "Maximum marks must be greater than zero.")]
        [Display(Name = "Maximum Marks")]
        public decimal MaximumMarks { get; set; }

        [Required(ErrorMessage = "Obtained marks are required.")]
        [Range(typeof(decimal), "0", "10000", ErrorMessage = "Obtained marks cannot be negative.")]
        [Display(Name = "Obtained Marks")]
        public decimal ObtainedMarks { get; set; }

        public string StudentName { get; set; }
        public string EnrollmentNumber { get; set; }
        public string SubjectName { get; set; }
        public string SubjectCode { get; set; }

        public double Percentage
        {
            get { return MaximumMarks <= 0 ? 0 : Math.Round((double)ObtainedMarks * 100.0 / (double)MaximumMarks, 1); }
        }
    }

    public class MarkFormViewModel
    {
        public Mark Mark { get; set; }
        public IEnumerable<SelectListItem> Students { get; set; }
        public IEnumerable<SelectListItem> Subjects { get; set; }
        public string PageTitle { get; set; }
        public string SubmitText { get; set; }

        public MarkFormViewModel()
        {
            Mark = new Mark();
            Students = new List<SelectListItem>();
            Subjects = new List<SelectListItem>();
        }
    }

    public class MarkListViewModel
    {
        public List<Mark> Marks { get; set; }
        public IEnumerable<SelectListItem> Subjects { get; set; }
        public int? SubjectId { get; set; }
        public string Search { get; set; }
        public bool IsAdmin { get; set; }

        public MarkListViewModel()
        {
            Marks = new List<Mark>();
            Subjects = new List<SelectListItem>();
        }
    }
}
