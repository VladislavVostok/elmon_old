using System;
using Quartz;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using elmon1606301406.Models;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Text;

namespace elmon1606301406.Jobs.DataBaseTriggers
{
    public class DBTriggerTBunker_kond : IJob
    {
        private Tbunker_kond tbunker_kond = new Tbunker_kond();
        StringBuilder sb_bunker_kond = new StringBuilder();
        private string str_update_bunker;
        private string update_isProcessed;

        public async Task Execute(IJobExecutionContext context)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {

                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT TOP(1) object_name, DT, EventProcessedUtcTime, TKondin1, HUMkondin1, TKondout1, HUMkondout1, TKondin2, HUMkondin2, TKondout2, HUMkondout2, KondStat1, KondStat2, Obogrev1, Obogrev2, id, isProcessed FROM tbunker_kond WHERE isProcessed = 0 ORDER BY id", con))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            tbunker_kond.object_name = reader.GetValue(0).ToString().Trim();
                            tbunker_kond.DT = reader.GetDateTime(1);
                            tbunker_kond.EventProcessedUtcTime = reader.GetDateTime(2);
                            tbunker_kond.TKondin1 = reader.GetValue(3).ToString().Replace(',', '.');
                            tbunker_kond.HUMkondin1 = reader.GetValue(4).ToString().Replace(',', '.');
                            tbunker_kond.TKondout1 = reader.GetValue(5).ToString().Replace(',', '.');
                            tbunker_kond.HUMkondout1 = reader.GetValue(6).ToString().Replace(',', '.');
                            tbunker_kond.TKondin2 = reader.GetValue(7).ToString().Replace(',', '.');
                            tbunker_kond.HUMkondin2 = reader.GetValue(8).ToString().Replace(',', '.');
                            tbunker_kond.TKondout2 = reader.GetValue(9).ToString().Replace(',', '.');
                            tbunker_kond.HUMkondout2 = reader.GetValue(10).ToString().Replace(',', '.');
                            tbunker_kond.KondStat1 = reader.GetValue(11).ToString();
                            tbunker_kond.KondStat2 = reader.GetValue(12).ToString();
                            tbunker_kond.Obogrev1 = reader.GetValue(13).ToString();
                            tbunker_kond.Obogrev2 = reader.GetValue(14).ToString();
                            tbunker_kond.id = Convert.ToInt32(reader.GetValue(15));
                            tbunker_kond.isProcessed = Convert.ToInt32(reader.GetValue(16));
                        }
                    }
                }
                con.Close();
            }

            if (tbunker_kond.TKondin1 != "" || tbunker_kond.HUMkondin1 != "" || tbunker_kond.TKondout1 != "" || tbunker_kond.HUMkondout1 != "" || tbunker_kond.TKondin2 != "" || tbunker_kond.HUMkondin2 != "" || tbunker_kond.TKondout2 != "" || tbunker_kond.HUMkondout2 != "" || tbunker_kond.KondStat1 != "" || tbunker_kond.KondStat2 != "" || tbunker_kond.Obogrev1 != "" || tbunker_kond.Obogrev2 != "") {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                {
                    con.Open();

                    sb_bunker_kond.Append("UPDATE bunker SET");
                    if (tbunker_kond.TKondin1 != "")
                        sb_bunker_kond.Append(" TKondin1 = " + tbunker_kond.TKondin1 + ",");

                    if (tbunker_kond.HUMkondin1 != "")
                        sb_bunker_kond.Append(" HUMkondin1 = " + tbunker_kond.HUMkondin1 + ",");

                    if (tbunker_kond.TKondout1 != "")
                        sb_bunker_kond.Append(" TKondout1 = " + tbunker_kond.TKondout1 + ",");

                    if (tbunker_kond.HUMkondout1 != "")
                        sb_bunker_kond.Append(" HUMkondout1 = " + tbunker_kond.HUMkondout1 + ",");

                    if (tbunker_kond.TKondin2 != "")
                        sb_bunker_kond.Append(" TKondin2 = " + tbunker_kond.TKondin2 + ",");

                    if (tbunker_kond.HUMkondin2 != "")
                        sb_bunker_kond.Append(" HUMkondin2 = " + tbunker_kond.HUMkondin2 + ",");

                    if (tbunker_kond.TKondout2 != "")
                        sb_bunker_kond.Append(" TKondout2 = " + tbunker_kond.TKondout2 + ",");

                    if (tbunker_kond.HUMkondout2 != "")
                        sb_bunker_kond.Append(" HUMkondout2 = " + tbunker_kond.HUMkondout2 + ",");

                    if (tbunker_kond.KondStat1 != "")
                        sb_bunker_kond.Append(" KondStat1 = " + tbunker_kond.KondStat1 + ",");

                    if (tbunker_kond.KondStat2 != "")
                        sb_bunker_kond.Append(" KondStat2 = " + tbunker_kond.KondStat2 + ",");

                    if (tbunker_kond.Obogrev1 != "")
                        sb_bunker_kond.Append(" Obogrev1 = " + tbunker_kond.Obogrev1 + ",");

                    if (tbunker_kond.Obogrev2 != "")
                        sb_bunker_kond.Append(" Obogrev2 = " + tbunker_kond.Obogrev2 + ",");

                    str_update_bunker = sb_bunker_kond.ToString();
                    str_update_bunker = str_update_bunker.Remove(str_update_bunker.Length - 1);
                    str_update_bunker += " WHERE object_name = \'" + tbunker_kond.object_name + "\'";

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
                update_isProcessed = "UPDATE tbunker_kond SET isProcessed = 1 WHERE id = " + tbunker_kond.id;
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