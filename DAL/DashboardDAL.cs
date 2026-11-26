using System.Data.SqlClient;
using CERP.Models;

namespace CERP.DAL
{
    public class DashboardDAL
    {
        public DashboardViewModel GetDashboard()
        {
            var model = new DashboardViewModel();

            try
            {
                using (var con = DbHelper.CreateConnection())
                {
                    con.Open();
                    model.TotalStudents = Count(con, "SELECT COUNT(*) FROM dbo.Students");
                    model.TotalFaculty = Count(con, "SELECT COUNT(*) FROM dbo.Faculty");
                    model.TotalSubjects = Count(con, "SELECT COUNT(*) FROM dbo.Subjects");
                    model.TotalNotices = Count(con, "SELECT COUNT(*) FROM dbo.Notices");

                    using (var cmd = new SqlCommand(@"SELECT
                            ISNULL(SUM(CASE WHEN Status = N'Present' THEN 1 ELSE 0 END), 0) AS PresentClasses,
                            ISNULL(SUM(CASE WHEN Status = N'Absent' THEN 1 ELSE 0 END), 0) AS AbsentClasses,
                            COUNT(*) AS TotalClasses
                            FROM dbo.Attendance", con))
                    using (var reader = cmd.ExecuteReader(System.Data.CommandBehavior.SingleRow))
                    {
                        if (reader.Read())
                        {
                            model.PresentClasses = reader.GetInt32(0);
                            model.AbsentClasses = reader.GetInt32(1);
                            model.TotalClasses = reader.GetInt32(2);
                        }
                    }
                }

                model.RecentNotices = new NoticeDAL().GetRecent(5);
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to load dashboard statistics. " + ex.Message, ex);
            }

            return model;
        }

        private static int Count(SqlConnection con, string sql)
        {
            using (var cmd = new SqlCommand(sql, con))
            {
                return (int)cmd.ExecuteScalar();
            }
        }
    }
}
