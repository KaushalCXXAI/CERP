using System.Data.SqlClient;

namespace CERP.DAL
{
    public class UserAccount
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public byte[] PasswordHash { get; set; }
        public byte[] PasswordSalt { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public string Email { get; set; }
        public int? FacultyId { get; set; }
        public int? StudentId { get; set; }
        public bool IsActive { get; set; }
    }

    public class UserDAL
    {
        public UserAccount GetByUsername(string username)
        {
            const string sql = @"SELECT UserId, Username, PasswordHash, PasswordSalt, FullName,
                                         Role, Email, FacultyId, StudentId, IsActive
                                  FROM dbo.Users WHERE Username = @Username";

            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@Username", username));
                    con.Open();
                    using (var reader = cmd.ExecuteReader(System.Data.CommandBehavior.SingleRow))
                    {
                        if (!reader.Read()) return null;

                        return new UserAccount
                        {
                            UserId = (int)reader["UserId"],
                            Username = reader["Username"].ToString(),
                            PasswordHash = (byte[])reader["PasswordHash"],
                            PasswordSalt = (byte[])reader["PasswordSalt"],
                            FullName = reader["FullName"].ToString(),
                            Role = reader["Role"].ToString(),
                            Email = reader["Email"] == System.DBNull.Value ? null : reader["Email"].ToString(),
                            FacultyId = reader["FacultyId"] == System.DBNull.Value ? (int?)null : (int)reader["FacultyId"],
                            StudentId = reader["StudentId"] == System.DBNull.Value ? (int?)null : (int)reader["StudentId"],
                            IsActive = (bool)reader["IsActive"]
                        };
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to verify user account. " + ex.Message, ex);
            }
        }

        public bool UsernameExists(string username, int? excludeUserId)
        {
            const string sql = @"SELECT CASE WHEN EXISTS (
                                    SELECT 1 FROM dbo.Users
                                    WHERE Username = @Username AND (@ExcludeUserId IS NULL OR UserId <> @ExcludeUserId)
                                 ) THEN 1 ELSE 0 END";

            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@Username", username));
                    cmd.Parameters.Add(DbHelper.P("@ExcludeUserId", excludeUserId));
                    con.Open();
                    return (int)cmd.ExecuteScalar() == 1;
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to check username availability. " + ex.Message, ex);
            }
        }
    }
}
