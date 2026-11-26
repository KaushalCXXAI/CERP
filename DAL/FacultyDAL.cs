using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CERP.Models;

namespace CERP.DAL
{
    public class FacultyDAL
    {
        private const string SelectSql = @"SELECT f.FacultyId, f.FacultyName, f.Email, f.Phone, f.DepartmentId,
                                                  d.DepartmentName, f.IsActive, u.UserId, u.Username AS LoginUsername
                                           FROM dbo.Faculty f
                                           INNER JOIN dbo.Departments d ON d.DepartmentId = f.DepartmentId
                                           LEFT JOIN dbo.Users u ON u.FacultyId = f.FacultyId";

        public List<Faculty> GetAll(string search, int? departmentId)
        {
            var sql = SelectSql + @" WHERE (@Search IS NULL OR f.FacultyName LIKE '%' + @Search + '%'
                                                       OR f.Email LIKE '%' + @Search + '%')
                                      AND (@DepartmentId IS NULL OR f.DepartmentId = @DepartmentId)
                                      ORDER BY f.FacultyName";
            var list = new List<Faculty>();
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@Search", search));
                    cmd.Parameters.Add(DbHelper.P("@DepartmentId", departmentId));
                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read()) list.Add(Map(reader));
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to load faculty records. " + ex.Message, ex);
            }
            return list;
        }

        public Faculty GetById(int facultyId)
        {
            var sql = SelectSql + " WHERE f.FacultyId = @FacultyId";
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@FacultyId", facultyId));
                    con.Open();
                    using (var reader = cmd.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        return reader.Read() ? Map(reader) : null;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to load faculty details. " + ex.Message, ex);
            }
        }

        public int Insert(Faculty faculty)
        {
            SqlTransaction transaction = null;
            try
            {
                using (var con = DbHelper.CreateConnection())
                {
                    con.Open();
                    transaction = con.BeginTransaction();

                    using (var cmd = new SqlCommand(@"INSERT INTO dbo.Faculty
                            (FacultyName, Email, Phone, DepartmentId, IsActive)
                            VALUES (@FacultyName, @Email, @Phone, @DepartmentId, 1);
                            SELECT CAST(SCOPE_IDENTITY() AS INT);", con, transaction))
                    {
                        AddFacultyParameters(cmd, faculty);
                        faculty.FacultyId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    CreateLoginIfRequested(con, transaction, faculty, faculty.FacultyId);
                    transaction.Commit();
                    return faculty.FacultyId;
                }
            }
            catch (SqlException ex)
            {
                Rollback(transaction);
                throw TranslateDuplicate(ex, "A faculty member with this email or login username already exists.");
            }
            catch (Exception)
            {
                Rollback(transaction);
                throw;
            }
        }

        public bool Update(Faculty faculty)
        {
            SqlTransaction transaction = null;
            try
            {
                using (var con = DbHelper.CreateConnection())
                {
                    con.Open();
                    transaction = con.BeginTransaction();

                    using (var cmd = new SqlCommand(@"UPDATE dbo.Faculty SET
                            FacultyName = @FacultyName, Email = @Email, Phone = @Phone,
                            DepartmentId = @DepartmentId
                            WHERE FacultyId = @FacultyId", con, transaction))
                    {
                        cmd.Parameters.Add(DbHelper.P("@FacultyId", faculty.FacultyId));
                        AddFacultyParameters(cmd, faculty);
                        cmd.ExecuteNonQuery();
                    }

                    if (faculty.UserId.HasValue)
                    {
                        using (var cmd = new SqlCommand(@"UPDATE dbo.Users SET
                                Username = @Username, FullName = @FullName, Email = @Email,
                                PasswordHash = CASE WHEN @PasswordHash IS NULL THEN PasswordHash ELSE @PasswordHash END,
                                PasswordSalt = CASE WHEN @PasswordSalt IS NULL THEN PasswordSalt ELSE @PasswordSalt END
                                WHERE UserId = @UserId", con, transaction))
                        {
                            cmd.Parameters.Add(DbHelper.P("@Username", faculty.LoginUsername));
                            cmd.Parameters.Add(DbHelper.P("@FullName", faculty.FacultyName.Trim()));
                            cmd.Parameters.Add(DbHelper.P("@Email", faculty.Email.Trim()));
                            cmd.Parameters.Add(DbHelper.Binary("@PasswordHash", faculty.PasswordHash, 32));
                            cmd.Parameters.Add(DbHelper.Binary("@PasswordSalt", faculty.PasswordSalt, 16));
                            cmd.Parameters.Add(DbHelper.P("@UserId", faculty.UserId.Value));
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else if (!string.IsNullOrWhiteSpace(faculty.LoginUsername))
                    {
                        CreateLoginIfRequested(con, transaction, faculty, faculty.FacultyId);
                    }

                    transaction.Commit();
                    return true;
                }
            }
            catch (SqlException ex)
            {
                Rollback(transaction);
                throw TranslateDuplicate(ex, "A faculty member with this email or login username already exists.");
            }
            catch (Exception)
            {
                Rollback(transaction);
                throw;
            }
        }

        public bool Delete(int facultyId)
        {
            SqlTransaction transaction = null;
            try
            {
                using (var con = DbHelper.CreateConnection())
                {
                    con.Open();
                    transaction = con.BeginTransaction();

                    using (var cmd = new SqlCommand("DELETE FROM dbo.Users WHERE FacultyId = @FacultyId", con, transaction))
                    {
                        cmd.Parameters.Add(DbHelper.P("@FacultyId", facultyId));
                        cmd.ExecuteNonQuery();
                    }

                    using (var cmd = new SqlCommand("DELETE FROM dbo.Faculty WHERE FacultyId = @FacultyId", con, transaction))
                    {
                        cmd.Parameters.Add(DbHelper.P("@FacultyId", facultyId));
                        int rows = cmd.ExecuteNonQuery();
                        transaction.Commit();
                        return rows == 1;
                    }
                }
            }
            catch (SqlException ex)
            {
                Rollback(transaction);
                throw new DataAccessException("Unable to delete faculty member. " + ex.Message, ex);
            }
            catch (Exception)
            {
                Rollback(transaction);
                throw;
            }
        }

        public bool EmailExists(string email, int? excludeFacultyId)
        {
            const string sql = @"SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM dbo.Faculty WHERE Email = @Email
                    AND (@ExcludeId IS NULL OR FacultyId <> @ExcludeId)
                 ) THEN 1 ELSE 0 END";
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@Email", email));
                    cmd.Parameters.Add(DbHelper.P("@ExcludeId", excludeFacultyId));
                    con.Open();
                    return (int)cmd.ExecuteScalar() == 1;
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to check faculty email. " + ex.Message, ex);
            }
        }

        private static void CreateLoginIfRequested(SqlConnection con, SqlTransaction transaction, Faculty faculty, int facultyId)
        {
            if (string.IsNullOrWhiteSpace(faculty.LoginUsername) || faculty.PasswordHash == null || faculty.PasswordSalt == null)
                return;

            using (var cmd = new SqlCommand(@"INSERT INTO dbo.Users
                    (Username, PasswordHash, PasswordSalt, FullName, Role, Email, FacultyId, IsActive)
                    VALUES (@Username, @PasswordHash, @PasswordSalt, @FullName, N'Faculty', @Email, @FacultyId, 1)", con, transaction))
            {
                cmd.Parameters.Add(DbHelper.P("@Username", faculty.LoginUsername.Trim()));
                cmd.Parameters.Add(DbHelper.Binary("@PasswordHash", faculty.PasswordHash, 32));
                cmd.Parameters.Add(DbHelper.Binary("@PasswordSalt", faculty.PasswordSalt, 16));
                cmd.Parameters.Add(DbHelper.P("@FullName", faculty.FacultyName.Trim()));
                cmd.Parameters.Add(DbHelper.P("@Email", faculty.Email.Trim()));
                cmd.Parameters.Add(DbHelper.P("@FacultyId", facultyId));
                cmd.ExecuteNonQuery();
            }
        }

        private static void AddFacultyParameters(SqlCommand cmd, Faculty faculty)
        {
            cmd.Parameters.Add(DbHelper.P("@FacultyName", faculty.FacultyName.Trim()));
            cmd.Parameters.Add(DbHelper.P("@Email", faculty.Email.Trim()));
            cmd.Parameters.Add(DbHelper.P("@Phone", faculty.Phone.Trim()));
            cmd.Parameters.Add(DbHelper.P("@DepartmentId", faculty.DepartmentId));
        }

        private static Faculty Map(IDataReader reader)
        {
            return new Faculty
            {
                FacultyId = (int)reader["FacultyId"],
                FacultyName = reader["FacultyName"].ToString(),
                Email = reader["Email"].ToString(),
                Phone = reader["Phone"].ToString(),
                DepartmentId = (int)reader["DepartmentId"],
                DepartmentName = reader["DepartmentName"].ToString(),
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
            return new DataAccessException("Unable to save faculty member. " + ex.Message, ex);
        }
    }
}
