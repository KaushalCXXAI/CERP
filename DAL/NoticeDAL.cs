using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CERP.Models;

namespace CERP.DAL
{
    public class NoticeDAL
    {
        private const string SelectSql = @"SELECT n.NoticeId, n.Title, n.[Description], n.PublishedDate,
                                                  n.CreatedByUserId, u.FullName AS CreatedBy
                                           FROM dbo.Notices n
                                           INNER JOIN dbo.Users u ON u.UserId = n.CreatedByUserId";

        public List<Notice> GetAll()
        {
            var sql = SelectSql + " ORDER BY n.PublishedDate DESC, n.NoticeId DESC";
            var list = new List<Notice>();
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read()) list.Add(Map(reader));
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to load notices. " + ex.Message, ex);
            }
            return list;
        }

        public List<Notice> GetRecent(int count)
        {
            var sql = SelectSql + " ORDER BY n.PublishedDate DESC, n.NoticeId DESC";
            var list = new List<Notice>();
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read() && list.Count < count) list.Add(Map(reader));
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to load recent notices. " + ex.Message, ex);
            }
            return list;
        }

        public Notice GetById(int noticeId)
        {
            var sql = SelectSql + " WHERE n.NoticeId = @NoticeId";
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@NoticeId", noticeId));
                    con.Open();
                    using (var reader = cmd.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        return reader.Read() ? Map(reader) : null;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to load notice details. " + ex.Message, ex);
            }
        }

        public int Insert(Notice notice)
        {
            const string sql = @"INSERT INTO dbo.Notices (Title, [Description], PublishedDate, CreatedByUserId)
                                 VALUES (@Title, @Description, @PublishedDate, @CreatedByUserId);
                                 SELECT CAST(SCOPE_IDENTITY() AS INT);";
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    AddParameters(cmd, notice);
                    con.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to publish notice. " + ex.Message, ex);
            }
        }

        public bool Update(Notice notice)
        {
            const string sql = @"UPDATE dbo.Notices SET Title = @Title, [Description] = @Description,
                                 PublishedDate = @PublishedDate WHERE NoticeId = @NoticeId";
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@NoticeId", notice.NoticeId));
                    AddParameters(cmd, notice);
                    con.Open();
                    return cmd.ExecuteNonQuery() == 1;
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to update notice. " + ex.Message, ex);
            }
        }

        public bool Delete(int noticeId)
        {
            const string sql = "DELETE FROM dbo.Notices WHERE NoticeId = @NoticeId";
            try
            {
                using (var con = DbHelper.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add(DbHelper.P("@NoticeId", noticeId));
                    con.Open();
                    return cmd.ExecuteNonQuery() == 1;
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException("Unable to delete notice. " + ex.Message, ex);
            }
        }

        private static void AddParameters(SqlCommand cmd, Notice notice)
        {
            cmd.Parameters.Add(DbHelper.P("@Title", notice.Title.Trim()));
            cmd.Parameters.Add(DbHelper.P("@Description", notice.Description.Trim()));
            cmd.Parameters.Add(DbHelper.P("@PublishedDate", notice.PublishedDate.Date));
            cmd.Parameters.Add(DbHelper.P("@CreatedByUserId", notice.CreatedByUserId));
        }

        private static Notice Map(IDataReader reader)
        {
            return new Notice
            {
                NoticeId = (int)reader["NoticeId"],
                Title = reader["Title"].ToString(),
                Description = reader["Description"].ToString(),
                PublishedDate = Convert.ToDateTime(reader["PublishedDate"]),
                CreatedByUserId = (int)reader["CreatedByUserId"],
                CreatedBy = reader["CreatedBy"].ToString()
            };
        }
    }
}
