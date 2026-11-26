using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace CERP.Models
{
    public class AttendanceRecord
    {
        public int AttendanceId { get; set; }
        public int StudentId { get; set; }
        public string EnrollmentNumber { get; set; }
        public string StudentName { get; set; }
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public DateTime AttendanceDate { get; set; }
        public string Status { get; set; }
        public int PresentCount { get; set; }
        public int TotalClasses { get; set; }

        public double AttendancePercentage
        {
            get { return TotalClasses == 0 ? 0 : Math.Round(PresentCount * 100.0 / TotalClasses, 1); }
        }
    }

    public class AttendanceMarkItem
    {
        public int StudentId { get; set; }
        public string EnrollmentNumber { get; set; }
        public string StudentName { get; set; }
        public bool? IsPresent { get; set; }
    }

    public class AttendanceFormViewModel
    {
        public int? SubjectId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public List<AttendanceMarkItem> Students { get; set; }
        public IEnumerable<SelectListItem> Subjects { get; set; }
        public string SelectedSubjectName { get; set; }

        public AttendanceFormViewModel()
        {
            AttendanceDate = DateTime.Today;
            Students = new List<AttendanceMarkItem>();
            Subjects = new List<SelectListItem>();
        }
    }

    public class AttendanceListViewModel
    {
        public List<AttendanceRecord> Records { get; set; }
        public List<AttendanceRecord> Summary { get; set; }
        public IEnumerable<SelectListItem> Subjects { get; set; }
        public int? SubjectId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Search { get; set; }
        public bool IsAdmin { get; set; }

        public AttendanceListViewModel()
        {
            Records = new List<AttendanceRecord>();
            Summary = new List<AttendanceRecord>();
            Subjects = new List<SelectListItem>();
        }
    }
}
