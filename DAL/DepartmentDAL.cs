using System.Collections.Generic;
using System.Data.SqlClient;
using CERP.Models;

namespace CERP.DAL
{
    public class DepartmentDAL
    {
        public List<Department> GetAll()
        {
            var list = new List<Department>();
            const string sql = "SELECT DepartmentId, DepartmentName FROM dbo.Departments ORDER BY DepartmentName";

            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Department
                            {
                                DepartmentId = (int)reader["DepartmentId"],
                                DepartmentName = reader["DepartmentName"].ToString()
                            });
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to load departments. " + ex.Message, ex);
            }

            return list;
        }
    }
}
