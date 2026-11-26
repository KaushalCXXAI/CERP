using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace CERP.Models
{
    public class StudentDashboardViewModel
    {
        public Student Student { get; set; }
        public List<AttendanceRecord> AttendanceSummary { get; set; }
        public List<Mark> Marks { get; set; }
        public List<Notice> RecentNotices { get; set; }
        public int TotalClasses { get; set; }
        public int PresentClasses { get; set; }
        public int AbsentClasses { get; set; }

        public double AttendancePercentage
        {
            get { return TotalClasses == 0 ? 0 : Math.Round(PresentClasses * 100.0 / TotalClasses, 1); }
        }

        public double AverageMarksPercentage
        {
            get
            {
                if (Marks == null || Marks.Count == 0) return 0;
                double total = 0;
                foreach (var mark in Marks) total += mark.Percentage;
                return Math.Round(total / Marks.Count, 1);
            }
        }

        public StudentDashboardViewModel()
        {
            Student = new Student();
            AttendanceSummary = new List<AttendanceRecord>();
            Marks = new List<Mark>();
            RecentNotices = new List<Notice>();
        }
    }

    public class StudentAttendanceViewModel
    {
        public List<AttendanceRecord> Records { get; set; }
        public List<AttendanceRecord> Summary { get; set; }
        public IEnumerable<SelectListItem> Subjects { get; set; }
        public int? SubjectId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public StudentAttendanceViewModel()
        {
            Records = new List<AttendanceRecord>();
            Summary = new List<AttendanceRecord>();
            Subjects = new List<SelectListItem>();
        }
    }

    public class StudentMarksViewModel
    {
        public List<Mark> Marks { get; set; }

        public StudentMarksViewModel()
        {
            Marks = new List<Mark>();
        }
    }

    public class StudentNoticesViewModel
    {
        public List<Notice> Notices { get; set; }

        public StudentNoticesViewModel()
        {
            Notices = new List<Notice>();
        }
    }
}
