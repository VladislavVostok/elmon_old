using Quartz;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Threading.Tasks;
using System.Diagnostics;
using elmon1606301406.Models;
using System;
using System.Text;

namespace elmon1606301406.Jobs.DataBaseTrigger
{
    public class ClearTriggerNULL : IJob
    {
        private Tbunker_kond tbunker_kond = new Tbunker_kond();
        private Tsecurity tsecurity = new Tsecurity();
        private Tcontroller tcontroller = new Tcontroller();
        public async Task Execute(IJobExecutionContext context)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("DELETE FROM tbunker WHERE Tnar1 is null", con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                }
                con.Close();
            }

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("DELETE FROM tcontrol WHERE PozharAvto is null and isSettings is null", con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                }
                con.Close();
            }

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("DELETE FROM tbunker_kond WHERE TKondin1 is null", con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                }
                con.Close();
            }

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("DELETE FROM tset_up WHERE Tcon is null", con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                }
                con.Close();
            }

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("DELETE FROM tsecurity WHERE Door is null", con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                }
                con.Close();
            }

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("DELETE FROM tcontroller WHERE GSM is null", con))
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