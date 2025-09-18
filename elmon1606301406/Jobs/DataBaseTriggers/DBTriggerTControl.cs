using elmon1606301406.Models;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Threading.Tasks;
using Quartz;
using System.Text;

namespace elmon1606301406.Jobs.DataBaseTriggers
{
    public class DBTriggerTControl : IJob
    {
        private Tcontrol tcontrol = new Tcontrol();
        private StringBuilder sb_update_bunker = new StringBuilder();
        private StringBuilder sb_update_devices = new StringBuilder();
        private string str_update_bunker;
        private string update_devices;
        private string update_isProcessed;

        public async Task Execute(IJobExecutionContext context)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("SELECT TOP(1) object_name, DT, EventProcessedUtcTime, PozharAvto, Mayak1, Mayak2, Svet, KlimatAvto, Nasos1, Nasos2, Vent1, Vent2, Zasl1, Zasl2, Nagrev1, Nagrev2, Kond1, Kond2, id, isProcessed, isSettings FROM tcontrol WHERE isProcessed = 0 ORDER BY id", con))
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
                            tcontrol.isSettings =reader.GetInt32(20);
                        }
                    }
                }
                con.Close();
            }

            if (tcontrol.isSettings == 0 && tcontrol.isProcessed == 0)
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
                if (tcontrol.PozharAvto != "" || tcontrol.Mayak1 != "" || tcontrol.Mayak2 != "" || tcontrol.Svet != "" || tcontrol.KlimatAvto != "" || tcontrol.Nasos1 != "" || tcontrol.Nasos2 != "" || tcontrol.Vent1 != "" || tcontrol.Vent2 != "" || tcontrol.Zasl1 != "" || tcontrol.Zasl2 != "" || tcontrol.Nagrev1 != "" || tcontrol.Nagrev2 != "" || tcontrol.Kond1 != "" || tcontrol.Kond2 != "")
                {
                    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                    {
                        con.Open();

                        sb_update_bunker.Append("UPDATE bunker SET ");

                        if (tcontrol.PozharAvto != "")
                            sb_update_bunker.Append(" PozharAvto = " + tcontrol.PozharAvto + ",");

                        if (tcontrol.Mayak1 != "")
                            sb_update_bunker.Append(" Mayak1 = " + tcontrol.Mayak1 + ",");

                        if (tcontrol.Mayak2 != "")
                            sb_update_bunker.Append(" Mayak2 = " + tcontrol.Mayak2 + ",");

                        if (tcontrol.Svet != "")
                            sb_update_bunker.Append(" Svet = " + tcontrol.Svet + ",");

                        if (tcontrol.KlimatAvto != "")
                            sb_update_bunker.Append(" KlimatAvto = " + tcontrol.KlimatAvto + ",");

                        if (tcontrol.Nasos1 != "")
                            sb_update_bunker.Append(" Nasos1 = " + tcontrol.Nasos1 + ",");

                        if (tcontrol.Nasos2 != "")
                            sb_update_bunker.Append(" Nasos2 = " + tcontrol.Nasos2 + ",");

                        if (tcontrol.Vent1 != "")
                            sb_update_bunker.Append(" Vent1 = " + tcontrol.Vent1 + ",");

                        if (tcontrol.Vent2 != "")
                            sb_update_bunker.Append(" Vent2 = " + tcontrol.Vent2 + ",");

                        if (tcontrol.Zasl1 != "")
                            sb_update_bunker.Append(" Zasl1 = " + tcontrol.Zasl1 + ",");

                        if (tcontrol.Zasl2 != "")
                            sb_update_bunker.Append(" Zasl2 = " + tcontrol.Zasl2 + ",");

                        if (tcontrol.Nagrev1 != "")
                            sb_update_bunker.Append(" Nagrev1 = " + tcontrol.Nagrev1 + ",");

                        if (tcontrol.Nagrev2 != "")
                            sb_update_bunker.Append(" Nagrev2 = " + tcontrol.Nagrev2 + ",");

                        if (tcontrol.Kond1 != "")
                            sb_update_bunker.Append(" Kond1 = " + tcontrol.Kond1 + ",");

                        if (tcontrol.Kond2 != "")
                            sb_update_bunker.Append(" Kond2 = " + tcontrol.Kond2 + ",");

                        str_update_bunker = sb_update_bunker.ToString();
                        str_update_bunker = str_update_bunker.Remove(str_update_bunker.Length - 1);
                        str_update_bunker += " WHERE object_name = \'" + tcontrol.object_name + "\'";

                        sb_update_bunker.Append(" WHERE object_name = \'" + tcontrol.object_name + "\'");

                        using (SqlCommand cmd = new SqlCommand(sb_update_bunker.ToString(), con))
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.ExecuteNonQuery();
                        }
                        con.Close();
                    }
                }

                await Task.Delay(1);
            }
        }
    }
}