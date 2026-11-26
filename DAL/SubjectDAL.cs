using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CERP.Models;

namespace CERP.DAL
{
    public class SubjectDAL
    {
        private const string SelectSql = @"SELECT sub.SubjectId, sub.SubjectCode, sub.SubjectName, sub.DepartmentId,
                                                  d.DepartmentName, sub.Semester, sub.FacultyId, f.FacultyName
                                           FROM dbo.Subjects sub
                                           INNER JOIN dbo.Departments d ON d.DepartmentId = sub.DepartmentId
                                           LEFT JOIN dbo.Faculty f ON f.FacultyId = sub.FacultyId";

        public List<Subject> GetAll(string search, int? departmentId, int? semester, int? facultyId)
        {
            var sql = SelectSql + @" WHERE (@Search IS NULL OR sub.SubjectCode LIKE '%' + @Search + '%'
                                                       OR sub.SubjectName LIKE '%' + @Search + '%')
                                      AND (@DepartmentId IS NULL OR sub.DepartmentId = @DepartmentId)
                                      AND (@Semester IS NULL OR sub.Semester = @Semester)
                                      AND (@FacultyId IS NULL OR sub.FacultyId = @FacultyId)
                                      ORDER BY sub.Semester, sub.SubjectCode";
            var list = new List<Subject>();
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@Search", search));
                    cmd.Parameters.Add(DbHelper.P("@DepartmentId", departmentId));
                    cmd.Parameters.Add(DbHelper.P("@Semester", semester));
                    cmd.Parameters.Add(DbHelper.P("@FacultyId", facultyId));
                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read()) list.Add(Map(reader));
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to load subjects. " + ex.Message, ex);
            }
            return list;
        }

        public Subject GetById(int subjectId)
        {
            var sql = SelectSql + " WHERE sub.SubjectId = @SubjectId";
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@SubjectId", subjectId));
                    con.Open();
                    using (var reader = cmd.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        return reader.Read() ? Map(reader) : null;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to load subject details. " + ex.Message, ex);
            }
        }

        public int Insert(Subject subject)
        {
            const string sql = @"INSERT INTO dbo.Subjects
                    (SubjectCode, SubjectName, DepartmentId, Semester, FacultyId)
                    VALUES (@SubjectCode, @SubjectName, @DepartmentId, @Semester, @FacultyId);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    AddParameters(cmd, subject);
                    con.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (SqlException ex)
            {
                throw TranslateDuplicate(ex, "A subject with this code already exists.");
            }
        }

        public bool Update(Subject subject)
        {
            const string sql = @"UPDATE dbo.Subjects SET
                    SubjectCode = @SubjectCode, SubjectName = @SubjectName, DepartmentId = @DepartmentId,
                    Semester = @Semester, FacultyId = @FacultyId
                    WHERE SubjectId = @SubjectId";
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@SubjectId", subject.SubjectId));
                    AddParameters(cmd, subject);
                    con.Open();
                    return cmd.ExecuteNonQuery() == 1;
                }
            }
            catch (SqlException ex)
            {
                throw TranslateDuplicate(ex, "Another subject already uses this code.");
            }
        }

        public bool Delete(int subjectId)
        {
            const string sql = "DELETE FROM dbo.Subjects WHERE SubjectId = @SubjectId";
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@SubjectId", subjectId));
                    con.Open();
                    return cmd.ExecuteNonQuery() == 1;
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to delete subject. " + ex.Message, ex);
            }
        }

        public bool CodeExists(string subjectCode, int? excludeSubjectId)
        {
            const string sql = @"SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM dbo.Subjects WHERE SubjectCode = @Code
                    AND (@ExcludeId IS NULL OR SubjectId <> @ExcludeId)
                 ) THEN 1 ELSE 0 END";
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@Code", subjectCode));
                    cmd.Parameters.Add(DbHelper.P("@ExcludeId", excludeSubjectId));
                    con.Open();
                    return (int)cmd.ExecuteScalar() == 1;
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to check subject code. " + ex.Message, ex);
            }
        }

        private static void AddParameters(SqlCommand cmd, Subject subject)
        {
            cmd.Parameters.Add(DbHelper.P("@SubjectCode", subject.SubjectCode.Trim()));
            cmd.Parameters.Add(DbHelper.P("@SubjectName", subject.SubjectName.Trim()));
            cmd.Parameters.Add(DbHelper.P("@DepartmentId", subject.DepartmentId));
            cmd.Parameters.Add(DbHelper.P("@Semester", subject.Semester));
            cmd.Parameters.Add(DbHelper.P("@FacultyId", subject.FacultyId));
        }

        private static Subject Map(IDataReader reader)
        {
            return new Subject
            {
                SubjectId = (int)reader["SubjectId"],
                SubjectCode = reader["SubjectCode"].ToString(),
                SubjectName = reader["SubjectName"].ToString(),
                DepartmentId = (int)reader["DepartmentId"],
                DepartmentName = reader["DepartmentName"].ToString(),
                Semester = (int)reader["Semester"],
                FacultyId = reader["FacultyId"] == DBNull.Value ? (int?)null : (int)reader["FacultyId"],
                FacultyName = reader["FacultyName"] == DBNull.Value ? null : reader["FacultyName"].ToString()
            };
        }

        private static DataAccessException TranslateDuplicate(SqlException ex, string message)
        {
            if (ex.Number == 2601 || ex.Number == 2627) return new DataAccessException(message, ex);
            return new DataAccessException("Unable to save subject. " + ex.Message, ex);
        }
    }
}
