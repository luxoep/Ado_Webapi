using System.Data;
using Microsoft.Data.SqlClient;

namespace Sql.MSSqlDemo
{
    /// <summary>
    /// SQLSERVER封装库
    /// </summary>
    public class MSSqlDemo
    {
        /// <summary>
        /// ExecuteNonQuery()方法主要用于表数据的添加、删除、修改，并返回影响的行数记录
        /// 同步方法
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public static int ExecuteNonQuery(string sql, string connectionString)
        {
            // 建立与数据库的连接
            using (SqlConnection sqlConn = new SqlConnection(connectionString))
            {
                sqlConn.Open();
                SqlCommand sqlcmd = sqlConn.CreateCommand();
                sqlcmd.CommandText = sql;
                sqlcmd.CommandType = CommandType.Text;
                return sqlcmd.ExecuteNonQuery();
            }
        }
        /// <summary>
        /// 异步方法
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public static async Task<int> ExecuteNonQueryAsync(string sql, string connectionString)
        {

            using (SqlConnection sqlConn = new SqlConnection(connectionString))
            {
                sqlConn.Open();
                SqlCommand sqlcmd = sqlConn.CreateCommand();
                sqlcmd.CommandText = sql;
                sqlcmd.CommandType = CommandType.Text;
                return await sqlcmd.ExecuteNonQueryAsync();
            }
        }

        /// <summary>
        /// 防止依赖注入更新order信息
        /// </summary>
        /// <param name="sql">查询语句</param>
        /// <param name="connectionString">连接字符串</param>
        /// <param name="parameters">数据参数</param>
        /// <returns></returns>
        public static async Task<int> ExecuteNonQueryAsync(string sql, string connectionString, IEnumerable<SqlParameter> parameters = null)
        {
            using (SqlConnection sqlConn = new SqlConnection(connectionString))
            {
                sqlConn.Open();
                SqlCommand sqlcmd = sqlConn.CreateCommand();
                sqlcmd.CommandText = sql;
                sqlcmd.CommandType = CommandType.Text;

                if (parameters != null)
                {
                    sqlcmd.Parameters.AddRange(parameters.ToArray());
                }

                return await sqlcmd.ExecuteNonQueryAsync();
            }
        }
        /// <summary>
        /// 获取数据流
        /// 同步方法
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="connectionString"></param>
        /// <returns></returns>
        public static SqlDataReader GetSqlDataReader(string sql, string connectionString)
        {
            SqlConnection sqlConn = new SqlConnection(connectionString);
            sqlConn.Open();
            SqlCommand sqlCmd = sqlConn.CreateCommand();
            sqlCmd.CommandText = sql;
            sqlCmd.CommandType = CommandType.Text;
            // 关闭SqlDataReader对象后，与之关联的SqlConnection对象也会关闭
            // 通过设置 CommandBehavior.CloseConnection，SqlDataReader 在被关闭时会自动关闭与之关联的 SqlConnection
            return sqlCmd.ExecuteReader(CommandBehavior.CloseConnection);
        }
        /// <summary>
        /// 异步方法
        /// </summary>
        /// <param name="sql">查询语句</param>
        /// <param name="connectionString">连接字符串</param>
        /// <returns></returns>
        public static async Task<SqlDataReader> GetSqlDataReaderAsync(string sql, string connectionString)
        {
            SqlConnection sqlConn = new SqlConnection(connectionString);
            sqlConn.Open();
            SqlCommand sqlCmd = sqlConn.CreateCommand();
            sqlCmd.CommandText = sql;
            sqlCmd.CommandType = CommandType.Text;
            // 关闭SqlDataReader对象后，与之关联的SqlConnection对象也会关闭
            return await sqlCmd.ExecuteReaderAsync(CommandBehavior.CloseConnection);
        }
        /// <summary>
        /// 获取首行首列的值
        /// 同步方法
        /// </summary>
        /// <param name="sql">查询语句</param>
        /// <param name="connectionString">连接字符串</param>
        /// <returns></returns>
        public static object ExecuteScalar(string sql, string connectionString)
        {
            // 建立与数据库的连接
            using (SqlConnection sqlConn = new SqlConnection(connectionString))
            {
                sqlConn.Open();
                SqlCommand sqlcmd = sqlConn.CreateCommand();
                sqlcmd.CommandText = sql;
                sqlcmd.CommandType = CommandType.Text;
                return sqlcmd.ExecuteScalar();
            }
        }
        /// <summary>
        /// 异步方法
        /// </summary>
        /// <param name="sql">查询语句</param>
        /// <param name="connectionString">连接字符串</param>
        /// <returns></returns>
        public static async Task<object> ExecuteScalarAsync(string sql, string connectionString)
        {
            using (SqlConnection sqlConn = new SqlConnection(connectionString))
            {
                sqlConn.Open();
                SqlCommand sqlcmd = sqlConn.CreateCommand();
                sqlcmd.CommandText = sql;
                sqlcmd.CommandType = CommandType.Text;
                return await sqlcmd.ExecuteScalarAsync();
            }
        }
    }
}