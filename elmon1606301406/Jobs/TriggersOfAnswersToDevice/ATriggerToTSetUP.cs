using System;
using Quartz;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using elmon1606301406.Models;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Text;
using Microsoft.Azure.Devices;
using System.Linq;
using System.Globalization;
using System.Collections.Generic;

namespace elmon1606301406.Jobs.TriggersOfAnswersToDevice
{
    public class ATriggerToTSetUP : IJob
    {
        private string updateLastSendSettingsTime;
        static ServiceClient iotserviceClient;
        private string iotconnectionString = "HostName=elmoniothub.azure-devices.net;SharedAccessKeyName=iothubowner;SharedAccessKey=zLZKJ0+EELC1tln+pcmLE8jK76NO85O9fm8LQiWLzjw=";

        List<SettingsToDevice> devices = new List<SettingsToDevice>();

        private string send_message;

        public async Task Execute(IJobExecutionContext context)
        {

                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT object_name, LastConnStateUpdatedTime, LastSendSettingsTime, pusk1_dev  FROM devices Where LastSendSettingsTime is not null", con))
                    {
                        cmd.CommandType = CommandType.Text;
                        SqlDataReader reader = cmd.ExecuteReader();

                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    SettingsToDevice settingsToDevice = new SettingsToDevice();
                                    settingsToDevice.object_name = reader.GetValue(0).ToString().Trim();
                                    settingsToDevice.LastConnStateUpdatedTime = reader.GetDateTime(1);
                                    settingsToDevice.LastSendSettingsTime = reader.GetDateTime(2);
                                    settingsToDevice.Puskatel1 = reader.GetInt32(3);
                                    devices.Add(settingsToDevice);
                                }
                            }
                        
                    }
                    con.Close();
                }
            
            foreach (var device in devices)
            {
                if (device.LastSendSettingsTime != null || device.LastConnStateUpdatedTime != null)
                {
                    if (device.LastSendSettingsTime < device.LastConnStateUpdatedTime)
                    {
                        //Отправка настроек
                        DateTime TimeSendToDev = DateTime.Now;
                        DateTime TimeSetDB = DateTime.Now;
                        TimeSendToDev = TimeSendToDev.AddMinutes(180);
                        TimeSetDB = TimeSetDB.AddMinutes(180);
                        var nowTimeSendToDev = TimeSendToDev.ToString("dd.MM.yy HH:mm:ss");
                        var nowTimeSetDataBase = TimeSetDB.ToString("yyyy.MM.dd HH:mm:ss");

                        send_message = "{\"DT\":\"" + nowTimeSendToDev + "\",\"Puskatel1\":" + device.Puskatel1 + "}";
                        System.Threading.ThreadPool.QueueUserWorkItem(a => SendCloud(device.object_name, send_message));  //Реализация отправки сообщений на девайс.            

                        //Запись времени в devices настройки времени.
                        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                        {
                            con.Open();
                            updateLastSendSettingsTime = "UPDATE devices SET LastSendSettingsTime = CAST(\'" + nowTimeSetDataBase + "\' AS DATETIME) WHERE object_name = \'" + device.object_name + "\'";
                            using (SqlCommand cmd = new SqlCommand(updateLastSendSettingsTime, con))
                            {
                                cmd.CommandType = CommandType.Text;
                                cmd.ExecuteNonQuery();
                            }
                            con.Close();
                        }
                    }
                }
            }
            await Task.Delay(3000);
        }
        private void SendCloud(string object_name, string send_message)
        {
            iotserviceClient = ServiceClient.CreateFromConnectionString(iotconnectionString);
            var commandMessage = new Microsoft.Azure.Devices.Message(Encoding.ASCII.GetBytes(send_message));
            iotserviceClient.SendAsync(object_name, commandMessage);
        }
    }
}