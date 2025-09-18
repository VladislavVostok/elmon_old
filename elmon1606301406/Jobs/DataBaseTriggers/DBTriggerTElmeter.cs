using System;
using elmon1606301406.Models;
using Quartz;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.Collections.Generic;

namespace elmon1606301406.Jobs.DataBaseTriggers
{
    public class DBTriggerTElmeter : IJob
    {
        private Telmeter temeter = new Telmeter();
        private Belmeter belmeter = new Belmeter();
        private List<MetricsMessages> listMetricsMessages = new List<MetricsMessages>();
        MetricsMessages metricsMessages;
        private string insert_into_massage = "INSERT INTO messages (mes_text, mes_type, status_id, object_name, DT, DT_LastEvent) VALUES (@mes_text, @mes_type, @status_id, @object_name, @DT, @DT_LastEvent);";
        private string update_isProcessed;
        private DateTime DT_LastTimeMessages;

        public async Task Execute(IJobExecutionContext context)
        {
            /*Создаём объект для значений строки метрики по telmeter*/
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT TOP(1) object_name, DT, MetID, MetVa, MetVb, MetVc, MetVmaxa, MetVmaxb, MetVmaxc, MetVmina, MetVminb, MetVminc, MetIa, MetIb, MetIc, MetImaxa, MetImaxb, MetImaxc, MetImina, MetIminb, MetIminc, MetPwra, MetPwrb, MetPwrc, MetStatea, MetStateb, MetStatec, id, isProcessed FROM telmeter WHERE isProcessed = 0", con))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            temeter.object_name = reader.GetValue(0).ToString().Trim();
                            temeter.DT = reader.GetDateTime(1);
                            temeter.MetID = reader.GetInt32(2);
                            temeter.MetUa = (float)reader.GetDouble(3);                           
                            temeter.MetUb = (float)reader.GetDouble(4);
                            temeter.MetUc = (float)reader.GetDouble(5);
                            temeter.MetUmaxa = (float)reader.GetDouble(6);
                            temeter.MetUmaxb = (float)reader.GetDouble(7);
                            temeter.MetUmaxc = (float)reader.GetDouble(8);
                            temeter.MetUmina = (float)reader.GetDouble(9);
                            temeter.MetUminb = (float)reader.GetDouble(10);
                            temeter.MetUminc = (float)reader.GetDouble(11);
                            temeter.MetIa = (float)reader.GetDouble(12);
                            temeter.MetIb = (float)reader.GetDouble(13);
                            temeter.MetIc = (float)reader.GetDouble(14);
                            temeter.MetImaxa = (float)reader.GetDouble(15);
                            temeter.MetImaxb = (float)reader.GetDouble(16);
                            temeter.MetImaxc = (float)reader.GetDouble(17);
                            temeter.MetImina = (float)reader.GetDouble(18);
                            temeter.MetIminb = (float)reader.GetDouble(19);
                            temeter.MetIminc = (float)reader.GetDouble(20);
                            temeter.MetPwra = (float)reader.GetDouble(21);
                            temeter.MetPwrb = (float)reader.GetDouble(22);
                            temeter.MetPwrc = (float)reader.GetDouble(23);
                            temeter.MetStatea = reader.GetInt32(24);
                            temeter.MetStateb = reader.GetInt32(25);
                            temeter.MetStatec = reader.GetInt32(26);
                            temeter.id = reader.GetInt32(27);
                            temeter.isProcessed = reader.GetInt32(28);
                        }
                    }
                }
                con.Close();
            }

            if (temeter.id != 0) { 
                /*Помечаем строку как обработанную*/
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                {
                    con.Open();
                    update_isProcessed = "UPDATE telmeter SET isProcessed = 1 WHERE id = " + temeter.id;
                    using (SqlCommand cmd = new SqlCommand(update_isProcessed, con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }
                    con.Close();
                }
        }
       
            /*Получаем данные по граничным значениям для аварии*/
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT object_name, min_MetU, min_MetI, min_MetPwr, max_MetU, max_MetI, max_MetPwr FROM belmeter WHERE object_name = \'" + temeter.object_name + "\' and mes_type = 0", con))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            belmeter.object_name = reader.GetValue(0).ToString();
                            belmeter.min_MetU_0 = reader.GetInt32(1);
                            belmeter.min_MetI_0 = reader.GetInt32(2);
                            belmeter.min_MetPwr_0 = reader.GetInt32(3);
                            belmeter.max_MetU_0 = reader.GetInt32(4);
                            belmeter.max_MetI_0 = reader.GetInt32(5);
                            belmeter.max_MetPwr_0 = reader.GetInt32(6);
                        }
                    }
                }
                con.Close();
            }

            /*Получаем данные по граничным значениям для предупреждения*/
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT object_name, min_MetU, min_MetI, min_MetPwr, max_MetU, max_MetI, max_MetPwr FROM belmeter WHERE object_name = \'" + temeter.object_name + "\' and mes_type = 1", con))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            belmeter.object_name = reader.GetValue(0).ToString();
                            belmeter.min_MetU_1 = reader.GetInt32(1);
                            belmeter.min_MetI_1 = reader.GetInt32(2);
                            belmeter.min_MetPwr_1 = reader.GetInt32(3);
                            belmeter.max_MetU_1 = reader.GetInt32(4);
                            belmeter.max_MetI_1 = reader.GetInt32(5);
                            belmeter.max_MetPwr_1 = reader.GetInt32(6);
                        }
                    }
                    con.Close();
                }
            }

            /*Блок проверки значачений и выполнение действий по работе с сообщениями*/
            if (Convert.ToInt32(temeter.MetUa) < belmeter.min_MetU_0)
            {
                string mes_text = "Авария. Значение напряжения фазы A ниже порогового значения (" + belmeter.min_MetU_0 + ")";
                int mes_type = 0;
                int class_id = 1;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (Convert.ToDouble(temeter.MetUa) > belmeter.max_MetU_0)
            {
                string mes_text = "Авария. Значение напряжения фазы A выше порогового значения (" + belmeter.max_MetU_0 + ")";
                int mes_type = 0;
                int class_id = 2;
                createrMessages(mes_text, mes_type, class_id);
            }

            if (Convert.ToInt32(temeter.MetUb) < belmeter.min_MetU_0)
            {
                string mes_text = "Авария. Значение напряжения фазы B ниже порогового значения (" + belmeter.min_MetU_0 + ")";
                int mes_type = 0;
                int class_id = 3;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (Convert.ToInt32(temeter.MetUb) > belmeter.max_MetU_0)
            {
                string mes_text = "Авария. Значение напряжения фазы B выше порогового значения (" + belmeter.max_MetU_0 + ")";
                int mes_type = 0;
                int class_id = 4;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (Convert.ToInt32(temeter.MetUc) < belmeter.min_MetU_0)
            {
                string mes_text = "Авария. Значение напряжения фазы C ниже порогового значения (" + belmeter.min_MetU_0 + ")";
                int mes_type = 0;
                int class_id = 5;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (Convert.ToInt32(temeter.MetUc) > belmeter.max_MetU_0)
            {
                string mes_text = "Авария. Значение напряжения фазы C выше порогового значения (" + belmeter.max_MetU_0 + ")";
                int mes_type = 0;
                int class_id = 6;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (Convert.ToInt32(temeter.MetUa) < belmeter.min_MetU_1)
            {
                string mes_text = "Предупреждение. Значение напряжения фазы A ниже порогового значения (" + belmeter.min_MetU_1 + ")";
                int mes_type = 1;
                int class_id = 7;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (Convert.ToInt32(temeter.MetUa) > belmeter.max_MetU_1)
            {
                string mes_text = "Предупреждение. Значение напряжения фазы A выше порогового значения (" + belmeter.max_MetU_1 + ")";
                int mes_type = 1;
                int class_id = 8;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (Convert.ToInt32(temeter.MetUb) < belmeter.min_MetU_1)
            {
                string mes_text = "Предупреждение. Значение напряжения фазы B ниже порогового значения (" + belmeter.min_MetU_1 + ")";
                int mes_type = 1;
                int class_id = 9;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (Convert.ToInt32(temeter.MetUb) > belmeter.max_MetU_1)
            {
                string mes_text = "Предупреждение. Значение напряжения фазы B выше порогового значения (" + belmeter.max_MetU_1 + ")";
                int mes_type = 1;
                int class_id = 10;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (Convert.ToInt32(temeter.MetUc) < belmeter.min_MetU_1)
            {
                string mes_text = "Предупреждение. Значение напряжения фазы C ниже порогового значения (" + belmeter.min_MetU_1 + ")";
                int mes_type = 1;
                int class_id = 11;

                createrMessages(mes_text, mes_type, class_id);
            }

            if (Convert.ToInt32(temeter.MetUc) > belmeter.max_MetU_1)
            {
                string mes_text = "Предупреждение. Значение напряжения фазы C выше порогового значения (" + belmeter.max_MetU_1 + ")";
                int mes_type = 1;
                int class_id = 12;

                createrMessages(mes_text, mes_type, class_id);
            }

            await Task.Delay(1);
        }

        /*Метод для обновления или создания сообщения в message c передаваемым текстом и типом ошибки*/
        private void createrMessages(string mes_text, int mes_type, int class_id)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT object_name, DT, status_id, class_id, id FROM messages WHERE object_name = \'" + temeter.object_name + "\' and status_id == 10 and class_id = "+ class_id + "ORDER BY id DESC", con))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();
                    
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            metricsMessages = new MetricsMessages();
                            metricsMessages.object_name = reader.GetValue(0).ToString().Trim();
                            metricsMessages.DT = reader.GetDateTime(1);
                            metricsMessages.status_id = reader.GetInt32(2);
                            metricsMessages.class_id = reader.GetInt32(3);
                            metricsMessages.id = reader.GetInt32(4);
                        }
                    }
                    con.Close();
                }
            }

            if (metricsMessages.id == 0)
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(insert_into_massage, con))
                    {
                        cmd.Parameters.Add("@mes_text", SqlDbType.NChar, 1024).Value = mes_text;
                        cmd.Parameters.Add("@mes_type", SqlDbType.Int).Value = mes_type;
                        cmd.Parameters.Add("@status_id", SqlDbType.Int).Value = 10;
                        cmd.Parameters.Add("@object_name", SqlDbType.NChar, 50).Value = temeter.object_name;
                        cmd.Parameters.Add("@DT", SqlDbType.DateTime).Value = temeter.DT;
                        cmd.Parameters.Add("@DT_LastEvent", SqlDbType.DateTime).Value = temeter.DT;
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }
                    con.Close();
                }
            }
            else {
                DT_LastTimeMessages = DateTime.Now;
                DT_LastTimeMessages = DT_LastTimeMessages.AddMinutes(180);
                var now = DT_LastTimeMessages.ToString("yyyy-MM-dd HH:mm:ss");

                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE messages SET DT_LastEvent = \'" + now + "\' WHERE id = " + metricsMessages.id, con))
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