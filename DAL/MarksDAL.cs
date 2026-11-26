using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CERP.Models;

namespace CERP.DAL
{
    public class MarksDAL
    {
        private const string SelectSql = @"SELECT m.MarkId, m.StudentId, s.EnrollmentNumber, s.FullName,
                                                  m.SubjectId, sub.SubjectCode, sub.SubjectName,
                                                  m.MaximumMarks, m.ObtainedMarks
                                           FROM dbo.Marks m
                                           INNER JOIN dbo.Students s ON s.StudentId = m.StudentId
                                           INNER JOIN dbo.Subjects sub ON sub.SubjectId = m.SubjectId";

        public List<Mark> GetRecords(int? subjectId, int? facultyId, string search, int? studentId = null)
        {
            var sql = SelectSql + @" WHERE (@SubjectId IS NULL OR m.SubjectId = @SubjectId)
                                       AND (@FacultyId IS NULL OR sub.FacultyId = @FacultyId)
                                       AND (@StudentId IS NULL OR m.StudentId = @StudentId)
                                       AND (@Search IS NULL OR s.EnrollmentNumber LIKE '%' + @Search + '%'
                                                         OR s.FullName LIKE '%' + @Search + '%')
                                      ORDER BY sub.SubjectCode, s.EnrollmentNumber";
            var list = new List<Mark>();
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@SubjectId", subjectId));
                    cmd.Parameters.Add(DbHelper.P("@FacultyId", facultyId));
                    cmd.Parameters.Add(DbHelper.P("@Search", search));
                    cmd.Parameters.Add(DbHelper.P("@StudentId", studentId));
                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read()) list.Add(Map(reader));
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to load marks. " + ex.Message, ex);
            }
            return list;
        }

        public Mark GetById(int markId)
        {
            var sql = SelectSql + " WHERE m.MarkId = @MarkId";
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@MarkId", markId));
                    con.Open();
                    using (var reader = cmd.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        return reader.Read() ? Map(reader) : null;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to load mark details. " + ex.Message, ex);
            }
        }

        public int Insert(Mark mark, int userId)
        {
            const string sql = @"INSERT INTO dbo.Marks
                    (StudentId, SubjectId, MaximumMarks, ObtainedMarks, UpdatedByUserId)
                    VALUES (@StudentId, @SubjectId, @MaximumMarks, @ObtainedMarks, @UserId);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    AddParameters(cmd, mark);
                    cmd.Parameters.Add(DbHelper.P("@UserId", userId));
                    con.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (SqlException ex)
            {
                throw TranslateDuplicate(ex, "Marks for this student and subject already exist. Use Edit instead.");
            }
        }

        public bool Update(Mark mark, int userId)
        {
            const string sql = @"UPDATE dbo.Marks SET MaximumMarks = @MaximumMarks,
                    ObtainedMarks = @ObtainedMarks, UpdatedByUserId = @UserId, UpdatedOn = SYSUTCDATETIME()
                    WHERE MarkId = @MarkId";
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@MarkId", mark.MarkId));
                    AddParameters(cmd, mark);
                    cmd.Parameters.Add(DbHelper.P("@UserId", userId));
                    con.Open();
                    return cmd.ExecuteNonQuery() == 1;
                }
            }
            catch (SqlException ex)
            {
                throw TranslateDuplicate(ex, "Another marks record already exists for this student and subject.");
            }
        }

        public bool StudentSubjectExists(int studentId, int subjectId, int? excludeMarkId)
        {
            const string sql = @"SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM dbo.Marks WHERE StudentId = @StudentId AND SubjectId = @SubjectId
                    AND (@ExcludeId IS NULL OR MarkId <> @ExcludeId)
                 ) THEN 1 ELSE 0 END";
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@StudentId", studentId));
                    cmd.Parameters.Add(DbHelper.P("@SubjectId", subjectId));
                    cmd.Parameters.Add(DbHelper.P("@ExcludeId", excludeMarkId));
                    con.Open();
                    return (int)cmd.ExecuteScalar() == 1;
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to check marks record. " + ex.Message, ex);
            }
        }

        public bool IsMarkAllowedForFaculty(int markId, int facultyId)
        {
            const string sql = @"SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM dbo.Marks m
                    INNER JOIN dbo.Subjects sub ON sub.SubjectId = m.SubjectId
                    WHERE m.MarkId = @MarkId AND sub.FacultyId = @FacultyId
                 ) THEN 1 ELSE 0 END";
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@MarkId", markId));
                    cmd.Parameters.Add(DbHelper.P("@FacultyId", facultyId));
                    con.Open();
                    return (int)cmd.ExecuteScalar() == 1;
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to verify marks access. " + ex.Message, ex);
            }
        }

        private static void AddParameters(SqlCommand cmd, Mark mark)
        {
            cmd.Parameters.Add(DbHelper.P("@StudentId", mark.StudentId));
            cmd.Parameters.Add(DbHelper.P("@SubjectId", mark.SubjectId));
            cmd.Parameters.Add(DbHelper.P("@MaximumMarks", mark.MaximumMarks));
            cmd.Parameters.Add(DbHelper.P("@ObtainedMarks", mark.ObtainedMarks));
        }

        private static Mark Map(IDataReader reader)
        {
            return new Mark
            {
                MarkId = (int)reader["MarkId"],
                StudentId = (int)reader["StudentId"],
                EnrollmentNumber = reader["EnrollmentNumber"].ToString(),
                StudentName = reader["FullName"].ToString(),
                SubjectId = (int)reader["SubjectId"],
                SubjectCode = reader["SubjectCode"].ToString(),
                SubjectName = reader["SubjectName"].ToString(),
                MaximumMarks = Convert.ToDecimal(reader["MaximumMarks"]),
                ObtainedMarks = Convert.ToDecimal(reader["ObtainedMarks"])
            };
        }

        private static DataAccessException TranslateDuplicate(SqlException ex, string message)
        {
            if (ex.Number == 2601 || ex.Number == 2627) return new DataAccessException(message, ex);
            return new DataAccessException("Unable to save marks. " + ex.Message, ex);
        }
    }
}
