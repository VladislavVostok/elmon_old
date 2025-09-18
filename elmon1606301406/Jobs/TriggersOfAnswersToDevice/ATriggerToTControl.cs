using elmon1606301406.Models;
using Microsoft.Azure.Devices;
using Quartz;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace elmon1606301406.Jobs.TriggersOfAnswersToDevice
{
    public class ATriggerToTControl : IJob
    {
        private Tcontrol tcontrol = new Tcontrol();
        private string update_isProcessed;


        private ServiceClient iotserviceClient;
        private string iotconnectionString = "HostName=elmoniothub.azure-devices.net;SharedAccessKeyName=iothubowner;SharedAccessKey=zLZKJ0+EELC1tln+pcmLE8jK76NO85O9fm8LQiWLzjw=";
        private string send_message_test;

        PuskatelInfo puskInfo;

        public async Task Execute(IJobExecutionContext context)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT TOP(1) object_name, DT, EventProcessedUtcTime, PozharAvto, Mayak1, Mayak2, Svet, KlimatAvto, Nasos1, Nasos2, Vent1, Vent2, Zasl1, Zasl2, Nagrev1, Nagrev2, Kond1, Kond2, id, isProcessed, isSettings FROM tcontrol WHERE isProcessed = 0 and isSettings = 1", con))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            tcontrol.object_name = reader.GetValue(0).ToString().Trim();
                            tcontrol.DT = reader.GetDateTime(1);
                            tcontrol.EventProcessedUtcTime = reader.GetDateTime(2);
                            tcontrol.PozharAvto = reader.GetValue(3).ToString();
                            tcontrol.Mayak1 = reader.GetValue(4).ToString();
                            tcontrol.Mayak2 = reader.GetValue(5).ToString();
                            tcontrol.Svet = reader.GetValue(6).ToString();
                            tcontrol.KlimatAvto = reader.GetValue(7).ToString();
                            tcontrol.Nasos1 = reader.GetValue(8).ToString();
                            tcontrol.Nasos2 = reader.GetValue(9).ToString();
                            tcontrol.Vent1 = reader.GetValue(10).ToString();
                            tcontrol.Vent2 = reader.GetValue(11).ToString();
                            tcontrol.Zasl1 = reader.GetValue(12).ToString();
                            tcontrol.Zasl2 = reader.GetValue(13).ToString();
                            tcontrol.Nagrev1 = reader.GetValue(14).ToString();
                            tcontrol.Nagrev2 = reader.GetValue(15).ToString();
                            tcontrol.Kond1 = reader.GetValue(16).ToString();
                            tcontrol.Kond2 = reader.GetValue(17).ToString();
                            tcontrol.id = reader.GetInt32(18);
                            tcontrol.isProcessed = reader.GetInt32(19);
                            tcontrol.isSettings = reader.GetInt32(20);
                        }
                    }
                }
                con.Close();
            }
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT object_name, [pusk1_dev] FROM devices WHERE object_name = \'" + tcontrol.object_name + "\'",con))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    puskInfo = new PuskatelInfo();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            puskInfo.object_name = reader.GetValue(0).ToString().Trim();
                            puskInfo.Puskatel1 = reader.GetValue(1).ToString().Trim();
                        }
                    }
                    con.Close();
                } 
            }
            if (tcontrol.isSettings == 1 && tcontrol.isProcessed == 0)
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                {
                    con.Open();
                    update_isProcessed = "UPDATE tcontrol SET isProcessed = 1 WHERE id = " + tcontrol.id;
                    using (SqlCommand cmd = new SqlCommand(update_isProcessed, con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }
                    con.Close();
                }
                DateTime dt = DateTime.Now;
                dt = dt.AddMinutes(180);
                var now = dt.ToString("dd.MM.yy HH:mm:ss");
                send_message_test = "{\"DT\":\"" + now + "\",\"Puskatel1\":" + puskInfo.Puskatel1 + "}";
                System.Threading.ThreadPool.QueueUserWorkItem(a => SendCloud());  //Реализация отправки сообщений на девайс.
            }
        }

        private void SendCloud()
        {
            iotserviceClient = ServiceClient.CreateFromConnectionString(iotconnectionString);
            var commandMessage = new Microsoft.Azure.Devices.Message(Encoding.ASCII.GetBytes(send_message_test));
            iotserviceClient.SendAsync(tcontrol.object_name, commandMessage);
        }
    }
}


