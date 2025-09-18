using System;
using elmon1606301406.Models;
using Quartz;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.Collections.Generic;

namespace elmon1606301406.Jobs.DataBaseTriggers
{
    public class DBTriggerTVerticality : IJob
    {
        private Tverticality tverticality = new Tverticality();
        private Bverticality bverticality = new Bverticality();
        private string insert_into_massage = "INSERT INTO messages (mes_text, mes_type, object_name, DT, DT_LastEvent, class_id) VALUES (@mes_text, @mes_type, @object_name, @DT, @DT_LastEvent, @class_id);";
        private string update_isProcessed;
        DateTime DT_LastTimeMessages;
        private MetricsMessages metricMesage = new MetricsMessages();
        int mes_type;
        int class_id;
        string mes_text;

        public async Task Execute(IJobExecutionContext context)
        {


            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT TOP(1) object_name, DT, EventProcessedUtcTime, Vert, id, isProcessed FROM tverticality WHERE isProcessed = 0", con))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            tverticality.object_name = reader.GetValue(0).ToString().Trim();
                            tverticality.DT = reader.GetDateTime(1);
                            tverticality.EventProcessedUtcTime = reader.GetDateTime(2);
                            tverticality.Vert = reader.GetInt32(3);
                            tverticality.id = reader.GetInt32(4);
                            tverticality.isProcessed = reader.GetInt32(5);
                        }
                    }
                }
                con.Close();
            }

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {

                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT min_Vert, max_Vert FROM bverticality Where object_name = \'" + tverticality.object_name + "\' and mes_type = 0", con))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            bverticality.min_Vert_0 = reader.GetInt32(0);
                            bverticality.max_Vert_0 = reader.GetInt32(1);
                        }
                    }
                }
                con.Close();
            }

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT min_Vert, max_Vert FROM bverticality Where object_name = \'" + tverticality.object_name + "\' and mes_type = 1", con))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            bverticality.min_Vert_1 = reader.GetInt32(0);
                            bverticality.max_Vert_1 = reader.GetInt32(1);
                        }
                    }
                }
                con.Close();
            }

            if (tverticality.Vert == 65535)
            {
                mes_text = "Нет данных (0xffff). Вертикальность.";
                mes_type = 0;
                class_id = 22;
                createrMessages(mes_text, mes_type, class_id);
            }

            if (tverticality.Vert < bverticality.min_Vert_0 && tverticality.Vert != 65535)
            {
                mes_text = "Значение вертикальности ниже порогового значения (" + bverticality.min_Vert_0 + ")";
                mes_type = 0;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (tverticality.Vert > bverticality.max_Vert_0 && tverticality.Vert != 65535)
            {
                mes_text = "Значение вертикальности выше порогового значения (" + bverticality.max_Vert_0 + ")";
                mes_type = 0;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (tverticality.Vert < bverticality.min_Vert_1 && tverticality.Vert != 65535)
            {
                mes_text = "Значение вертикальности ниже порогового значения (" + bverticality.min_Vert_1 + ")";
                mes_type = 1;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (tverticality.Vert > bverticality.max_Vert_1 && tverticality.Vert != 65535)
            {
                mes_text = "Значение вертикальности выше порогового значения (" + bverticality.max_Vert_1 + ")";
                mes_type = 1;

                createrMessages(mes_text, mes_type, class_id);
            }
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                update_isProcessed = "UPDATE tverticality SET isProcessed = 1 WHERE id = " + tverticality.id;
                using (SqlCommand cmd = new SqlCommand(update_isProcessed, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                }
                con.Close();
            }

            await Task.Delay(1);
        }

        private void createrMessages(string mes_text, int mes_type, int class_id)
        {

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT object_name, DT, DT_LastEvent, id, class_id FROM messages WHERE object_name = \'" + tverticality.object_name + "\' and mes_type = " + mes_type + ", and class_id = " + class_id + "", con))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            metricMesage.object_name = reader.GetValue(0).ToString().Trim();
                            metricMesage.DT = reader.GetDateTime(1);
                            metricMesage.DT_LastEvent = reader.GetDateTime(2);
                            metricMesage.id = reader.GetInt32(3);
                            metricMesage.class_id = reader.GetInt32(4);
                        }
                    }
                }

                con.Close();
            }

            if (metricMesage.object_name == "")
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(insert_into_massage, con))
                    {
                        cmd.Parameters.Add("@mes_text", SqlDbType.NChar, 1024).Value = mes_text;
                        cmd.Parameters.Add("@mes_type", SqlDbType.Int).Value = mes_type;
                        cmd.Parameters.Add("@status_id", SqlDbType.Int).Value = 10;
                        cmd.Parameters.Add("@object_name", SqlDbType.NChar, 50).Value = tverticality.object_name;
                        cmd.Parameters.Add("@DT", SqlDbType.DateTime).Value = tverticality.DT;
                        cmd.Parameters.Add("@DT_LastEvent", SqlDbType.DateTime).Value = tverticality.DT;
                        cmd.Parameters.Add("@class_id", SqlDbType.SmallInt).Value = class_id;
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }
                    con.Close();
                }

            }
            else {
                DT_LastTimeMessages = DateTime.Now;
                DT_LastTimeMessages = DT_LastTimeMessages.AddMinutes(180);
                var now = DT_LastTimeMessages.ToString("yyyy-MM-dd HH:mm:ss");

                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE messages SET DT_LastEvent = \'" + now + "\' WHERE id = " + metricMesage.id, con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }
                    con.Close();
                }

            }
        }
    }
}
