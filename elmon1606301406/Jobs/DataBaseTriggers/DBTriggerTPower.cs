using elmon1606301406.Models;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Threading.Tasks;
using Quartz;
using System.Collections.Generic;
using System.Data.SqlTypes;

namespace elmon1606301406.Jobs.DataBaseTriggers
{
    public class DBTriggerTPower : IJob
    {
        private Tpower tpower = new Tpower();
        private string insert_into_massage = "INSERT INTO messages (mes_text, mes_type, status_id, object_name, DT, DT_LastEvent) VALUES (@mes_text, @mes_type, @status_id, @object_name, @DT, @DT_LastEvent);";
        private string update_devices;
        private string update_isProcessed;
        private string mes_text;
        private int mes_type;
        private int class_id;
        private DateTime DT_LastTimeMessages;
        private MetricsMessages metricMesage = new MetricsMessages();


        public async Task Execute(IJobExecutionContext context)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT TOP(1) object_name, DT, in0a, in0b, in0c, in1a, in1b, in1c, out1a, out1b, out1c, out2a, out2b, out2c, out3a, out3b, out3c, leak, leakmin, leakmax, Puskatel1, id, isProcessed FROM Tpower WHERE isProcessed = 0", con))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            tpower.object_name = reader.GetValue(0).ToString().Trim();
                            tpower.DT = reader.GetDateTime(1);
                            tpower.in0a = reader.GetValue(2).ToString();
                            tpower.in0b = reader.GetValue(3).ToString();
                            tpower.in0c = reader.GetValue(4).ToString();
                            tpower.in1a = reader.GetValue(5).ToString();
                            tpower.in1b = reader.GetValue(6).ToString();
                            tpower.in1c = reader.GetValue(7).ToString();
                            tpower.out1a = reader.GetValue(8).ToString();
                            tpower.out1b = reader.GetValue(9).ToString();
                            tpower.out1c = reader.GetValue(10).ToString();
                            tpower.out2a = reader.GetValue(11).ToString();
                            tpower.out2b = reader.GetValue(12).ToString();
                            tpower.out2c = reader.GetValue(13).ToString();
                            tpower.out3a = reader.GetValue(14).ToString();
                            tpower.out3b = reader.GetValue(15).ToString();
                            tpower.out3c = reader.GetValue(16).ToString();
                            tpower.leak = reader.GetValue(17).ToString();
                            tpower.leakmin = reader.GetValue(18).ToString();
                            tpower.leakmax = reader.GetValue(19).ToString();
                            tpower.Puskatel1 = reader.GetValue(20).ToString();
                            tpower.id = reader.GetInt32(21);
                            tpower.isProcessed = reader.GetInt32(22);
                        }
                    }
                }
                con.Close();
            }

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                update_devices = "UPDATE devices SET [pusk1_dev] = " + tpower.Puskatel1 + " WHERE object_name = '" + tpower.object_name + "'";
                using (SqlCommand cmd = new SqlCommand(update_devices, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                }
                con.Close();
            }

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT max_leak FROM bpower Where object_name = \'" + tpower.object_name + "\' and mes_type = 0", con))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            tpower.max_leak_b = Convert.ToInt32(reader.GetValue(0));
                        }
                    }
                }
                con.Close();
            }

            if (Convert.ToInt32(tpower.in0a) == 0)
            {
                mes_text = "Отсутствует напряжение на входе 0 по фазе A";
                mes_type = 0;
                class_id = 13;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (Convert.ToInt32(tpower.in0b) == 0)
            {
                mes_text = "Отсутствует напряжение на входе 0 по фазе B";
                mes_type = 0;
                class_id = 14;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (Convert.ToInt32(tpower.in0c) == 0)
            {
                mes_text = "Отсутствует напряжение на входе 0 по фазе C";
                mes_type = 0;
                class_id = 15;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (Convert.ToInt32(tpower.in1a) == 0)
            {
                mes_text = "Отсутствует напряжение на входе 1 по фазе A";
                mes_type = 0;
                class_id = 16;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (Convert.ToInt32(tpower.in1b) == 0)
            {
                mes_text = "Отсутствует напряжение на входе 1 по фазе B";
                mes_type = 0;
                class_id = 17;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (Convert.ToInt32(tpower.in1c) == 0)
            {
                mes_text = "Отсутствует напряжение на входе 1 по фазе C";
                mes_type = 0;
                class_id = 18;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (Convert.ToInt32(tpower.out1a) == 0)
            {
                mes_text = "Отсутствует напряжение на выходе 1 по фазе A";
                mes_type = 0;
                class_id = 19;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (Convert.ToInt32(tpower.out1b) == 0)
            {
                mes_text = "Отсутствует напряжение на выходе 1 по фазе B";
                mes_type = 0;
                class_id = 20;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (Convert.ToInt32(tpower.out1c) == 0)
            {
                mes_text = "Отсутствует напряжение на выходе 1 по фазе C";
                mes_type = 0;
                class_id = 21;

                createrMessages(mes_text, mes_type, class_id);
            }

            /*if (tpower.out2a != "" && Convert.ToInt32(tpower.out2a) == 0)
            {
                mes_text = "Отсутствует напряжение на выходе 2 по фазе A";
                mes_type = 0;
                class_id = ;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (tpower.out2b != "" && Convert.ToInt32(tpower.out2b) == 0)
            {
                mes_text = "Отсутствует напряжение на выходе 2 по фазе B";
                mes_type = 0;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (tpower.out2c != "" && Convert.ToInt32(tpower.out2c) == 0)
            {
                mes_text = "Отсутствует напряжение на выходе 2 по фазе C";
                mes_type = 0;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (tpower.out3a != "" && Convert.ToInt32(tpower.out3a) == 0)
            {
                mes_text = "Отсутствует напряжение на выходе 3 по фазе A";
                mes_type = 0;
                class_id = ;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (tpower.out3b != "" && Convert.ToInt32(tpower.out3b) == 0)
            {
                mes_text = "Отсутствует напряжение на выходе 3 по фазе B";
                mes_type = 0;
                class_id = ;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (tpower.out3c != "" && Convert.ToInt32(tpower.out3c) == 0)
            {
                mes_text = "Отсутствует напряжение на выходе 3 по фазе C";
                mes_type = 0;
                class_id = ;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (Convert.ToInt32(tpower.leak) > tpower.max_leak_b)
            {
                mes_text = "Ток утечки выше порогового значения" + tpower;
                mes_type = 0;
                class_id = ;

                createrMessages(mes_text, mes_type, class_id);
            }*/

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                update_isProcessed = "UPDATE Tpower SET isProcessed = 1 WHERE id = " + tpower.id;
                using (SqlCommand cmd = new SqlCommand(update_isProcessed, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                }
                con.Close();
            }
            await Task.Delay(1);
        }

        /*Метод для обновления или создания сообщения в message c передаваемым текстом и типом ошибки*/
        private void createrMessages(string mes_text, int mes_type, int class_id)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT object_name, DT, DT_LastEvent, id, class_id FROM messages WHERE object_name = \'" + tpower.object_name + "\' and mes_type = " + mes_type + ", and class_id = " + class_id + "", con))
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
                        cmd.Parameters.Add("@object_name", SqlDbType.NChar, 50).Value = tpower.object_name;
                        cmd.Parameters.Add("@DT", SqlDbType.DateTime).Value = tpower.DT;
                        cmd.Parameters.Add("@DT_LastEvent", SqlDbType.DateTime).Value = tpower.DT;
                        cmd.Parameters.Add("@class_id", SqlDbType.SmallInt).Value = class_id;
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }
                    con.Close();
                }
            }
            else
            {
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
