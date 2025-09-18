using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Quartz;
using Quartz.Impl;
using System.Threading.Tasks;
using System.Diagnostics;
using elmon1606301406.Jobs.DeviceInfo;
using elmon1606301406.Models;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.Collections;

namespace elmon1606301406.Jobs.DTRepair
{
    public class DTRepairTrigger : IJob
    {
        Tpower tpower = new Tpower();
        private DateTime DT_LastTimeMessages;
        public async Task Execute(IJobExecutionContext context)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT DT, EventProcessedUtcTime, id  FROM Tpower WHERE DT BETWEEN '2019-04-25 03:30:44.000' AND '2039-04-20 02:47:51.000' ", con))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            tpower.DT = reader.GetDateTime(0);
                            tpower.EventProcessedUtcTime= reader.GetDateTime(1);
                            tpower.id = reader.GetInt32(2);

                        }
                    }
                }
                con.Close();
            }

                DT_LastTimeMessages = tpower.EventProcessedUtcTime;
                DT_LastTimeMessages = DT_LastTimeMessages.AddMinutes(180);
                var now = DT_LastTimeMessages.ToString("yyyy-MM-dd HH:mm:ss");

                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                {
                    con.Open();
                    var update_isProcessed = "UPDATE Tpower SET DT = \'" + now +"\' WHERE id = " + tpower.id;
                    using (SqlCommand cmd = new SqlCommand(update_isProcessed, con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }
                    con.Close();
                }
            await Task.Delay(1);
        }


           
        }       
    }
