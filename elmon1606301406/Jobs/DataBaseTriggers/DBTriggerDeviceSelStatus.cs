using elmon1606301406.Models;
using Quartz;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace elmon1606301406.Jobs.DataBaseTriggers
{
    public class DBTriggerDeviceSelStatus : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            CountAlarm countAlarm;
            List<CountAlarm> listDevice = new List<CountAlarm>();

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT error.object_name, CASE WHEN CountError IS NULL THEN 0  WHEN CountError is not null THEN CountError END as CountError, CASE WHEN CountProcess IS NULL THEN 0  WHEN CountProcess is not null THEN CountProcess END as CountProcess From(SELECT object_name, count(mes_type) as CountError FROM messages Where mes_type = 0 and status_id = 10 GROUP by object_name) as error left JOIN (select object_name, count(mes_type) as CountProcess FROM messages Where mes_type = 0 and status_id = 20 Group by object_name) as process on error.object_name = process.object_name", con))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            countAlarm = new CountAlarm();
                            countAlarm.object_name = reader.GetValue(0).ToString().Trim();
                            countAlarm.CountError = reader.GetInt32(1);
                            countAlarm.CountProcess = reader.GetInt32(2);
                            listDevice.Add(countAlarm);
                        }
                    }
                }
                con.Close();
            }

            if (listDevice.Count == 0) {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand("UPDATE devices SET status_id = 10", con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }

                    con.Close();
                }
            }

            foreach (var ca in listDevice)
            {
                if ((ca.CountProcess > 0) && (ca.CountError == 0))
                {
                    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                    {
                        con.Open();

                        using (SqlCommand cmd = new SqlCommand("UPDATE devices SET status_id = 30 Where object_name = '" + ca.object_name + "'", con))
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.ExecuteNonQuery();
                        }

                        con.Close();
                    }
                }

                if (ca.CountError > 0)
                {
                    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                    {
                        con.Open();

                        using (SqlCommand cmd = new SqlCommand("UPDATE devices SET status_id = 20 Where object_name = '" + ca.object_name + "'", con))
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