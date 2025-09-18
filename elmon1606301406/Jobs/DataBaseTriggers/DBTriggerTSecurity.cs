using elmon1606301406.Models;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Threading.Tasks;
using Quartz;

namespace elmon1606301406.Jobs.DataBaseTriggers
{
    public class DBTriggerTSecurity : IJob
    {
        private Tsecurity tsecurity = new Tsecurity();
        private string insert_into_message = "INSERT INTO messages (mes_text, mes_type, object_name, DT) VALUES (@mes_text, @mes_type, @object_name, @DT);";
        private string update_isProcessed;

        public async Task Execute(IJobExecutionContext context)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT TOP(1) object_name, DT, EventProcessedUtcTime, Door, id, isProcessed FROM tsecurity WHERE isProcessed = 0 ORDER BY id", con))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            tsecurity.object_name = reader.GetValue(0).ToString();
                            tsecurity.DT = reader.GetDateTime(1);
                            tsecurity.EventProcessedUtcTime = reader.GetDateTime(2);
                            tsecurity.Door = reader.GetInt32(3);
                            tsecurity.id = reader.GetInt32(4);
                            tsecurity.isProcessed = reader.GetInt32(5);
                        }
                    }
                }
                con.Close();
            }

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                update_isProcessed = "UPDATE tsecurity SET isProcessed = 1 WHERE id = " + tsecurity.id;
                using (SqlCommand cmd = new SqlCommand(update_isProcessed, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                }
                con.Close();
            }

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                if (tsecurity.Door == 0)
                {
                    string mes_text = "Открыта дверь";
                    int mes_type = 0;

                    using (SqlCommand cmd = new SqlCommand(insert_into_message, con))
                    {
                        cmd.Parameters.Add("@mes_text", SqlDbType.NChar, 1024).Value = mes_text;
                        cmd.Parameters.Add("@mes_type", SqlDbType.Int).Value = mes_type;
                        cmd.Parameters.Add("@object_name", SqlDbType.NChar, 50).Value = tsecurity.object_name;
                        cmd.Parameters.Add("@DT", SqlDbType.DateTime).Value = tsecurity.DT;
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }
                }

                if (tsecurity.Door == 1)
                {
                    string mes_text = "Закрыта дверь";
                    int mes_type = 0;
                    using (SqlCommand cmd = new SqlCommand(insert_into_message, con))
                    {
                        cmd.Parameters.Add("@mes_text", SqlDbType.NChar, 1024).Value = mes_text;
                        cmd.Parameters.Add("@mes_type", SqlDbType.Int).Value = mes_type;
                        cmd.Parameters.Add("@object_name", SqlDbType.NChar, 50).Value = tsecurity.object_name;
                        cmd.Parameters.Add("@DT", SqlDbType.DateTime).Value = tsecurity.DT;
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }
                }
                con.Close();
            }
            sw.Stop();
            Debug.WriteLine("tsecurity " + sw.ElapsedMilliseconds/1000.0);
            await Task.Delay(1);
        }
    }
}