using Quartz;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Threading.Tasks;
using elmon1606301406.Models;
using System;
using System.Text;

namespace elmon1606301406.Jobs.DataBaseTrigger
{
    public class DBTriggerTBunker : IJob
    {
        private Tbunker tbunker = new Tbunker();
        StringBuilder sb_update_bunker = new StringBuilder();
        private string str_update_bunker;
        private string update_isProcessed;

        public async Task Execute(IJobExecutionContext context)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
               
                using (SqlCommand cmd = new SqlCommand("SELECT TOP(1) object_name, DT, EventProcessedUtcTime, tnar1, HUMnar1, Tin1, HUMin1, Gas, Luk, Fire, Water1, Water2, AkkBunker, id, isProcessed FROM tbunker WHERE isProcessed = 0", con))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            tbunker.object_name = reader.GetValue(0).ToString().Trim();
                            tbunker.DT = reader.GetDateTime(1);
                            tbunker.EventProcessedUtcTime = reader.GetDateTime(2);
                            tbunker.tnar1 = reader.GetValue(3).ToString().Trim().Replace(',', '.'); 
                            tbunker.HUMnar1 = reader.GetValue(4).ToString().Trim().Replace(',', '.'); 
                            tbunker.Tin1 = reader.GetValue(5).ToString().Trim().Replace(',', '.'); 
                            tbunker.HUMin1 = reader.GetValue(6).ToString().Trim().Replace(',', '.'); 
                            tbunker.Gas = reader.GetValue(7).ToString().Trim();
                            tbunker.Luk = reader.GetValue(8).ToString().Trim();
                            tbunker.Fire = reader.GetValue(9).ToString().Trim();
                            tbunker.Water1 = reader.GetValue(10).ToString().Trim();
                            tbunker.Water2 = reader.GetValue(11).ToString().Trim();
                            tbunker.AkkBunker = reader.GetValue(12).ToString().Trim().Replace(',', '.');
                            tbunker.id = Convert.ToInt32(reader.GetValue(13));
                            tbunker.isProcessed = Convert.ToInt32(reader.GetValue(14));
                        }
                    }
                    con.Close();
                }
            }

            if (tbunker.tnar1 != null  || tbunker.HUMnar1 != null || tbunker.Tin1 != null || tbunker.HUMin1 != null || tbunker.Gas != null || tbunker.Luk != null || tbunker.Fire != null || tbunker.Water1 != null || tbunker.Water2 != null || tbunker.AkkBunker != null)
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                {
                    con.Open();
                    sb_update_bunker.Append("UPDATE bunker SET ");
                    if (tbunker.tnar1 != null)
                        sb_update_bunker.Append("tnar1 = " + tbunker.tnar1 + ",");
                    if (tbunker.HUMnar1 != null)
                        sb_update_bunker.Append(" HUMnar1 = " + tbunker.HUMnar1 + ",");
                    if (tbunker.Tin1 != null)
                        sb_update_bunker.Append(" Tin1 = " + tbunker.Tin1 + ",");                  
                    if (tbunker.HUMin1 != null)
                        sb_update_bunker.Append(" HUMin1 = " + tbunker.HUMin1 + ",");                    
                    if (tbunker.Gas != null)
                        sb_update_bunker.Append(" Gas = " + tbunker.Gas + ",");                 
                    if (tbunker.Luk != null)
                        sb_update_bunker.Append(" Luk = " + tbunker.Luk + ",");                 
                    if (tbunker.Fire != null)
                        sb_update_bunker.Append(" Fire = " + tbunker.Fire + ",");               
                    if (tbunker.Water1 != null)
                        sb_update_bunker.Append(" Water1 = " + tbunker.Water1 + ",");              
                    if (tbunker.Water2 != null)
                        sb_update_bunker.Append(" Water2 = " + tbunker.Water2 + ",");
                    if (tbunker.AkkBunker != null)
                        sb_update_bunker.Append(" AkkBunker = " + tbunker.AkkBunker + ",");
                    str_update_bunker = sb_update_bunker.ToString();
                    str_update_bunker = str_update_bunker.Remove(str_update_bunker.Length - 1);
                    str_update_bunker += " WHERE object_name = \'" + tbunker.object_name + "\'";

                    using (SqlCommand cmd = new SqlCommand(str_update_bunker, con))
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
                update_isProcessed = "UPDATE tbunker SET isProcessed = 1 WHERE id = " + tbunker.id;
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