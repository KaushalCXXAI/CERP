using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CERP.Models;

namespace CERP.DAL
{
    public class AttendanceDAL
    {
        public List<AttendanceMarkItem> GetEnrolledStudents(int subjectId, DateTime date)
        {
            const string sql = @"SELECT s.StudentId, s.EnrollmentNumber, s.FullName, a.Status
                                 FROM dbo.Subjects sub
                                  INNER JOIN dbo.Students s ON s.DepartmentId = sub.DepartmentId
                                 LEFT JOIN dbo.Attendance a ON a.StudentId = s.StudentId
                                                          AND a.SubjectId = sub.SubjectId
                                                          AND a.AttendanceDate = @AttendanceDate
                                 WHERE sub.SubjectId = @SubjectId
                                 ORDER BY s.EnrollmentNumber";
            var list = new List<AttendanceMarkItem>();
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@SubjectId", subjectId));
                    cmd.Parameters.Add(DbHelper.P("@AttendanceDate", date.Date));
                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new AttendanceMarkItem
                            {
                                StudentId = (int)reader["StudentId"],
                                EnrollmentNumber = reader["EnrollmentNumber"].ToString(),
                                StudentName = reader["FullName"].ToString(),
                                IsPresent = reader["Status"] == DBNull.Value
                                    ? (bool?)null
                                    : reader["Status"].ToString() == "Present"
                            });
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to load students for attendance. " + ex.Message, ex);
            }
            return list;
        }

        public bool Save(int subjectId, DateTime date, int markedByUserId, List<AttendanceMarkItem> students, out string errorMessage)
        {
            errorMessage = null;
            SqlTransaction transaction = null;
            try
            {
                using (var con = DbHelper.CreateConnection())
                {
                    con.Open();
                    transaction = con.BeginTransaction();

                    foreach (var item in students)
                    {
                        if (!item.IsPresent.HasValue)
                        {
                            errorMessage = "Please select Present or Absent for every student.";
                            transaction.Rollback();
                            return false;
                        }

                        using (var check = new SqlCommand(
                            @"SELECT COUNT(*) FROM dbo.Attendance
                              WHERE StudentId = @StudentId AND SubjectId = @SubjectId AND AttendanceDate = @AttendanceDate",
                            con, transaction))
                        {
                            check.Parameters.Add(DbHelper.P("@StudentId", item.StudentId));
                            check.Parameters.Add(DbHelper.P("@SubjectId", subjectId));
                            check.Parameters.Add(DbHelper.P("@AttendanceDate", date.Date));
                            if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                            {
                                using (var update = new SqlCommand(
                                    @"UPDATE dbo.Attendance SET Status = @Status, MarkedByUserId = @MarkedByUserId
                                      WHERE StudentId = @StudentId AND SubjectId = @SubjectId AND AttendanceDate = @AttendanceDate",
                                    con, transaction))
                                {
                                    AddSaveParameters(update, item, subjectId, date, markedByUserId);
                                    update.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                using (var insert = new SqlCommand(
                                    @"INSERT INTO dbo.Attendance (StudentId, SubjectId, AttendanceDate, Status, MarkedByUserId)
                                      VALUES (@StudentId, @SubjectId, @AttendanceDate, @Status, @MarkedByUserId)",
                                    con, transaction))
                                {
                                    AddSaveParameters(insert, item, subjectId, date, markedByUserId);
                                    insert.ExecuteNonQuery();
                                }
                            }
                        }
                    }

                    transaction.Commit();
                    return true;
                }
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                Rollback(transaction);
                errorMessage = "Attendance for this student, subject and date already exists.";
                return false;
            }
            catch (SqlException ex)
            {
                Rollback(transaction);
                throw new DataAccessException("Unable to save attendance. " + ex.Message, ex);
            }
            catch (Exception)
            {
                Rollback(transaction);
                throw;
            }
        }

        public List<AttendanceRecord> GetRecords(int? subjectId, DateTime? fromDate, DateTime? toDate, int? facultyId, string search, int? studentId = null)
        {
            const string sql = @"SELECT a.AttendanceId, a.StudentId, s.EnrollmentNumber, s.FullName,
                                        a.SubjectId, sub.SubjectName, a.AttendanceDate, a.Status,
                                        (SELECT COUNT(*) FROM dbo.Attendance p
                                         WHERE p.StudentId = a.StudentId AND p.SubjectId = a.SubjectId
                                           AND p.Status = N'Present') AS PresentCount,
                                        (SELECT COUNT(*) FROM dbo.Attendance t
                                         WHERE t.StudentId = a.StudentId AND t.SubjectId = a.SubjectId) AS TotalClasses
                                 FROM dbo.Attendance a
                                 INNER JOIN dbo.Students s ON s.StudentId = a.StudentId
                                 INNER JOIN dbo.Subjects sub ON sub.SubjectId = a.SubjectId
                                  WHERE (@SubjectId IS NULL OR a.SubjectId = @SubjectId)
                                    AND (@FromDate IS NULL OR a.AttendanceDate >= @FromDate)
                                    AND (@ToDate IS NULL OR a.AttendanceDate <= @ToDate)
                                    AND (@FacultyId IS NULL OR sub.FacultyId = @FacultyId)
                                    AND (@StudentId IS NULL OR a.StudentId = @StudentId)
                                   AND (@Search IS NULL OR s.EnrollmentNumber LIKE '%' + @Search + '%'
                                        OR s.FullName LIKE '%' + @Search + '%')
                                 ORDER BY a.AttendanceDate DESC, s.EnrollmentNumber";
            var list = new List<AttendanceRecord>();
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@SubjectId", subjectId));
                    cmd.Parameters.Add(DbHelper.P("@FromDate", fromDate));
                    cmd.Parameters.Add(DbHelper.P("@ToDate", toDate));
                    cmd.Parameters.Add(DbHelper.P("@FacultyId", facultyId));
                    cmd.Parameters.Add(DbHelper.P("@Search", search));
                    cmd.Parameters.Add(DbHelper.P("@StudentId", studentId));
                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read()) list.Add(MapRecord(reader));
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to load attendance records. " + ex.Message, ex);
            }
            return list;
        }

        public List<AttendanceRecord> GetSummary(int? subjectId, int? facultyId, int? studentId = null)
        {
            const string sql = @"SELECT s.StudentId, s.EnrollmentNumber, s.FullName,
                                        sub.SubjectId, sub.SubjectName,
                                        SUM(CASE WHEN a.Status = N'Present' THEN 1 ELSE 0 END) AS PresentCount,
                                        COUNT(*) AS TotalClasses
                                 FROM dbo.Attendance a
                                 INNER JOIN dbo.Students s ON s.StudentId = a.StudentId
                                 INNER JOIN dbo.Subjects sub ON sub.SubjectId = a.SubjectId
                                   WHERE (@SubjectId IS NULL OR a.SubjectId = @SubjectId)
                                    AND (@FacultyId IS NULL OR sub.FacultyId = @FacultyId)
                                    AND (@StudentId IS NULL OR a.StudentId = @StudentId)
                                  GROUP BY s.StudentId, s.EnrollmentNumber, s.FullName, sub.SubjectId, sub.SubjectName
                                 ORDER BY s.EnrollmentNumber, sub.SubjectName";
            var list = new List<AttendanceRecord>();
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@SubjectId", subjectId));
                    cmd.Parameters.Add(DbHelper.P("@FacultyId", facultyId));
                    cmd.Parameters.Add(DbHelper.P("@StudentId", studentId));
                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new AttendanceRecord
                            {
                                StudentId = (int)reader["StudentId"],
                                EnrollmentNumber = reader["EnrollmentNumber"].ToString(),
                                StudentName = reader["FullName"].ToString(),
                                SubjectId = (int)reader["SubjectId"],
                                SubjectName = reader["SubjectName"].ToString(),
                                PresentCount = Convert.ToInt32(reader["PresentCount"]),
                                TotalClasses = Convert.ToInt32(reader["TotalClasses"])
                            });
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to load attendance summary. " + ex.Message, ex);
            }
            return list;
        }

        private static void AddSaveParameters(SqlCommand cmd, AttendanceMarkItem item, int subjectId, DateTime date, int markedByUserId)
        {
            cmd.Parameters.Add(DbHelper.P("@StudentId", item.StudentId));
            cmd.Parameters.Add(DbHelper.P("@SubjectId", subjectId));
            cmd.Parameters.Add(DbHelper.P("@AttendanceDate", date.Date));
            cmd.Parameters.Add(DbHelper.P("@Status", item.IsPresent.Value ? "Present" : "Absent"));
            cmd.Parameters.Add(DbHelper.P("@MarkedByUserId", markedByUserId));
        }

        private static AttendanceRecord MapRecord(IDataReader reader)
        {
            return new AttendanceRecord
            {
                AttendanceId = (int)reader["AttendanceId"],
                StudentId = (int)reader["StudentId"],
                EnrollmentNumber = reader["EnrollmentNumber"].ToString(),
                StudentName = reader["FullName"].ToString(),
                SubjectId = (int)reader["SubjectId"],
                SubjectName = reader["SubjectName"].ToString(),
                AttendanceDate = Convert.ToDateTime(reader["AttendanceDate"]),
                Status = reader["Status"].ToString(),
                PresentCount = Convert.ToInt32(reader["PresentCount"]),
                TotalClasses = Convert.ToInt32(reader["TotalClasses"])
            };
        }

        private static void Rollback(SqlTransaction transaction)
        {
            if (transaction != null)
            {
                try { transaction.Rollback(); }
                catch (Exception) { }
            }
        }
    }
}
