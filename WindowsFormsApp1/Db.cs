using System;
using System.Data;
using System.Configuration;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public static class Db
    {
        private static string connString = ConfigurationManager.ConnectionStrings["MyDbConn"].ConnectionString;

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connString);
        }

        public static DataTable GetDataTable(string sql, MySqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader()) { dt.Load(reader); }
            }
            return dt;
        }

        public static void ExecuteNonQuery(string sql, MySqlParameter[] parameters = null)
        {
            using (MySqlConnection conn = GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
   
        }
        public static void ExecuteTransfer(int playerId, int fromClubId, int toClubId, DateTime transferDate, decimal fee, string note)
        {
            using (MySql.Data.MySqlClient.MySqlConnection conn = GetConnection())
            {
                conn.Open();
                // Започваме транзакция!
                using (MySql.Data.MySqlClient.MySqlTransaction tr = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Записваме историята в таблица transfers
                        string sqlInsert = "INSERT INTO transfers (PlayerId, FromClubId, ToClubId, TransferDate, Fee, Note) VALUES (@pId, @fromId, @toId, @date, @fee, @note)";
                        using (MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(sqlInsert, conn, tr))
                        {
                            cmd.Parameters.AddWithValue("@pId", playerId);
                            cmd.Parameters.AddWithValue("@fromId", fromClubId == 0 ? (object)DBNull.Value : fromClubId);
                            cmd.Parameters.AddWithValue("@toId", toClubId);
                            cmd.Parameters.AddWithValue("@date", transferDate);
                            cmd.Parameters.AddWithValue("@fee", fee);
                            cmd.Parameters.AddWithValue("@note", note);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. Сменяме клуба на играча в таблица players
                        string sqlUpdate = "UPDATE players SET ClubId = @toId WHERE PlayerId = @pId";
                        using (MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(sqlUpdate, conn, tr))
                        {
                            cmd.Parameters.AddWithValue("@toId", toClubId);
                            cmd.Parameters.AddWithValue("@pId", playerId);
                            cmd.ExecuteNonQuery();
                        }

                        // Всичко е точно - запазваме промените
                        tr.Commit();
                    }
                    catch (Exception ex)
                    {
                        // Има грешка - връщаме всичко назад
                        tr.Rollback();
                        throw new Exception("Грешка при трансфера: " + ex.Message);
                    }
                }
            }
        }

    }
}