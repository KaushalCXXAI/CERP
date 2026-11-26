using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CERP.Models;

namespace CERP.DAL
{
    public class StudentDAL
    {
        private const string SelectSql = @"SELECT s.StudentId, s.EnrollmentNumber, s.FullName, s.Email, s.Phone,
                                                   s.DepartmentId, d.DepartmentName, s.Semester,
                                                   s.AdmissionDate, s.IsActive, u.UserId,
                                                   u.Username AS LoginUsername
                                            FROM dbo.Students s
                                            INNER JOIN dbo.Departments d ON d.DepartmentId = s.DepartmentId
                                            LEFT JOIN dbo.Users u ON u.StudentId = s.StudentId";

        public List<Student> GetAll(string search, int? departmentId, int? semester, int? assignedFacultyId)
        {
            var sql = SelectSql + @" WHERE (@Search IS NULL OR s.EnrollmentNumber LIKE '%' + @Search + '%'
                                                        OR s.FullName LIKE '%' + @Search + '%')
                                       AND (@DepartmentId IS NULL OR s.DepartmentId = @DepartmentId)
                                       AND (@Semester IS NULL OR s.Semester = @Semester)
                                        AND (@AssignedFacultyId IS NULL OR EXISTS (
                                            SELECT 1 FROM dbo.Subjects sub
                                            WHERE sub.FacultyId = @AssignedFacultyId
                                              AND sub.DepartmentId = s.DepartmentId))
                                       ORDER BY s.Semester, s.EnrollmentNumber";

            var list = new List<Student>();
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@Search", search));
                    cmd.Parameters.Add(DbHelper.P("@DepartmentId", departmentId));
                    cmd.Parameters.Add(DbHelper.P("@Semester", semester));
                    cmd.Parameters.Add(DbHelper.P("@AssignedFacultyId", assignedFacultyId));
                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read()) list.Add(Map(reader));
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to load students. " + ex.Message, ex);
            }
            return list;
        }

        public Student GetById(int studentId)
        {
            var sql = SelectSql + " WHERE s.StudentId = @StudentId";
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@StudentId", studentId));
                    con.Open();
                    using (var reader = cmd.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        return reader.Read() ? Map(reader) : null;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to load student details. " + ex.Message, ex);
            }
        }

        public List<Student> GetBySubjectId(int subjectId)
        {
            var sql = SelectSql + @" WHERE EXISTS (
                                           SELECT 1 FROM dbo.Subjects sub
                                           WHERE sub.SubjectId = @SubjectId
                                             AND sub.DepartmentId = s.DepartmentId)
                                        ORDER BY s.EnrollmentNumber";
            var list = new List<Student>();
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@SubjectId", subjectId));
                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read()) list.Add(Map(reader));
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to load students for the selected subject. " + ex.Message, ex);
            }
            return list;
        }

        public bool IsEnrolledInSubject(int studentId, int subjectId)
        {
            const string sql = @"SELECT CASE WHEN EXISTS (
                                        SELECT 1
                                        FROM dbo.Subjects sub
                                        INNER JOIN dbo.Students s ON s.DepartmentId = sub.DepartmentId
                                        WHERE s.StudentId = @StudentId AND sub.SubjectId = @SubjectId
                                     ) THEN 1 ELSE 0 END";
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@StudentId", studentId));
                    cmd.Parameters.Add(DbHelper.P("@SubjectId", subjectId));
                    con.Open();
                    return (int)cmd.ExecuteScalar() == 1;
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to verify student enrollment. " + ex.Message, ex);
            }
        }

        public int Insert(Student student)
        {
            SqlTransaction transaction = null;
            try
            {
                using (var con = DbHelper.CreateConnection())
                {
                    con.Open();
                    transaction = con.BeginTransaction();

                    int studentId;
                    using (var cmd = new SqlCommand(@"INSERT INTO dbo.Students
                             (EnrollmentNumber, FullName, Email, Phone, DepartmentId, Semester, AdmissionDate, IsActive)
                             VALUES (@EnrollmentNumber, @FullName, @Email, @Phone, @DepartmentId, @Semester, @AdmissionDate, 1);
                             SELECT CAST(SCOPE_IDENTITY() AS INT);", con, transaction))
                    {
                        AddStudentParameters(cmd, student);
                        studentId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    CreateLoginIfRequested(con, transaction, student, studentId);
                    transaction.Commit();
                    return studentId;
                }
            }
            catch (SqlException ex)
            {
                Rollback(transaction);
                throw TranslateDuplicate(ex, "A student with this enrollment number, email or login username already exists.");
            }
            catch (Exception)
            {
                Rollback(transaction);
                throw;
            }
        }

        public bool Update(Student student)
        {
            SqlTransaction transaction = null;
            try
            {
                using (var con = DbHelper.CreateConnection())
                {
                    con.Open();
                    transaction = con.BeginTransaction();

                    int rows;
                    using (var cmd = new SqlCommand(@"UPDATE dbo.Students SET
                             EnrollmentNumber = @EnrollmentNumber, FullName = @FullName, Email = @Email,
                             Phone = @Phone, DepartmentId = @DepartmentId, Semester = @Semester,
                             AdmissionDate = @AdmissionDate
                             WHERE StudentId = @StudentId", con, transaction))
                    {
                        cmd.Parameters.Add(DbHelper.P("@StudentId", student.StudentId));
                        AddStudentParameters(cmd, student);
                        rows = cmd.ExecuteNonQuery();
                    }

                    if (rows == 1 && student.UserId.HasValue)
                    {
                        using (var cmd = new SqlCommand(@"UPDATE dbo.Users SET
                                 Username = @Username, FullName = @FullName, Email = @Email,
                                 PasswordHash = CASE WHEN @PasswordHash IS NULL THEN PasswordHash ELSE @PasswordHash END,
                                 PasswordSalt = CASE WHEN @PasswordSalt IS NULL THEN PasswordSalt ELSE @PasswordSalt END
                                 WHERE UserId = @UserId", con, transaction))
                        {
                            cmd.Parameters.Add(DbHelper.P("@Username", student.LoginUsername));
                            cmd.Parameters.Add(DbHelper.P("@FullName", student.FullName.Trim()));
                            cmd.Parameters.Add(DbHelper.P("@Email", student.Email.Trim()));
                            cmd.Parameters.Add(DbHelper.Binary("@PasswordHash", student.PasswordHash, 32));
                            cmd.Parameters.Add(DbHelper.Binary("@PasswordSalt", student.PasswordSalt, 16));
                            cmd.Parameters.Add(DbHelper.P("@UserId", student.UserId.Value));
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else if (rows == 1 && !string.IsNullOrWhiteSpace(student.LoginUsername))
                    {
                        CreateLoginIfRequested(con, transaction, student, student.StudentId);
                    }

                    transaction.Commit();
                    return rows == 1;
                }
            }
            catch (SqlException ex)
            {
                Rollback(transaction);
                throw TranslateDuplicate(ex, "A student with this enrollment number, email or login username already exists.");
            }
            catch (Exception)
            {
                Rollback(transaction);
                throw;
            }
        }

        public bool Delete(int studentId)
        {
            SqlTransaction transaction = null;
            try
            {
                using (var con = DbHelper.CreateConnection())
                {
                    con.Open();
                    transaction = con.BeginTransaction();

                    using (var cmd = new SqlCommand("DELETE FROM dbo.Users WHERE StudentId = @StudentId", con, transaction))
                    {
                        cmd.Parameters.Add(DbHelper.P("@StudentId", studentId));
                        cmd.ExecuteNonQuery();
                    }

                    using (var cmd = new SqlCommand("DELETE FROM dbo.Students WHERE StudentId = @StudentId", con, transaction))
                    {
                        cmd.Parameters.Add(DbHelper.P("@StudentId", studentId));
                        int rows = cmd.ExecuteNonQuery();
                        transaction.Commit();
                        return rows == 1;
                    }
                }
            }
            catch (SqlException ex)
            {
                Rollback(transaction);
                throw new DataAccessException("Unable to delete student. " + ex.Message, ex);
            }
            catch (Exception)
            {
                Rollback(transaction);
                throw;
            }
        }

        public bool IsAssignedToFaculty(int studentId, int facultyId)
        {
            const string sql = @"SELECT CASE WHEN EXISTS (
                      SELECT 1 FROM dbo.Subjects sub
                      INNER JOIN dbo.Students s ON s.DepartmentId = sub.DepartmentId
                      WHERE s.StudentId = @StudentId AND sub.FacultyId = @FacultyId
                  ) THEN 1 ELSE 0 END";
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@StudentId", studentId));
                    cmd.Parameters.Add(DbHelper.P("@FacultyId", facultyId));
                    con.Open();
                    return (int)cmd.ExecuteScalar() == 1;
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to verify student access. " + ex.Message, ex);
            }
        }

        public bool EnrollmentExists(string enrollmentNumber, int? excludeStudentId)
        {
            return Exists("EnrollmentNumber", enrollmentNumber, excludeStudentId);
        }

        public bool EmailExists(string email, int? excludeStudentId)
        {
            return Exists("Email", email, excludeStudentId);
        }

        private bool Exists(string column, string value, int? excludeStudentId)
        {
            var sql = string.Format(@"SELECT CASE WHEN EXISTS (
                     SELECT 1 FROM dbo.Students WHERE {0} = @Value
                     AND (@ExcludeId IS NULL OR StudentId <> @ExcludeId)
                  ) THEN 1 ELSE 0 END", column);
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@Value", value));
                    cmd.Parameters.Add(DbHelper.P("@ExcludeId", excludeStudentId));
                    con.Open();
                    return (int)cmd.ExecuteScalar() == 1;
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to check student details. " + ex.Message, ex);
            }
        }

        private static void CreateLoginIfRequested(SqlConnection con, SqlTransaction transaction, Student student, int studentId)
        {
            if (string.IsNullOrWhiteSpace(student.LoginUsername) || student.PasswordHash == null || student.PasswordSalt == null)
                return;

            using (var cmd = new SqlCommand(@"INSERT INTO dbo.Users
                     (Username, PasswordHash, PasswordSalt, FullName, Role, Email, StudentId, IsActive)
                     VALUES (@Username, @PasswordHash, @PasswordSalt, @FullName, N'Student', @Email, @StudentId, 1)", con, transaction))
            {
                cmd.Parameters.Add(DbHelper.P("@Username", student.LoginUsername.Trim()));
                cmd.Parameters.Add(DbHelper.Binary("@PasswordHash", student.PasswordHash, 32));
                cmd.Parameters.Add(DbHelper.Binary("@PasswordSalt", student.PasswordSalt, 16));
                cmd.Parameters.Add(DbHelper.P("@FullName", student.FullName.Trim()));
                cmd.Parameters.Add(DbHelper.P("@Email", student.Email.Trim()));
                cmd.Parameters.Add(DbHelper.P("@StudentId", studentId));
                cmd.ExecuteNonQuery();
            }
        }

        private static void AddStudentParameters(SqlCommand cmd, Student student)
        {
            cmd.Parameters.Add(DbHelper.P("@EnrollmentNumber", student.EnrollmentNumber.Trim()));
            cmd.Parameters.Add(DbHelper.P("@FullName", student.FullName.Trim()));
            cmd.Parameters.Add(DbHelper.P("@Email", student.Email.Trim()));
            cmd.Parameters.Add(DbHelper.P("@Phone", student.Phone.Trim()));
            cmd.Parameters.Add(DbHelper.P("@DepartmentId", student.DepartmentId));
            cmd.Parameters.Add(DbHelper.P("@Semester", student.Semester));
            cmd.Parameters.Add(DbHelper.P("@AdmissionDate", student.AdmissionDate.Date));
        }

        private static Student Map(IDataReader reader)
        {
            return new Student
            {
                StudentId = (int)reader["StudentId"],
                EnrollmentNumber = reader["EnrollmentNumber"].ToString(),
                FullName = reader["FullName"].ToString(),
                Email = reader["Email"].ToString(),
                Phone = reader["Phone"].ToString(),
                DepartmentId = (int)reader["DepartmentId"],
                DepartmentName = reader["DepartmentName"].ToString(),
                Semester = (int)reader["Semester"],
                AdmissionDate = Convert.ToDateTime(reader["AdmissionDate"]),
                IsActive = (bool)reader["IsActive"],
                UserId = reader["UserId"] == DBNull.Value ? (int?)null : (int)reader["UserId"],
                LoginUsername = reader["LoginUsername"] == DBNull.Value ? null : reader["LoginUsername"].ToString()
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

        private static DataAccessException TranslateDuplicate(SqlException ex, string message)
        {
            if (ex.Number == 2601 || ex.Number == 2627) return new DataAccessException(message, ex);
            return new DataAccessException("Unable to save student. " + ex.Message, ex);
        }
    }
}
