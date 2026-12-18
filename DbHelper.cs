using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Data.SQLite;

namespace ParkingSystem
{
    public static class DbHelper
    {
        private static string dbPath = Path.Combine(Application.StartupPath, "parking.db");
        public static string connStr = $"Data Source={dbPath};Version=3;";

        public static SQLiteConnection GetConn()
        {
            return new SQLiteConnection(connStr);
        }

        public static int ExecuteNonQuery(string sql, params SQLiteParameter[] ps)
        {
            using (SQLiteConnection conn = GetConn())
            {
                conn.Open();
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                if (ps != null) cmd.Parameters.AddRange(ps);
                return cmd.ExecuteNonQuery();
            }
        }

        public static DataTable GetDataTable(string sql, params SQLiteParameter[] ps)
        {
            using (SQLiteConnection conn = GetConn())
            {
                conn.Open();
                SQLiteDataAdapter sda = new SQLiteDataAdapter(sql, conn);
                if (ps != null) sda.SelectCommand.Parameters.AddRange(ps);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
        }

        public static object ExecuteScalar(string sql, params SQLiteParameter[] ps)
        {
            using (SQLiteConnection conn = GetConn())
            {
                conn.Open();
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                if (ps != null) cmd.Parameters.AddRange(ps);
                return cmd.ExecuteScalar();
            }
        }
    }
}