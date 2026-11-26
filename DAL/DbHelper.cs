using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace CERP.DAL
{
    public static class DbHelper
    {
        private static readonly string ConnectionStringName = "CollegeERP_DB";

        public static SqlConnection CreateConnection()
        {
            var setting = ConfigurationManager.ConnectionStrings[ConnectionStringName];
            if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
            {
                throw new DataAccessException("Database connection string 'CollegeERP_DB' is not configured.");
            }

            return new SqlConnection(setting.ConnectionString);
        }

        public static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        public static SqlParameter Binary(string name, byte[] value, int size)
        {
            return new SqlParameter(name, SqlDbType.VarBinary, size) { Value = (object)value ?? DBNull.Value };
        }
    }
}
