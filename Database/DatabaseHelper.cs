using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace GameHubPro.Database
{
    public static class DatabaseHelper
    {
        private static string ConnStr => DatabaseConnection.Instance.ConnectionString;

        public static DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
        {
            var dt = new DataTable();
            using var conn = new SqlConnection(ConnStr);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddRange(parameters);
            conn.Open();
            using var adapter = new SqlDataAdapter(cmd);
            adapter.Fill(dt);
            return dt;
        }

        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using var conn = new SqlConnection(ConnStr);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddRange(parameters);
            conn.Open();
            return cmd.ExecuteNonQuery();
        }

        public static object? ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using var conn = new SqlConnection(ConnStr);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddRange(parameters);
            conn.Open();
            var result = cmd.ExecuteScalar();
            return (result == DBNull.Value) ? null : result;
        }

        public static int ExecuteInsertGetId(string sql, params SqlParameter[] parameters)
        {
            sql += "; SELECT SCOPE_IDENTITY();";
            var result = ExecuteScalar(sql, parameters);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public static DataTable ExecuteStoredProcedure(string procName, params SqlParameter[] parameters)
        {
            var dt = new DataTable();
            using var conn = new SqlConnection(ConnStr);
            using var cmd = new SqlCommand(procName, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddRange(parameters);
            conn.Open();
            using var adapter = new SqlDataAdapter(cmd);
            adapter.Fill(dt);
            return dt;
        }

        public static SqlParameter Param(string name, object? value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }
    }
}
