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

namespace elmon1606301406.Jobs.DeviceInfo
{
    public class DeviceInfoTrigger : IJob
    {
        
        private static int MAX_COUNT_OF_DEVICES = 1000;
        private static string protocolGatewayName = "";
        static string iotconnectionString = "HostName=elmoniothub.azure-devices.net;SharedAccessKeyName=iothubowner;SharedAccessKey=zLZKJ0+EELC1tln+pcmLE8jK76NO85O9fm8LQiWLzjw=";


        public async Task Execute(IJobExecutionContext context)
        {
           
            var devicesProcessor = new DevicesProcessor(iotconnectionString, MAX_COUNT_OF_DEVICES, protocolGatewayName);
            var devicesList = await devicesProcessor.GetDevices();
            devicesList.Sort();
            CultureInfo ConvertTime = CultureInfo.InvariantCulture;

            if (devicesList.Count != 0)
            {
                foreach (var device in devicesList) {

                    var ConnState = device.ConnectionState;

                    var LastConnStateUpdatedTime = device.LastConnectionStateUpdatedTime;
                    var LastConnStateUpdatedTimeDT = LastConnStateUpdatedTime.AddMinutes(180);
                    var lastConStateUpdate = LastConnStateUpdatedTimeDT.ToString("yyyy-MM-dd HH:mm:ss", ConvertTime);

                    var lastActivityTime = device.LastActivityTime;
                    var lastActivityTimeAddMin = lastActivityTime.AddHours(3);
                    var lastActivityT = lastActivityTimeAddMin.ToString("yyyy-MM-dd HH:mm:ss");

                    var primaryKey = device.PrimaryKey;
                    var secondaryKey = device.SecondaryKey;
                    var connectionString = device.ConnectionString;

                    if (device.Id.Equals("D0005") || device.Id.Equals("D1010") || device.Id.Equals("D1011") || device.Id.Equals("D1012"))
                    {
                        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                        {
                            con.Open();
                            string str_update_bunker = "UPDATE devices SET LastActivityTime = \'"+ lastActivityT +"\', ConnState = \'" + ConnState + "\', LastConnStateUpdatedTime = \'" + lastConStateUpdate + "\', ConnectionString = \'" + connectionString + "\' WHERE object_name = \'" + device.Id + "\'";
                            using (SqlCommand cmd = new SqlCommand(str_update_bunker, con))
                            {
                                cmd.CommandType = CommandType.Text;
                                cmd.ExecuteNonQuery();
                            }

                            con.Close();
                        }
                    }
                }
                await Task.Delay(1);
            }
        }
    }
}