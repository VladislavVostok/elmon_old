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
    public class DBTriggerTSetUp : IJob
    {
        private Tset_up set_up = new Tset_up();
        private StringBuilder sb_update_devices = new StringBuilder();
        private StringBuilder sb_update_bunker = new StringBuilder();
        private StringBuilder sb_update_belmeter_emerg = new StringBuilder();
        private StringBuilder sb_update_belmeter_warn = new StringBuilder();
        private StringBuilder sb_update_bpower_emerg = new StringBuilder();
        private StringBuilder sb_update_bpower_warn = new StringBuilder();
        private StringBuilder sb_update_bverticality_emerg = new StringBuilder();
        private StringBuilder sb_update_bverticality_warn = new StringBuilder();
        private string update_isProcessed;

        public async Task Execute(IJobExecutionContext context)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT TOP(1) object_name, DT, EventProcessedUtcTime, Tcon, TconEmerg, MetTcon, MetTconWarn, UEmergMin, UEmergMax, UWarnMin, UWarnMax, VertTcon, VertEmergMin, VertEmergMax, VertWarnMin, VertWarnMax, AddrBro1, AddrBro2, PwrEmergMin, PwrEmergMax, PwrWarnMin, PwrWarnMax, IEmergMin, IEmergMax, IWarnMin, IWarnMax, LeakEmergMax, LeakWarnMax, UInEmergMin, UInEmergMax, UOutEmergMin, UOutEmergMax, UOutWarnMin, UOutWarnMax, UInWarnMin, UInWarnMax, KondTDelt, KondTAnaliz, ObogrevTon, GazPorog, id, isProcessed, isSettings  FROM tset_up WHERE isProcessed = 0 ORDER BY id", con))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            set_up.object_name = reader.GetValue(0).ToString().Trim();
                            set_up.DT = reader.GetDateTime(1);
                            set_up.EventProcessedUtcTime = reader.GetDateTime(2);
                            set_up.Tcon = reader.GetValue(3).ToString();
                            set_up.TconEmerg = reader.GetValue(4).ToString();
                            set_up.MetTcon = reader.GetValue(5).ToString();
                            set_up.MetTconWarn = reader.GetValue(6).ToString();
                            set_up.UEmergMin = reader.GetValue(7).ToString();
                            set_up.UEmergMax = reader.GetValue(8).ToString();
                            set_up.UWarnMin = reader.GetValue(9).ToString();
                            set_up.UWarnMax = reader.GetValue(10).ToString();
                            set_up.VertTcon = reader.GetValue(11).ToString();
                            set_up.VertEmergMin = reader.GetValue(12).ToString();
                            set_up.VertEmergMax = reader.GetValue(13).ToString();
                            set_up.VertWarnMin = reader.GetValue(14).ToString();
                            set_up.VertWarnMax = reader.GetValue(15).ToString();
                            set_up.AddrBro1 = reader.GetValue(16).ToString().Trim();
                            set_up.AddrBro2 = reader.GetValue(17).ToString().Trim();
                            set_up.PwrEmergMin = reader.GetValue(18).ToString();
                            set_up.PwrEmergMax = reader.GetValue(19).ToString();
                            set_up.PwrWarnMin = reader.GetValue(20).ToString();
                            set_up.PwrWarnMax = reader.GetValue(21).ToString();
                            set_up.IEmergMin = reader.GetValue(22).ToString();
                            set_up.IEmergMax = reader.GetValue(23).ToString();
                            set_up.IWarnMin = reader.GetValue(24).ToString();
                            set_up.IWarnMax = reader.GetValue(25).ToString();
                            set_up.LeakEmergMax = reader.GetValue(26).ToString();
                            set_up.LeakWarnMax = reader.GetValue(27).ToString();
                            set_up.UInEmergMin = reader.GetValue(28).ToString();
                            set_up.UInEmergMax = reader.GetValue(29).ToString();
                            set_up.UOutEmergMin = reader.GetValue(30).ToString();
                            set_up.UOutEmergMax = reader.GetValue(31).ToString();
                            set_up.UOutWarnMin = reader.GetValue(32).ToString();
                            set_up.UOutWarnMax = reader.GetValue(33).ToString();
                            set_up.UInWarnMin = reader.GetValue(34).ToString();
                            set_up.UInWarnMax = reader.GetValue(35).ToString();
                            set_up.KondTDelt = reader.GetValue(36).ToString();
                            set_up.KondTAnaliz = reader.GetValue(37).ToString();
                            set_up.ObogrevTon = reader.GetValue(38).ToString();
                            set_up.GazPorog = reader.GetValue(39).ToString();
                            set_up.id = reader.GetInt32(40);
                            set_up.isProcessed = reader.GetInt32(41);
                            set_up.isSettings = reader.GetInt32(42);
                        }
                    }
                }
                con.Close();
            }

            if (set_up.isSettings == 1 && set_up.isProcessed == 0)
            {

                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                {
                    con.Open();
                    update_isProcessed = "UPDATE tset_up SET isProcessed = 1 WHERE id = " + set_up.id;
                    using (SqlCommand cmd = new SqlCommand(update_isProcessed, con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }
                    con.Close();
                }


                if (set_up.Tcon != "" || set_up.TconEmerg != "" || set_up.MetTcon != "" || set_up.MetTconWarn != "" || set_up.VertTcon != "" || set_up.AddrBro1 != "" || set_up.AddrBro2 != "")
                {
                    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                    {
                        con.Open();

                        sb_update_devices.Append("UPDATE devices SET ");

                        if (set_up.Tcon != "" && set_up.TconEmerg == "" && set_up.MetTcon == "" && set_up.MetTconWarn == "" && set_up.VertTcon == "" && set_up.AddrBro1 == "" && set_up.AddrBro2 == "")
                            sb_update_devices.Append(" Tcon = " + set_up.Tcon);
                        else if (set_up.Tcon != "")
                            sb_update_devices.Append(" Tcon = " + set_up.Tcon + ",");

                        if (set_up.TconEmerg != "" && set_up.MetTcon == "" && set_up.MetTconWarn == "" && set_up.VertTcon == "" && set_up.AddrBro1 == "" && set_up.AddrBro2 == "")
                            sb_update_devices.Append(" TconEmerg = " + set_up.TconEmerg);
                        else if (set_up.TconEmerg != "")
                            sb_update_devices.Append(" TconEmerg = " + set_up.TconEmerg + ",");

                        if (set_up.MetTcon != "" && set_up.MetTconWarn == "" && set_up.VertTcon == "" && set_up.AddrBro1 == "" && set_up.AddrBro2 == "")
                            sb_update_devices.Append(" MetTcon = " + set_up.MetTcon);
                        else if (set_up.MetTcon != "")
                            sb_update_devices.Append(" MetTcon = " + set_up.MetTcon + ",");

                        if (set_up.MetTconWarn == "" && set_up.VertTcon == "" && set_up.AddrBro1 == "" && set_up.AddrBro2 == "")
                            sb_update_devices.Append(" MetTconWarn = " + set_up.MetTconWarn);
                        else if (set_up.MetTconWarn != "")
                            sb_update_devices.Append(" MetTconWarn = " + set_up.MetTconWarn + ",");

                        if (set_up.VertTcon != "" && set_up.AddrBro1 == "" && set_up.AddrBro2 == "")
                            sb_update_devices.Append(" VertTcon = " + set_up.VertTcon);
                        else if (set_up.VertTcon != "")
                            sb_update_devices.Append(" VertTcon = " + set_up.VertTcon + ",");

                        if (set_up.AddrBro1 != "" && set_up.AddrBro2 == "")
                            sb_update_devices.Append(" AddrBro1 = " + set_up.AddrBro1);
                        else if (set_up.AddrBro1 != "")
                            sb_update_devices.Append(" AddrBro1 = \'" + set_up.AddrBro1 + "\',");

                        if (set_up.AddrBro2 != "")
                            sb_update_devices.Append(" AddrBro2 = \'" + set_up.AddrBro2 + "\'");

                        sb_update_devices.Append(" WHERE object_name = \'" + set_up.object_name + "\'");

                        using (SqlCommand cmd = new SqlCommand(sb_update_devices.ToString(), con))
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.ExecuteNonQuery();
                        }

                        con.Close();
                    }
                }
                if (set_up.KondTDelt != "" || set_up.KondTAnaliz != "" || set_up.ObogrevTon != "" || set_up.GazPorog != "")
                {
                    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                    {
                        con.Open();
                        sb_update_bunker.Append("UPDATE bunker SET");
                        if (set_up.KondTDelt != "" && set_up.KondTAnaliz == "" && set_up.ObogrevTon == "" && set_up.GazPorog == "")
                            sb_update_bunker.Append(" KondTDelt = " + set_up.KondTDelt);
                        else if (set_up.KondTDelt != "")
                            sb_update_bunker.Append(" KondTDelt = " + set_up.KondTDelt + ",");

                        if (set_up.KondTAnaliz != "" && set_up.ObogrevTon == "" && set_up.GazPorog == "")
                            sb_update_bunker.Append(" KondTAnaliz = " + set_up.KondTAnaliz);
                        else if (set_up.KondTAnaliz != "")
                            sb_update_bunker.Append(" KondTAnaliz = " + set_up.KondTAnaliz + ",");

                        if (set_up.ObogrevTon != "" && set_up.GazPorog == "")
                            sb_update_bunker.Append(" ObogrevTon = " + set_up.ObogrevTon);
                        else if (set_up.ObogrevTon != "")
                            sb_update_bunker.Append(" ObogrevTon = " + set_up.ObogrevTon + ",");

                        if (set_up.GazPorog != "")
                            sb_update_bunker.Append(" GazPorog = " + set_up.GazPorog);

                        sb_update_bunker.Append(" WHERE object_name = \'" + set_up.object_name + "\'");

                        using (SqlCommand cmd = new SqlCommand(sb_update_bunker.ToString(), con))
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.ExecuteNonQuery();
                        }

                        con.Close();
                    }
                }

                if (set_up.UEmergMin != "" || set_up.UEmergMax != "" || set_up.IEmergMin != "" || set_up.IEmergMax != "" || set_up.PwrEmergMin != "" || set_up.PwrEmergMax != "")
                {
                    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                    {
                        con.Open();
                        sb_update_belmeter_emerg.Append("UPDATE belmeter SET ");

                        if (set_up.UEmergMin != "" && set_up.UEmergMax == "" && set_up.IEmergMin == "" && set_up.IEmergMax == "" && set_up.PwrEmergMin == "" && set_up.PwrEmergMax == "")
                            sb_update_belmeter_emerg.Append(" min_MetU = " + set_up.UEmergMin);
                        else if (set_up.UEmergMin != "")
                            sb_update_belmeter_emerg.Append(" min_MetU = " + set_up.UEmergMin + ",");

                        if (set_up.UEmergMax != "" && set_up.IEmergMin == "" && set_up.IEmergMax == "" && set_up.PwrEmergMin == "" && set_up.PwrEmergMax == "")
                            sb_update_belmeter_emerg.Append(" max_MetU = " + set_up.UEmergMax);
                        else if (set_up.UEmergMax != "")
                            sb_update_belmeter_emerg.Append(" max_MetU = " + set_up.UEmergMax + ",");

                        if (set_up.IEmergMin != "" && set_up.IEmergMax == "" && set_up.PwrEmergMin == "" && set_up.PwrEmergMax == "")
                            sb_update_belmeter_emerg.Append(" min_MetI = " + set_up.IEmergMin);
                        else if (set_up.IEmergMin != "")
                            sb_update_belmeter_emerg.Append(" min_MetI = " + set_up.IEmergMin + ",");

                        if (set_up.IEmergMax != "" && set_up.PwrEmergMin == "" && set_up.PwrEmergMax == "")
                            sb_update_belmeter_emerg.Append(" max_MetI = " + set_up.IEmergMax);
                        else if (set_up.IEmergMax != "")
                            sb_update_belmeter_emerg.Append(" max_MetI = " + set_up.IEmergMax + ",");

                        if (set_up.PwrEmergMin != "" && set_up.PwrEmergMax == "")
                            sb_update_belmeter_emerg.Append(" min_MetPwr = " + set_up.PwrEmergMin);
                        else if (set_up.PwrEmergMin != "")
                            sb_update_belmeter_emerg.Append(" min_MetPwr = " + set_up.PwrEmergMin + ",");

                        if (set_up.PwrEmergMax != "")
                            sb_update_belmeter_emerg.Append(" max_MetPwr = " + set_up.PwrEmergMax);

                        sb_update_belmeter_emerg.Append(" WHERE object_name = \'" + set_up.object_name + "\' and mes_type = 0");

                        using (SqlCommand cmd = new SqlCommand(sb_update_belmeter_emerg.ToString(), con))
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.ExecuteNonQuery();
                        }
                        con.Close();
                    }

                }

                if (set_up.UWarnMin != "" || set_up.UWarnMax != "" || set_up.IWarnMin != "" || set_up.IWarnMax != "" || set_up.PwrWarnMin != "" || set_up.PwrWarnMax != "")
                {
                    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                    {
                        con.Open();

                        sb_update_belmeter_warn.Append("UPDATE belmeter SET ");
                        if (set_up.UWarnMin != "" && set_up.UWarnMax == "" && set_up.IWarnMin == "" && set_up.IWarnMax == "" && set_up.PwrWarnMin == "" && set_up.PwrWarnMax == "")
                            sb_update_belmeter_warn.Append(" min_MetU = " + set_up.UWarnMin);
                        else if (set_up.UWarnMin != "")
                            sb_update_belmeter_warn.Append(" min_MetU = " + set_up.UWarnMin + ",");

                        if (set_up.UWarnMax != "" && set_up.IWarnMin == "" && set_up.IWarnMax == "" && set_up.PwrWarnMin == "" && set_up.PwrWarnMax == "")
                            sb_update_belmeter_warn.Append(" max_MetU = " + set_up.UWarnMax);
                        else if (set_up.UWarnMax != "")
                            sb_update_belmeter_warn.Append(" max_MetU = " + set_up.UWarnMax + ",");

                        if (set_up.IWarnMin != "" && set_up.IWarnMax == "" && set_up.PwrWarnMin == "" && set_up.PwrWarnMax == "")
                            sb_update_belmeter_warn.Append(" min_MetI = " + set_up.IWarnMin);
                        else if (set_up.IWarnMin != "")
                            sb_update_belmeter_warn.Append(" min_MetI = " + set_up.IWarnMin + ",");

                        if (set_up.IWarnMax != "" && set_up.PwrWarnMin == "" && set_up.PwrWarnMax == "")
                            sb_update_belmeter_warn.Append(" max_MetI = " + set_up.IWarnMax);
                        else if (set_up.IWarnMax != "")
                            sb_update_belmeter_warn.Append(" max_MetI = " + set_up.IWarnMax + ",");

                        if (set_up.PwrWarnMin != "" && set_up.PwrWarnMax == "")
                            sb_update_belmeter_warn.Append(" min_MetPwr = " + set_up.PwrWarnMin);
                        else if (set_up.PwrWarnMin != "")
                            sb_update_belmeter_warn.Append(" min_MetPwr = " + set_up.PwrWarnMin + ",");

                        if (set_up.PwrWarnMax != "")
                            sb_update_belmeter_warn.Append(" max_MetPwr = " + set_up.PwrWarnMax);

                        sb_update_belmeter_warn.Append(" WHERE object_name = \'" + set_up.object_name + "\' and mes_type = 1");

                        using (SqlCommand cmd = new SqlCommand(sb_update_belmeter_warn.ToString(), con))
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.ExecuteNonQuery();
                        }

                        con.Close();
                    }
                }

                if (set_up.LeakEmergMax != "" || set_up.UInEmergMin != "" || set_up.UInEmergMax != "" || set_up.UOutEmergMin != "" || set_up.UOutEmergMax != "")
                {
                    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                    {
                        con.Open();

                        sb_update_bpower_emerg.Append("UPDATE bpower SET ");

                        if (set_up.LeakEmergMax != "" && set_up.UInEmergMin == "" && set_up.UInEmergMax == "" && set_up.UOutEmergMin == "" && set_up.UOutEmergMax == "")
                            sb_update_bpower_emerg.Append(" max_leak = " + set_up.LeakEmergMax);
                        else if (set_up.LeakEmergMax != "")
                            sb_update_bpower_emerg.Append(" max_leak = " + set_up.LeakEmergMax + ",");

                        if (set_up.UInEmergMin != "" && set_up.UInEmergMax == "" && set_up.UOutEmergMin == "" && set_up.UOutEmergMax == "")
                            sb_update_bpower_emerg.Append(" min_in = " + set_up.UInEmergMin);
                        else if (set_up.UInEmergMin != "")
                            sb_update_bpower_emerg.Append(" min_in = " + set_up.UInEmergMin + ",");

                        if (set_up.UInEmergMax != "" && set_up.UOutEmergMin == "" && set_up.UOutEmergMax == "")
                            sb_update_bpower_emerg.Append(" max_in = " + set_up.UInEmergMax);
                        else if (set_up.UInEmergMax != "")
                            sb_update_bpower_emerg.Append(" max_in = " + set_up.UInEmergMax + ",");

                        if (set_up.UOutEmergMin != "" && set_up.UOutEmergMax == "")
                            sb_update_bpower_emerg.Append(" min_out = " + set_up.UOutEmergMin);
                        else if (set_up.UOutEmergMin != "")
                            sb_update_bpower_emerg.Append(" min_out = " + set_up.UOutEmergMin + ",");

                        if (set_up.UOutEmergMax != "")
                            sb_update_bpower_emerg.Append(" max_out = " + set_up.UOutEmergMax);

                        sb_update_bpower_emerg.Append(" WHERE object_name = \'" + set_up.object_name + "\' and mes_type = 0");

                        using (SqlCommand cmd = new SqlCommand(sb_update_bpower_emerg.ToString(), con))
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.ExecuteNonQuery();
                        }
                        con.Close();
                    }
                }

                if (set_up.LeakWarnMax != "" || set_up.UInWarnMin != "" || set_up.UInWarnMax != "" || set_up.UOutWarnMin != "" || set_up.UOutWarnMax != "")
                {
                    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                    {
                        con.Open();

                        sb_update_bpower_warn.Append("UPDATE bpower SET ");

                        if (set_up.LeakWarnMax != "" && set_up.UInWarnMin == "" && set_up.UInWarnMax == "" && set_up.UOutWarnMin == "" && set_up.UOutWarnMax == "")
                            sb_update_bpower_warn.Append(" max_leak = " + set_up.LeakWarnMax);
                        else if (set_up.LeakWarnMax != "")
                            sb_update_bpower_warn.Append(" max_leak = " + set_up.LeakWarnMax + ",");

                        if (set_up.UInWarnMin != "" && set_up.UInWarnMax == "" && set_up.UOutWarnMin == "" && set_up.UOutWarnMax == "")
                            sb_update_bpower_warn.Append(" min_in = " + set_up.UInWarnMin);
                        else if (set_up.UInWarnMin != "")
                            sb_update_bpower_warn.Append(" min_in = " + set_up.UInWarnMin + ",");

                        if (set_up.UInWarnMax != "" && set_up.UOutWarnMin == "" && set_up.UOutWarnMax == "")
                            sb_update_bpower_warn.Append(" max_in = " + set_up.UInWarnMax);
                        else if (set_up.UInWarnMax != "")
                            sb_update_bpower_warn.Append(" max_in = " + set_up.UInWarnMax + ",");

                        if (set_up.UOutWarnMin != "" && set_up.UOutWarnMax == "")
                            sb_update_bpower_warn.Append(" min_out = " + set_up.UOutWarnMin);
                        else if (set_up.UOutWarnMin != "")
                            sb_update_bpower_warn.Append(" min_out = " + set_up.UOutWarnMin + ",");

                        if (set_up.UOutWarnMax != "")
                            sb_update_bpower_warn.Append(" max_out = " + set_up.UOutWarnMax);
                        else if (set_up.UOutWarnMax != "")
                            sb_update_bpower_warn.Append(" max_out = " + set_up.UOutWarnMax + ",");

                        sb_update_bpower_warn.Append(" WHERE object_name = \'" + set_up.object_name + "\' and mes_type = 1");

                        using (SqlCommand cmd = new SqlCommand(sb_update_bpower_warn.ToString(), con))
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.ExecuteNonQuery();
                        }
                        con.Close();
                    }
                }

                if (set_up.VertEmergMin != "" || set_up.VertEmergMax != "")
                {
                    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                    {
                        con.Open();

                        sb_update_bverticality_emerg.Append("UPDATE bverticality SET");

                        if (set_up.VertEmergMin != "" && set_up.VertEmergMax == "")
                            sb_update_bverticality_emerg.Append(" max_leak = " + set_up.VertEmergMin);
                        else if (set_up.VertEmergMin != "")
                            sb_update_bverticality_emerg.Append(" min_Vert = " + set_up.VertEmergMin + ",");

                        if (set_up.VertEmergMax != "")
                            sb_update_bverticality_emerg.Append(" max_Vert = " + set_up.VertEmergMax);

                        sb_update_bverticality_emerg.Append(" WHERE object_name = \'" + set_up.object_name + "\' and mes_type = 0");

                        using (SqlCommand cmd = new SqlCommand(sb_update_bverticality_emerg.ToString(), con))
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.ExecuteNonQuery();
                        }
                        con.Close();
                    }
                }
                if (set_up.VertWarnMin != "" || set_up.VertWarnMax != "")
                {
                    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                    {

                        con.Open();

                        sb_update_bverticality_warn.Append("UPDATE bverticality SET ");

                        if (set_up.VertWarnMin != "" && set_up.VertWarnMax == "")
                            sb_update_bverticality_warn.Append(" min_Vert = " + set_up.VertWarnMin);
                        else if (set_up.VertWarnMin != "")
                            sb_update_bverticality_warn.Append(" min_Vert = " + set_up.VertWarnMin + ",");

                        if (set_up.VertWarnMax != "")
                            sb_update_bverticality_warn.Append(" max_Vert = " + set_up.VertWarnMax);

                        sb_update_bverticality_warn.Append(" WHERE object_name = \'" + set_up.object_name + "\' and mes_type = 1");

                        using (SqlCommand cmd = new SqlCommand(sb_update_bverticality_warn.ToString(), con))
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
}