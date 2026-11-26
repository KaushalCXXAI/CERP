using System.Collections.Generic;

namespace CERP.Models
{
    public class DashboardViewModel
    {
        public int TotalStudents { get; set; }
        public int TotalFaculty { get; set; }
        public int TotalSubjects { get; set; }
        public int TotalNotices { get; set; }
        public int PresentClasses { get; set; }
        public int AbsentClasses { get; set; }
        public int TotalClasses { get; set; }

        public double AttendancePercentage
        {
            get { return TotalClasses == 0 ? 0 : System.Math.Round(PresentClasses * 100.0 / TotalClasses, 1); }
        }

        public List<Notice> RecentNotices { get; set; }

        public DashboardViewModel()
        {
            RecentNotices = new List<Notice>();
        }
    }
}
