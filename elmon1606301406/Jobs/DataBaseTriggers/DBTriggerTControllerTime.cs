using System;
using Quartz;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using elmon1606301406.Models;
using System.Configuration;
using Microsoft.Azure.Devices;
using System.Text;

namespace elmon1606301406.Jobs.DataBaseTriggers
{
    public class DBTriggerTControllerTime : IJob
    {
        SettingsToDevice settingsToDevice;
        Tcontroller tcontroller;
        string send_message;
        string updateLastSendSettingsTime;
        static ServiceClient iotserviceClient;
        private string iotconnectionString = "HostName=elmoniothub.azure-devices.net;SharedAccessKeyName=iothubowner;SharedAccessKey=zLZKJ0+EELC1tln+pcmLE8jK76NO85O9fm8LQiWLzjw=";

        private string insert_into_massage = "INSERT INTO messages (mes_text, mes_type, status_id, object_name, DT, DT_LastEvent) VALUES (@mes_text, @mes_type, @status_id, @object_name, @DT, @DT_LastEvent);";
        private MetricsMessages metricMesage = new MetricsMessages();
        private DateTime DT_LastTimeMessages;
        private string mes_text;
        private int mes_type;
        private int class_id;

        public async Task Execute(IJobExecutionContext context)
        {

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT TOP(1) object_name, DT, DCIN, id, isProcessed  FROM tcontroller ORDER BY DT DESC", con))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            tcontroller = new Tcontroller();
                            tcontroller.object_name = reader.GetValue(0).ToString().Trim();
                            tcontroller.DT = reader.GetDateTime(1);
                            tcontroller.DCIN = reader.GetValue(2).ToString().Trim();
                            tcontroller.id = reader.GetInt32(3);
                            tcontroller.isProcessed = reader.GetValue(4).ToString().Trim();
                        }
                    }
                }
                con.Close();
            }

            DateTime Time = DateTime.Now;
            DateTime TimeTcontroller = tcontroller.DT;
            Time = Time.AddMinutes(180);
            TimeTcontroller = TimeTcontroller.AddMinutes(180);
            TimeSpan ts = TimeTcontroller - Time;
            var s = ts.TotalMinutes;

            if (float.Parse(tcontroller.DCIN) < (float)5.0) {
                mes_text = "Авария.Напряжение питания контроллера < 5 В";
                mes_type = 0;
                class_id = 29;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (s <= -10 || s >= 10)
            {

                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT object_name, LastSendSettingsTime, pusk1_dev  FROM devices Where object_name = \'" + tcontroller.object_name+"\'", con))
                    {
                        cmd.CommandType = CommandType.Text;
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                settingsToDevice = new SettingsToDevice();
                                settingsToDevice.object_name = reader.GetValue(0).ToString().Trim();
                                settingsToDevice.LastSendSettingsTime = reader.GetDateTime(1);
                                settingsToDevice.Puskatel1 = reader.GetInt32(2);
                            }
                        }
                    }
                    con.Close();
                }

                var nowTime = Time.ToString("dd.MM.yy HH:mm:ss"); ;

                send_message = "{\"DT\":\"" + nowTime + "\", \"Puskatel1\":" + settingsToDevice.Puskatel1 + "}";
                System.Threading.ThreadPool.QueueUserWorkItem(a => SendCloud(settingsToDevice.object_name, send_message));  //Реализация отправки сообщений на девайс.            

                var TimeDb = Time.ToString("yyyy.MM.dd HH:mm:ss");

                //Запись времени в devices настройки времени.
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                {
                    con.Open();
                    updateLastSendSettingsTime = "UPDATE devices SET LastSendSettingsTime = \'" + TimeDb + "\' WHERE object_name = \'" + tcontroller.object_name + "\'";
                    using (SqlCommand cmd = new SqlCommand(updateLastSendSettingsTime, con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }
                    con.Close();
                }

                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                {
                    con.Open();
                    updateLastSendSettingsTime = "UPDATE tcontroller SET isProcessed = 1 WHERE id = " + tcontroller.id + "";
                    using (SqlCommand cmd = new SqlCommand(updateLastSendSettingsTime, con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }
                    con.Close();
                }

            }

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                updateLastSendSettingsTime = "UPDATE tcontroller SET isProcessed = 1 WHERE id = " + tcontroller.id + "";
                using (SqlCommand cmd = new SqlCommand(updateLastSendSettingsTime, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                }
                con.Close();
            }

            await Task.Delay(1000);
        }

        private void createrMessages(string mes_text, int mes_type, int class_id)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT object_name, DT, DT_LastEvent, id, class_id FROM messages WHERE object_name = \'" + tcontroller.object_name + "\' and mes_type = " + mes_type + ", and class_id = " + class_id + "", con))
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
                        cmd.Parameters.Add("@object_name", SqlDbType.NChar, 50).Value = tcontroller.object_name;
                        cmd.Parameters.Add("@DT", SqlDbType.DateTime).Value = tcontroller.DT;
                        cmd.Parameters.Add("@DT_LastEvent", SqlDbType.DateTime).Value = tcontroller.DT;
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

        private void SendCloud(string object_name, string send_message)
        {
            iotserviceClient = ServiceClient.CreateFromConnectionString(iotconnectionString);
            var commandMessage = new Microsoft.Azure.Devices.Message(Encoding.ASCII.GetBytes(send_message));
            iotserviceClient.SendAsync(object_name, commandMessage);
        }
    }
}