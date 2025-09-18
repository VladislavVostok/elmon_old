using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Threading.Tasks;
using System.Data.SqlClient;
using elmon1606301406.Models;
using System.Data;
using System.Configuration;

namespace elmon1606301406.Jobs.DeviceInfo
{
    public class TriggerForAlarmDisconnectDevice : IJob
    {
        private string insert_into_messages = "INSERT INTO messages (mes_text, mes_type, status_id, object_name, DT, DT_LastEvent, class_id) VALUES (@mes_text, @mes_type, @status_id, @object_name, @DT, @DT_LastEvent, @class_id)";
        private List<DeviceDisconnect> listDeviseDisconnect = new List<DeviceDisconnect>();
        private MetricsMessages metricsMessages;
        private int class_id;
        private string mes_text = "";
        private int mes_type;
        private DateTime DT_LastTimeMessages;

        public async Task Execute(IJobExecutionContext context)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("Select d.object_name, d.PeriodTimeDisconDev, b.DT From devices d right join (select MAX(DT) as DT, object_name FROM tcontroller GROUP BY object_name ) as b on d.object_name = b.object_name", con))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            DeviceDisconnect deviceDisconnect = new DeviceDisconnect();
                            deviceDisconnect.object_name = reader.GetValue(0).ToString().Trim();
                            deviceDisconnect.PerionTimeDesconDev = reader.GetInt32(1);
                            deviceDisconnect.LastTimeController = reader.GetDateTime(2);
                            listDeviseDisconnect.Add(deviceDisconnect);
                        }
                    }
                }
                con.Close();
            }

            foreach (var item in listDeviseDisconnect)
            {
                int h = item.PerionTimeDesconDev / 60;
                int m = item.PerionTimeDesconDev - (h * 60);
                TimeSpan customDiff = new TimeSpan(h, m, 0);
                DateTime dt = DateTime.Now;
                var diffTime = dt.Subtract(item.LastTimeController);
                TimeSpan diffTimeNow = new TimeSpan(diffTime.Hours, diffTime.Minutes, 0);

                if (diffTimeNow > customDiff)
                {
                    class_id = 27;
                    mes_text = "Устройство более 2 часов не выходило на связь.";
                    mes_type = 0;
                    createrMessages(item, mes_text, mes_type, class_id);
                }

                await Task.Delay(1);
            }
        }

        private void createrMessages(DeviceDisconnect item, string mes_text, int mes_type, int class_id)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT object_name, DT, status_id, class_id, id FROM messages WHERE object_name = \'" + item.object_name + "\' and status_id = 10 and class_id = " + class_id + " ORDER BY id DESC", con))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            metricsMessages = new MetricsMessages();
                            metricsMessages.object_name = reader.GetValue(0).ToString().Trim();
                            metricsMessages.DT = reader.GetDateTime(1);
                            metricsMessages.status_id = reader.GetInt32(2);
                            metricsMessages.class_id = reader.GetInt32(3);
                            metricsMessages.id = reader.GetInt32(4);
                        }
                    }
                    else
                    {
                        metricsMessages = new MetricsMessages();
                        metricsMessages.object_name = item.object_name;
                        metricsMessages.status_id = 0;
                        metricsMessages.class_id = 27;
                        metricsMessages.id = 0;
                    }
                    con.Close();
                }
            }

            if (metricsMessages.id == 0)
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(insert_into_messages, con))
                    {
                        cmd.Parameters.Add("@mes_text", SqlDbType.NChar, 1024).Value = mes_text;
                        cmd.Parameters.Add("@mes_type", SqlDbType.Int).Value = mes_type;
                        cmd.Parameters.Add("@status_id", SqlDbType.Int).Value = 10;
                        cmd.Parameters.Add("@object_name", SqlDbType.NChar, 50).Value = item.object_name;
                        cmd.Parameters.Add("@DT", SqlDbType.DateTime).Value = DateTime.Now.AddHours(3);
                        cmd.Parameters.Add("@DT_LastEvent", SqlDbType.DateTime).Value = DateTime.Now.AddHours(3); ;
                        cmd.Parameters.Add("@Class_id", SqlDbType.Int).Value = class_id;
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
                    using (SqlCommand cmd = new SqlCommand("UPDATE messages SET DT_LastEvent = \'" + now + "\' WHERE id = " + metricsMessages.id, con))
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

