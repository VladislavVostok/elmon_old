#region Объявление библиотек классов
using Microsoft.PowerBI.Api.Beta;
using Microsoft.PowerBI.Security;
using Microsoft.Rest;
using dev_elmon_test_160704_1709.Models;
using System;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Data;
using System.Data.SqlClient;
using elmon1606301406.Models;
using System.Collections.Generic;
using Microsoft.Azure.Devices;
using System.Text;
#endregion

namespace dev_elmon_test_160704_1709.Controllers
{
    public class HomeController : Controller
    {
        #region Переменные для работы с IoT (Cloud-to-Device)
        static ServiceClient iotserviceClient;
        static string iotconnectionString = "HostName=elmoniothub.azure-devices.net;SharedAccessKeyName=iothubowner;SharedAccessKey=zLZKJ0+EELC1tln+pcmLE8jK76NO85O9fm8LQiWLzjw=";
        static string send_message_object_settings;
        #endregion

        static string send_object_name;
        static string send_email;
        static string send_snmp;
        private StringBuilder send_message_build = new StringBuilder();
        private StringBuilder send_message_to_device = new StringBuilder();
        private StringBuilder update_device = new StringBuilder();

        #region Переменные для работы Power BI
        private readonly string workspaceCollectionName;
        private readonly string workspaceId;
        private readonly string accessKey;
        private readonly string apiUrl;
        private ReportViewModel viewModel;
        #endregion

        private manage_equipment_bunker manage_eq_bunker;


        public HomeController()
        {
            this.workspaceCollectionName = ConfigurationManager.AppSettings["powerbi:WorkspaceCollection"];
            this.workspaceId = ConfigurationManager.AppSettings["powerbi:WorkspaceId"];
            this.accessKey = ConfigurationManager.AppSettings["powerbi:AccessKey"];
            this.apiUrl = ConfigurationManager.AppSettings["powerbi:ApiUrl"];
        }

        #region Блок по управлению отчётами Power BI
        /*******************************/
        /***Блок для отчётов Power BI***/
        /*******************************/
        public async Task<ActionResult> Index()
        {
            var reportId = "d185dbd5-e967-4df1-b1ae-77ddd7bd45d5";   //smbct
            var devToken = PowerBIToken.CreateDevToken(this.workspaceCollectionName, this.workspaceId);
            using (var client = this.CreatePowerBIClient(devToken))
            {
                var reportsResponse = await client.Reports.GetReportsAsync(this.workspaceCollectionName, this.workspaceId);
                var report = reportsResponse.Value.FirstOrDefault(r => r.Id == reportId);
                report.EmbedUrl = report.EmbedUrl + "&language=ru&navContentPaneEnabled=false&filterPaneEnabled=false";
                var embedToken = PowerBIToken.CreateReportEmbedToken(this.workspaceCollectionName, this.workspaceId, report.Id);
                viewModel = new ReportViewModel
                {
                    Report = report,
                    AccessToken = embedToken.Generate(this.accessKey)
                };
                return View(viewModel);
            }
        }

        public async Task<ActionResult> Partial(string name)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT b.object_name, b.PozharAvto, b.Mayak1, b.Mayak2, b.Svet, b.KlimatAvto, b.Nasos1, b.Nasos2, b.Vent1, b.Vent2, b.Zasl1, b.Zasl2, b.Nagrev1, b.Nagrev2, b.Kond1, b.Kond2, d.pusk1_dev  FROM bunker b left join devices d on  b.object_name = d.object_name WHERE b.object_name = '" + name + "'", con)) {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows) {
                        while (reader.Read()) {
                            manage_eq_bunker = new manage_equipment_bunker();
                            manage_eq_bunker.object_name_s = reader.GetValue(0).ToString().Trim();
                            manage_eq_bunker.PozharAvto = reader.GetValue(1).ToString();
                            manage_eq_bunker.Mayak1 = reader.GetValue(2).ToString();
                            manage_eq_bunker.Mayak2 = reader.GetValue(3).ToString();
                            manage_eq_bunker.Svet = reader.GetValue(4).ToString();
                            manage_eq_bunker.KlimatAvto = reader.GetValue(5).ToString();
                            manage_eq_bunker.Nasos1 = reader.GetValue(6).ToString();
                            manage_eq_bunker.Nasos2 = reader.GetValue(7).ToString();
                            manage_eq_bunker.Vent1 = reader.GetValue(8).ToString();
                            manage_eq_bunker.Vent2 = reader.GetValue(9).ToString();
                            manage_eq_bunker.Zasl1 = reader.GetValue(10).ToString();
                            manage_eq_bunker.Zasl2 = reader.GetValue(11).ToString();
                            manage_eq_bunker.Nagrev1 = reader.GetValue(12).ToString();
                            manage_eq_bunker.Nagrev2 = reader.GetValue(13).ToString();
                            manage_eq_bunker.Kond1 = reader.GetValue(14).ToString();
                            manage_eq_bunker.Kond2 = reader.GetValue(15).ToString();
                            manage_eq_bunker.Puskatel1 = reader.GetValue(16).ToString();
                        }
                    }
                }
                con.Close();
            }

            var reportId = "b3919563-859f-4f45-8e67-b91aa42e2697";   //State_equipment   
            var devToken = PowerBIToken.CreateDevToken(this.workspaceCollectionName, this.workspaceId);
            using (var client = this.CreatePowerBIClient(devToken))
            {
                var reportsResponse = await client.Reports.GetReportsAsync(this.workspaceCollectionName, this.workspaceId);
                var report = reportsResponse.Value.FirstOrDefault(r => r.Id == reportId);
                report.EmbedUrl = report.EmbedUrl + "&navContentPaneEnabled=false&language=ru&filterPaneEnabled=false&$filter=devices/object_name%20eq%20'" + name + "'";
                var embedToken = PowerBIToken.CreateReportEmbedToken(this.workspaceCollectionName, this.workspaceId, report.Id);

                manage_eq_bunker.Report = report;
                manage_eq_bunker.AccessToken = embedToken.Generate(this.accessKey);
                manage_eq_bunker.Name = name;

                return View(manage_eq_bunker);
            }
        }

        public async Task<ActionResult> Reports()
        {
            //var reportId = "6fc5377f-3098-439e-ba62-e25e23c1f852";  //otchet
            var reportId = "1c3c777a-093a-4767-bba7-10c0bdff113c";
                    var devToken = PowerBIToken.CreateDevToken(this.workspaceCollectionName, this.workspaceId);
            using (var client = this.CreatePowerBIClient(devToken))
            {
                var reportsResponse = await client.Reports.GetReportsAsync(this.workspaceCollectionName, this.workspaceId);
                var report = reportsResponse.Value.FirstOrDefault(r => r.Id == reportId);
                report.EmbedUrl = report.EmbedUrl + "&language=ru&navContentPaneEnabled=false&filterPaneEnabled=false";
                var embedToken = PowerBIToken.CreateReportEmbedToken(this.workspaceCollectionName, this.workspaceId, report.Id);

                var viewModel = new ReportViewModel
                {
                    Report = report,
                    AccessToken = embedToken.Generate(this.accessKey)
                };

                return View(viewModel);
            }
        }



        /*Отчёт для разных типов: ОДН и Бункер*/


        public async Task<ActionResult> Detail(string name)
        {
            CreateDevice device = new CreateDevice();
          
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT object_name,type_Bunker FROM devices where object_name =\'" + name.Trim() + "\'", conn))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows) {
                        while (reader.Read()) {
                            device.Name = reader.GetValue(0).ToString().Trim();
                            device.type_bunker = reader.GetValue(1).ToString().Trim();
                        }
                    }
                }
                conn.Close();
            }

            if (int.Parse(device.type_bunker) == 1)
            {
                var reportId = "2c1c6c9c-1a03-42e6-8e2a-0b9f29573e21";   //deviceMapForBunker   
                var devToken = PowerBIToken.CreateDevToken(this.workspaceCollectionName, this.workspaceId);
                var viewModel = await createViweModelForTypeBunkerAsync(name, devToken, reportId);
            }

            if (int.Parse(device.type_bunker) == 2)
            {
                var reportId = "0a326e95-d847-410b-a591-717702002bbb";   //deviceMapForODN 
                var devToken = PowerBIToken.CreateDevToken(this.workspaceCollectionName, this.workspaceId);
                viewModel = await createViweModelForTypeBunkerAsync(name, devToken, reportId);               
            }

            return View(viewModel);
        }

        private async Task<ReportViewModel> createViweModelForTypeBunkerAsync(string name, PowerBIToken devToken, string reportId)
        {
            using (var client = this.CreatePowerBIClient(devToken))
            {
                var reportsResponse = await client.Reports.GetReportsAsync(this.workspaceCollectionName, this.workspaceId);
                var report = reportsResponse.Value.FirstOrDefault(r => r.Id == reportId);
                report.EmbedUrl = report.EmbedUrl + "&language=ru";
                var embedToken = PowerBIToken.CreateReportEmbedToken(this.workspaceCollectionName, this.workspaceId, report.Id);

                viewModel = new ReportViewModel
                {
                    Report = report,
                    AccessToken = embedToken.Generate(this.accessKey),
                    Name = name
                };
                return viewModel;
            }
        }

        public async Task<ActionResult> Statistics(string name)
        {
            var reportId = "feb4f785-6f88-4443-97a8-7906dba93370";   //stat
            var devToken = PowerBIToken.CreateDevToken(this.workspaceCollectionName, this.workspaceId);
            using (var client = this.CreatePowerBIClient(devToken))
            {
                var reportsResponse = await client.Reports.GetReportsAsync(this.workspaceCollectionName, this.workspaceId);
                var report = reportsResponse.Value.FirstOrDefault(r => r.Id == reportId);
                report.EmbedUrl = report.EmbedUrl + "&language=ru&navContentPaneEnabled=false&filterPaneEnabled=false&$filter=ForMap/object_name%20eq%20'" + name + "'";
                var embedToken = PowerBIToken.CreateReportEmbedToken(this.workspaceCollectionName, this.workspaceId, report.Id);

                var viewModel = new ReportViewModel
                {
                    Report = report,
                    AccessToken = embedToken.Generate(this.accessKey),
                    Name = name
                };

                return View(viewModel);
            }
        }

        //для power bi
        private IPowerBIClient CreatePowerBIClient(PowerBIToken token)
        {
            var jwt = token.Generate(accessKey);
            var credentials = new TokenCredentials(jwt, "AppToken");
            var client = new PowerBIClient(credentials)
            {
                BaseUri = new Uri(apiUrl)
            };

            return client;
        }
        /**
         * Конец блока Power Bi отчётов  
         */
        #endregion
        #region Блок управления страницей "Управление"
        [HttpPost]
        public ActionResult Partial(manage_equipment_bunker manage_equipment_bunker)
        {
            manage_equipment_bunker.object_name_s = Request.Form["object_name_s"];
            manage_equipment_bunker.Puskatel1 = Request.Form["Puskatel1_s"];
            manage_equipment_bunker.PozharAvto = Request.Form["PozharAvto_s"];
            manage_equipment_bunker.Mayak1 = Request.Form["Mayak1_s"];
            manage_equipment_bunker.Mayak2 = Request.Form["Mayak2_s"];
            manage_equipment_bunker.Svet = Request.Form["Svet_s"];
            manage_equipment_bunker.KlimatAvto = Request.Form["KlimatAvto_s"];
            manage_equipment_bunker.Nasos1 = Request.Form["Nasos1_s"];
            manage_equipment_bunker.Nasos2 = Request.Form["Nasos2_s"];
            manage_equipment_bunker.Vent1 = Request.Form["Vent1_s"];
            manage_equipment_bunker.Vent2 = Request.Form["Vent2_s"];
            manage_equipment_bunker.Zasl1 = Request.Form["Zasl1_s"];
            manage_equipment_bunker.Zasl2 = Request.Form["Zasl2_s"];
            manage_equipment_bunker.Nagrev1 = Request.Form["Nagrev1_s"];
            manage_equipment_bunker.Nagrev2 = Request.Form["Nagrev2_s"];
            manage_equipment_bunker.Kond1 = Request.Form["Kond1_s"];
            manage_equipment_bunker.Kond2 = Request.Form["Kond2_s"];

            send_object_name = manage_equipment_bunker.object_name_s;

            UpdatePuskToCloud(manage_equipment_bunker);

            send_message_to_device.Append("{");
            if (manage_equipment_bunker.Puskatel1 != null)
            {
                if (manage_equipment_bunker.Puskatel1 == "on")
                    send_message_to_device.Append("\"Puskatel1\":1,");
                else if (manage_equipment_bunker.Puskatel1 == "off")
                    send_message_to_device.Append("\"Puskatel1\":0,");
            }
            if (manage_equipment_bunker.PozharAvto != null)
            {
                if (manage_equipment_bunker.PozharAvto == "on")
                    send_message_to_device.Append("\"PozharAvto\":1,");
                else if (manage_equipment_bunker.PozharAvto == "off")
                    send_message_to_device.Append("\"PozharAvto\":0,");
            }
            if (manage_equipment_bunker.Mayak1 != null)
            {
                if (manage_equipment_bunker.Mayak1 == "on")
                    send_message_to_device.Append("\"Mayak1\":1,");
                else if (manage_equipment_bunker.Mayak1 == "off")
                    send_message_to_device.Append("\"Mayak1\":0,");
            }
            if (manage_equipment_bunker.Mayak2 != null)
            {
                if (manage_equipment_bunker.Mayak2 == "on")
                    send_message_to_device.Append("\"Mayak2\":1,");
                else if (manage_equipment_bunker.Mayak2 == "off")
                    send_message_to_device.Append("\"Mayak2\":0,");
            }
            if (manage_equipment_bunker.Svet != null)
            {
                if (manage_equipment_bunker.Svet == "on")
                    send_message_to_device.Append("\"Svet\":1,");
                else if (manage_equipment_bunker.Svet == "off")
                    send_message_to_device.Append("\"Svet\":0,");
            }
            if (manage_equipment_bunker.KlimatAvto != null)
            {
                if (manage_equipment_bunker.KlimatAvto == "on")
                    send_message_to_device.Append("\"KlimatAvto\":1,");
                else if (manage_equipment_bunker.KlimatAvto == "off")
                    send_message_to_device.Append("\"KlimatAvto\":0,");
            }
            if (manage_equipment_bunker.Nasos1 != null)
            {
                if (manage_equipment_bunker.Nasos1 == "on")
                    send_message_to_device.Append("\"Nasos1\":1,");
                else if (manage_equipment_bunker.Nasos1 == "off")
                    send_message_to_device.Append("\"Nasos1\":0,");
            }
            if (manage_equipment_bunker.Nasos2 != null)
            {
                if (manage_equipment_bunker.Nasos2 == "on")
                    send_message_to_device.Append("\"Nasos2\":1,");
                else if (manage_equipment_bunker.Nasos2 == "off")
                    send_message_to_device.Append("\"Nasos2\":0,");
            }
            if (manage_equipment_bunker.Vent1 != null)
            {
                if (manage_equipment_bunker.Vent1 == "on")
                    send_message_to_device.Append("\"Vent1\":1,");
                else if (manage_equipment_bunker.Vent1 == "off")
                    send_message_to_device.Append("\"Vent1\":0,");
            }
            if (manage_equipment_bunker.Vent2 != null)
            {
                if (manage_equipment_bunker.Vent2 == "on")
                    send_message_to_device.Append("\"Vent2\":1,");
                else if (manage_equipment_bunker.Vent2 == "off")
                    send_message_to_device.Append("\"Vent2\":0,");
            }
            if (manage_equipment_bunker.Zasl1 != null)
            {
                if (manage_equipment_bunker.Zasl1 == "on")
                    send_message_to_device.Append("\"Zasl1\":1,");
                else if (manage_equipment_bunker.Zasl1 == "off")
                    send_message_to_device.Append("\"Zasl1\":0,");
            }
            if (manage_equipment_bunker.Zasl2 != null)
            {
                if (manage_equipment_bunker.Zasl2 == "on")
                    send_message_to_device.Append("\"Zasl2\":1,");
                else if (manage_equipment_bunker.Zasl2 == "off")
                    send_message_to_device.Append("\"Zasl2\":0,");
            }
            if (manage_equipment_bunker.Nagrev1 != null)
            {
                if (manage_equipment_bunker.Nagrev1 == "on")
                    send_message_to_device.Append("\"Nagrev1\":1,");
                else if (manage_equipment_bunker.Nagrev1 == "off")
                    send_message_to_device.Append("\"Nagrev1\":0,");
            }
            if (manage_equipment_bunker.Nagrev2 != null)
            {
                if (manage_equipment_bunker.Nagrev2 == "on")
                    send_message_to_device.Append("\"Nagrev2\":1,");
                else if (manage_equipment_bunker.Nagrev2 == "off")
                    send_message_to_device.Append("\"Nagrev2\":0,");
            }
            if (manage_equipment_bunker.Kond1 != null)
            {
                if (manage_equipment_bunker.Kond1 == "on")
                    send_message_to_device.Append("\"Kond1\":1,");
                else if (manage_equipment_bunker.Kond1 == "off")
                    send_message_to_device.Append("\"Kond1\":0,");
            }
            if (manage_equipment_bunker.Kond2 != null)
            {
                if (manage_equipment_bunker.Kond2 == "on")
                    send_message_to_device.Append("\"Kond2\":1,");
                else if (manage_equipment_bunker.Kond2 == "off")
                    send_message_to_device.Append("\"Kond2\":0,");
            }

            send_message_object_settings = send_message_to_device.ToString();
            send_message_object_settings = send_message_object_settings.Remove(send_message_object_settings.Length - 1) + "}";
            System.Threading.ThreadPool.QueueUserWorkItem(a => SendCloudToDeviceMessageManagePower(send_message_object_settings));  //Реализация отправки сообщений на девайс.

            System.Threading.Thread.Sleep(10000);
            manage_equipment_bunker.outputmessage = "Действия для  " + manage_equipment_bunker.object_name_s + " выполнены.";

            return View(manage_equipment_bunker);
        }

        private void SendCloudToDeviceMessageManagePower(string send_message_object_settings)
        {
            iotserviceClient = ServiceClient.CreateFromConnectionString(iotconnectionString);
            var commandMessage = new Microsoft.Azure.Devices.Message(Encoding.ASCII.GetBytes(send_message_object_settings));
            iotserviceClient.SendAsync(send_object_name, commandMessage).Wait();
        }

        // Обновление отправленного на устройство статуса
        private void UpdatePuskToCloud(manage_equipment_bunker manage_equipment_bunker)
        {
            update_device.Append("UPDATE devices SET ");
            if (manage_equipment_bunker.Puskatel1 != null)
            {
                if (manage_equipment_bunker.Puskatel1 == "on")   //devices
                    update_device.Append("pusk1ToD = 1,");
                else if (manage_equipment_bunker.Puskatel1 == "off")
                    update_device.Append("pusk1ToD = 0,");
            }
            if (manage_equipment_bunker.PozharAvto != null)
            {
                if (manage_equipment_bunker.PozharAvto == "on")//bunker
                    update_device.Append("PozharAvtoToD=1,");
                else if (manage_equipment_bunker.PozharAvto == "off")
                    update_device.Append("PozharAvtoToD=0,");
            }
            if (manage_equipment_bunker.Mayak1 != null)
            {
                if (manage_equipment_bunker.Mayak1 == "on")
                    update_device.Append("Mayak1ToD=1,");
                else if (manage_equipment_bunker.Mayak1 == "off")
                    update_device.Append("Mayak1ToD=0,");
            }
            if (manage_equipment_bunker.Mayak2 != null)
            {
                if (manage_equipment_bunker.Mayak2 == "on")
                    update_device.Append("Mayak2ToD=1,");
                else if (manage_equipment_bunker.Mayak2 == "off")
                    update_device.Append("Mayak2ToD=0,");
            }
            if (manage_equipment_bunker.Svet != null)
            {
                if (manage_equipment_bunker.Svet == "on")
                    update_device.Append("SvetToD=1,");
                else if (manage_equipment_bunker.Svet == "off")
                    update_device.Append("SvetToD=0,");
            }
            if (manage_equipment_bunker.KlimatAvto != null)
            {
                if (manage_equipment_bunker.KlimatAvto == "on")
                    update_device.Append("KlimatAvtoToD=1,");
                else if (manage_equipment_bunker.KlimatAvto == "off")
                    update_device.Append("KlimatAvtoToD=0,");
            }
            if (manage_equipment_bunker.Nasos1 != null)
            {
                if (manage_equipment_bunker.Nasos1 == "on")
                    update_device.Append("Nasos1ToD=1,");
                else if (manage_equipment_bunker.Nasos1 == "off")
                    update_device.Append("Nasos1ToD=0,");
            }
            if (manage_equipment_bunker.Nasos2 != null)
            {
                if (manage_equipment_bunker.Nasos2 == "on")
                    update_device.Append("Nasos2ToD=1,");
                else if (manage_equipment_bunker.Nasos2 == "off")
                    update_device.Append("Nasos2ToD=0,");
            }
            if (manage_equipment_bunker.Vent1 != null)
            {
                if (manage_equipment_bunker.Vent1 == "on")
                    update_device.Append("Vent1ToD=1,");
                else if (manage_equipment_bunker.Vent1 == "off")
                    update_device.Append("Vent1ToD=0,");
            }
            if (manage_equipment_bunker.Vent2 != null)
            {
                if (manage_equipment_bunker.Vent2 == "on")
                    update_device.Append("Vent2ToD=1,");
                else if (manage_equipment_bunker.Vent2 == "off")
                    update_device.Append("Vent2ToD=0,");
            }
            if (manage_equipment_bunker.Zasl1 != null)
            {
                if (manage_equipment_bunker.Zasl1 == "on")
                    update_device.Append("Zasl1ToD=1,");
                else if (manage_equipment_bunker.Zasl1 == "off")
                    update_device.Append("Zasl1ToD=0,");
            }
            if (manage_equipment_bunker.Zasl2 != null)
            {
                if (manage_equipment_bunker.Zasl2 == "on")
                    update_device.Append("Zasl2ToD=1,");
                else if (manage_equipment_bunker.Zasl2 == "off")
                    update_device.Append("Zasl2ToD=0,");
            }
            if (manage_equipment_bunker.Nagrev1 != null)
            {
                if (manage_equipment_bunker.Nagrev1 == "on")
                    update_device.Append("Nagrev1ToD=1,");
                else if (manage_equipment_bunker.Nagrev1 == "off")
                    update_device.Append("Nagrev1ToD=0,");
            }
            if (manage_equipment_bunker.Nagrev2 != null)
            {
                if (manage_equipment_bunker.Nagrev2 == "on")
                    update_device.Append("Nagrev2ToD=1,");
                else if (manage_equipment_bunker.Nagrev2 == "off")
                    update_device.Append("Nagrev2ToD=0,");
            }
            if (manage_equipment_bunker.Kond1 != null)
            {
                if (manage_equipment_bunker.Kond1 == "on")
                    update_device.Append("Kond1ToD=1,");
                else if (manage_equipment_bunker.Kond1 == "off")
                    update_device.Append("Kond1ToD=0,");
            }
            if (manage_equipment_bunker.Kond2 != null)
            {
                if (manage_equipment_bunker.Kond2 == "on")
                    update_device.Append("Kond2ToD=1,");
                else if (manage_equipment_bunker.Kond2 == "off")
                    update_device.Append("Kond2ToD=0,");
            }

            string update_device_str = update_device.ToString();
            update_device_str = update_device_str.Remove(update_device_str.Length - 1);
            update_device_str = update_device_str + " WHERE object_name = \'" + manage_equipment_bunker.object_name_s + "\'";

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(update_device_str, conn))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                }
                conn.Close();
            }
        }
        #endregion

        // Изменить статус устройства
        private void Change_status(string status_name, string ID, string name)
        {
            var update_query = "UPDATE messages SET status_id = " + status_name + " WHERE id = " + ID + ";";

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(update_query, conn))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                }
                conn.Close();
            }
        }

        // Добавить комментарий в таблицу с сообщениями
        public void AddCommentOnClose(string object_name, string comment_on_close, string ID)
        {
            var update_query = "UPDATE messages SET comments = \'" + comment_on_close + "\' WHERE id = " + ID;
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(update_query, conn))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                }
                conn.Close();
            }
        }

        // Скрыть сообщение
        private void Hide_this_message(string object_name, string DT, string mes_text, string hidden, string ID)
        {
            var update_query = "UPDATE messages";

            if (hidden == "False")
            {
                update_query += " SET hidden = 0 ";
            }
            else
            {
                update_query += " SET hidden = 1 ";
            }

            update_query += "WHERE ((object_name = '" + object_name + "') AND (id ='" + ID + "'))";

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(update_query, conn))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                }
                conn.Close();
            }
        }

        [HttpPost]
        public ActionResult EditMessageStatus(Message_to_edit editable_message)
        {
            Hide_this_message(editable_message.object_name, editable_message.DT, editable_message.mes_text, editable_message.hidden, editable_message.ID);
            Change_status(editable_message.status_name, editable_message.ID, editable_message.object_name);
            if ((editable_message.comment_on_close != "") || (editable_message.comment_on_close != null))
            {
                AddCommentOnClose(editable_message.object_name, editable_message.comment_on_close, editable_message.ID);
            }

            return RedirectToAction("Events");  
        }

        // Для модальной формы
        public ActionResult EditStatus()
        {
            return PartialView();
        }

        public ActionResult Events(string object_name, string status_name, string hidden, string DT)
        {
            List<elmon1606301406.Models.Message> events = new List<elmon1606301406.Models.Message>();
            var sql_command = "";

            sql_command = "SELECT m.object_name, t.mes_type_name, m.mes_text, m.DT, s.mes_status_name, m.id, m.hidden FROM messages m, messages_status s, messages_type t WHERE ";
            // По умолчанию
            if (String.IsNullOrEmpty(hidden))
            {
                sql_command += "((m.mes_type = t.mes_type_id) AND (s.mes_status_id = m.status_id) AND ( (m.status_id = 10) or (m.status_id = 20) OR (m.status_id = 21) ) AND (m.hidden = 0))";
            }
            // Если хочется просматривать скрытые и неактивные
            else
            {
                sql_command += "((m.mes_type = t.mes_type_id) AND (s.mes_status_id = m.status_id))";
            }
            sql_command += " ORDER BY m.DT DESC";

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql_command, conn))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            elmon1606301406.Models.Message message = new elmon1606301406.Models.Message();
                            message.object_name = reader.GetValue(0).ToString().Trim();
                            message.mes_type = reader.GetValue(1).ToString().Trim();
                            message.mes_text = reader.GetValue(2).ToString().Trim();
                            message.DT = reader.GetValue(3).ToString().Trim();
                            message.status_name = reader.GetValue(4).ToString().Trim();
                            message.ID = reader.GetValue(5).ToString().Trim();
                            message.hidden = reader.GetValue(6).ToString().Trim();
                            events.Add(message);
                        }
                    }
                }
                conn.Close();
            }
            return View(events);
        }

        private v_device_Model Pick_up_Messages(v_device_Model usr)
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT TOP(1) m.mes_text, m.DT FROM messages m where m.object_name =\'" + usr.object_name.Trim() + "\' and (m.status_id = 10 or m.status_id = 20 ) ORDER BY m.DT DESC", conn))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            usr.mes_text = reader.GetValue(0).ToString();
                            usr.DT = reader.GetValue(1).ToString();
                        }
                    }
                    else
                    {
                        usr.mes_text = " - ";
                    }
                }
                conn.Close();
            }
            return (usr);
        }

        public ActionResult Contact()
        {
            List<v_device_Model> users = new List<v_device_Model>();
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT [object_name], [description], [address], [detailed_desc], [status_name] FROM [v_device] WHERE object_name LIKE '%' ORDER by object_name", conn))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            v_device_Model usr = new v_device_Model();
                            usr.object_name = reader.GetValue(0).ToString().Trim();
                            usr.description = reader.GetValue(1).ToString().Trim();
                            usr.address = reader.GetValue(2).ToString().Trim();
                            usr.detailed_desc = reader.GetValue(3).ToString().Trim();
                            usr.status_name = reader.GetValue(4).ToString().Trim();
                            usr = Pick_up_Messages(usr);
                            users.Add(usr);
                        }
                    }
                }
                conn.Close();
            }
            return View(users);
        }

        // Для таблицы bpower
        private bpower_Model Pick_up_bounds(string name, int bound_type)
        {
            bpower_Model boundaries;
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT min_in, max_in, min_out, max_out, max_leak FROM bpower WHERE (( object_name = '" + name + "') AND (mes_type = " + bound_type + "))", conn))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();
                    boundaries = new bpower_Model();

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            boundaries.min_in = reader.GetValue(0).ToString();
                            boundaries.max_in = reader.GetValue(1).ToString();
                            boundaries.min_out = reader.GetValue(2).ToString();
                            boundaries.max_out = reader.GetValue(3).ToString();
                            boundaries.max_leak = reader.GetValue(4).ToString();
                        }
                    }
                    else
                    {
                        boundaries.min_in = "0";
                        boundaries.max_in = "0";
                        boundaries.min_out = "0";
                        boundaries.max_out = "0";
                        boundaries.min_leak = "0";
                        boundaries.max_leak = "0";
                    }
                }
                conn.Close();
            }
            return (boundaries);
        }

        // Для таблицы belmeter
        private belmeter_Model Pick_up_bounds_belmeter(string name, int bound_type)
        {
            belmeter_Model boundaries;
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT min_MetI, max_MetI, min_MetU, max_MetU, min_MetPwr, max_MetPwr FROM belmeter WHERE ((object_name = '" + name + "') AND (mes_type = " + bound_type + "))", conn))
                {
                    boundaries = new belmeter_Model();
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            boundaries.min_MetI = reader.GetValue(0).ToString();
                            boundaries.max_MetI = reader.GetValue(1).ToString();
                            boundaries.min_MetU = reader.GetValue(2).ToString();
                            boundaries.max_MetU = reader.GetValue(3).ToString();
                            boundaries.min_MetPwr = reader.GetValue(4).ToString();
                            boundaries.max_MetPwr = reader.GetValue(5).ToString();
                        }
                    }
                    else
                    {
                        boundaries.min_MetI = "0";
                        boundaries.max_MetI = "0";
                        boundaries.min_MetU = "0";
                        boundaries.max_MetU = "0";
                        boundaries.min_MetPwr = "0";
                        boundaries.max_MetPwr = "0";
                    }
                }
                conn.Close();
            }
            return (boundaries);
        }

        // Для значений вертикальности
        private bverticality_Model Pick_up_verticality(string name, int bound_type)
        {
            bverticality_Model boundaries;

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT min_Vert, max_Vert FROM bverticality WHERE ((object_name = '" + name + "') AND (mes_type = " + bound_type + "))", conn))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();

                    boundaries = new bverticality_Model();

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            boundaries.min_Vert = reader.GetValue(0).ToString();
                            boundaries.max_Vert = reader.GetValue(1).ToString();
                        }
                    }
                    else
                    {
                        boundaries.min_Vert = "0";
                        boundaries.max_Vert = "0";
                    }
                }
                conn.Close();
            }
            return (boundaries);
        }

        [HttpGet]
        public ActionResult ObjectSettings(string name)   //Данные для таблицы
        {
            Editable_Model our_object;
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {                            
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM (SELECT d.object_name,  d.GEO, d.description, d.address, d.detailed_desc, d.desc_elmeter1, d.desc_elmeter2, d.desc_elmeter3, d.Tcon, d.TconEmerg, d.MetTcon, d.MetTconWarn, d.VertTcon, d.AddrBro1, d.AddrBro2, d.SNMP_server, d.email, d.PeriodTimeDisconDev, b.KondTDelt, b.KondTAnaliz, b.ObogrevTon, b.GazPorog  FROM devices d INNER JOIN bunker b ON b.object_name = d.object_name ) as t1 WHERE object_name = '"+name+"'", conn))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader(); ;
                    our_object = new Editable_Model();
                    our_object.flag = "false";
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            our_object.object_name = reader.GetValue(0).ToString().Trim();
                            our_object.GEO = reader.GetValue(1).ToString().Trim();
                            our_object.description = reader.GetValue(2).ToString().Trim();
                            our_object.address = reader.GetValue(3).ToString().Trim();
                            our_object.detailed_desc = reader.GetValue(4).ToString().Trim();
                            our_object.desc_elmeter1 = reader.GetValue(5).ToString().Trim();
                            our_object.desc_elmeter2 = reader.GetValue(6).ToString().Trim();
                            our_object.desc_elmeter3 = reader.GetValue(7).ToString().Trim();
                            our_object.Tcon = reader.GetValue(8).ToString();
                            our_object.TconEmerg = reader.GetValue(9).ToString();
                            our_object.MetTcon = reader.GetValue(10).ToString();
                            our_object.MetTconWarn = reader.GetValue(11).ToString();
                            our_object.VertTcon = reader.GetValue(12).ToString();
                            our_object.AddrBro1 = reader.GetValue(13).ToString().Trim();
                            our_object.AddrBro2 = reader.GetValue(14).ToString().Trim();
                            our_object.SNMP_address = reader.GetValue(15).ToString().Trim();
                            our_object.email_address = reader.GetValue(16).ToString().Trim();
                            our_object.TimeDisconnectDevice = reader.GetValue(17).ToString();
                            our_object.KondTDelt = reader.GetValue(18).ToString();
                            our_object.KondTAnaliz = reader.GetValue(19).ToString();
                            our_object.ObogrevTon = reader.GetValue(20).ToString();
                            our_object.GazPorog = reader.GetValue(21).ToString();
                        }
                    }
                    our_object.Alert_boundaries = Pick_up_bounds(our_object.object_name, 0);
                    our_object.Crash_boundaries = Pick_up_bounds(our_object.object_name, 1);
                    our_object.Alert_boundaries_belmeter = Pick_up_bounds_belmeter(our_object.object_name, 0);
                    our_object.Crash_boundaries_belmeter = Pick_up_bounds_belmeter(our_object.object_name, 1);
                    our_object.Alert_verticality = Pick_up_verticality(our_object.object_name, 0);
                    our_object.Crash_verticality = Pick_up_verticality(our_object.object_name, 1);

                    conn.Close();
                }
                return View(our_object);
            }
        }

        [HttpPost]
        public ActionResult ObjectSettings(Editable_Model our_object)
        {
            send_message_build.Append("{");

            if (our_object.AddrBro1 != "")
                send_message_build.Append("\"AddrBro1\":\"" + our_object.AddrBro1 + "\",");
            if (our_object.AddrBro2 != "")
                send_message_build.Append("\"AddrBro2\":\"" + our_object.AddrBro2 + "\",");
            if (our_object.Tcon != "")
                send_message_build.Append("\"Tcon\":" + our_object.Tcon + ",");
            if (our_object.TconEmerg != "")
                send_message_build.Append("\"TconEmerg\":" + our_object.TconEmerg + ",");
            if (our_object.MetTcon != "")
                send_message_build.Append("\"MetTcon\":" + our_object.MetTcon + ",");
            if (our_object.MetTconWarn != "")
                send_message_build.Append("\"MetTconWarn\":" + our_object.MetTconWarn + ",");
            if ((our_object.Crash_boundaries_belmeter.min_MetU != "" && our_object.Crash_boundaries_belmeter.max_MetU != ""))
                send_message_build.Append("\"UEmerg\":[" + our_object.Crash_boundaries_belmeter.min_MetU + ", " + our_object.Crash_boundaries_belmeter.max_MetU + "],");
            if ((our_object.Alert_boundaries_belmeter.min_MetU != "" && our_object.Alert_boundaries_belmeter.max_MetU != ""))
                send_message_build.Append("\"UWarn\":[" + our_object.Alert_boundaries_belmeter.min_MetU + ", " + our_object.Alert_boundaries_belmeter.max_MetU + "],");
            if (our_object.VertTcon != "")
                send_message_build.Append("\"VertTcon\":" + our_object.VertTcon + ",");
            if ((our_object.Crash_verticality.min_Vert != "" && our_object.Crash_verticality.max_Vert != ""))
                send_message_build.Append("\"VertEmerg\":[" + our_object.Crash_verticality.min_Vert + ", " + our_object.Crash_verticality.max_Vert + "],");
            if ((our_object.Alert_verticality.min_Vert != "" && our_object.Alert_verticality.max_Vert != ""))
                send_message_build.Append("\"VertWarn\":[" + our_object.Alert_verticality.min_Vert + ", " + our_object.Alert_verticality.max_Vert + "],");
            if (our_object.KondTDelt != "")
                send_message_build.Append("\"KondTDelt\":" + our_object.KondTDelt + ",");
            if (our_object.KondTAnaliz != "")
                send_message_build.Append("\"KondTAnaliz\":" + our_object.KondTAnaliz + ",");
            if (our_object.ObogrevTon != "")
                send_message_build.Append("\"ObogrevTon\":" + our_object.ObogrevTon + ",");
            if (our_object.GazPorog != "")
                send_message_build.Append("\"GazPorog\":" + our_object.GazPorog + ",");
            if (our_object.TimeDisconnectDevice != "")
                send_message_build.Append("\"TimeDisconnectDevice\":" + our_object.TimeDisconnectDevice + ",");

            send_message_object_settings = send_message_build.ToString();
            send_message_object_settings += send_message_object_settings.Remove(send_message_build.Length - 1) + "}";
            send_object_name = our_object.object_name;

            //System.Threading.ThreadPool.QueueUserWorkItem(a => SendCloudToDeviceMessageSettings());

            var email = Request.Form["change_send_mail"];
            var snmp = Request.Form["change_send_snmp"];

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                send_email = "UPDATE devices SET email = \'" + our_object.email_address + "\', SNMP_server = \'" + our_object.SNMP_address + "\' WHERE object_name = \'" + our_object.object_name + "\'";
                using (SqlCommand cmd = new SqlCommand(send_email, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                }
                con.Close();
            }

            if (snmp != "")
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                {
                    con.Open();
                    send_email = "UPDATE devices SET sendSNMP = 1 WHERE object_name = \'" + our_object.object_name + "\'";
                    using (SqlCommand cmd = new SqlCommand(send_email, con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.ExecuteNonQuery();
                    }
                    con.Close();
                }
            }

            if (email != "")
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                {
                    con.Open();
                    send_email = "UPDATE devices SET sendEmail = 1 WHERE object_name = \'" + our_object.object_name + "\'";
                    using (SqlCommand cmd = new SqlCommand(send_email, con))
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
                var update_query = "UPDATE bunker SET bunker.KondTDelt = '" + our_object.KondTDelt + "', bunker.KondTAnaliz = '" + our_object.KondTAnaliz + "', bunker.ObogrevTon = '" + our_object.ObogrevTon + "', bunker.GazPorog = '" + our_object.GazPorog + "' WHERE (object_name = '" + our_object.object_name + "');";
                update_query = "UPDATE devices SET devices.address ='" + our_object.address + "', devices.description = '" + our_object.description + "', devices.detailed_desc = '" + our_object.detailed_desc + "', devices.GEO = '" + our_object.GEO + "', devices.desc_elmeter1 = '" + our_object.desc_elmeter1 + "', devices.desc_elmeter2 = '" + our_object.desc_elmeter2 + "', devices.desc_elmeter3 = '" + our_object.desc_elmeter3 + "', devices.AddrBro1 = '" + our_object.AddrBro1 + "', devices.AddrBro2 ='" + our_object.AddrBro2 + "', devices.Tcon = '" + our_object.Tcon + "', devices.TconEmerg = '" + our_object.TconEmerg + "', devices.MetTcon = '" + our_object.MetTcon + "', devices.MetTconWarn = '" + our_object.MetTconWarn + "', devices.VertTcon = '" + our_object.VertTcon + "', devices.PeriodTimeDisconDev = '" + our_object.TimeDisconnectDevice + "' WHERE (object_name = '" + our_object.object_name + "');";
                update_query = update_query + "UPDATE belmeter SET belmeter.min_MetU = '"+our_object.Crash_boundaries_belmeter.min_MetU+"', belmeter.min_MetI = '"+our_object.Crash_boundaries_belmeter.min_MetI+"' , belmeter.min_MetPwr = '"+our_object.Crash_boundaries_belmeter.min_MetPwr+"', belmeter.max_MetU = '"+our_object.Crash_boundaries_belmeter.max_MetU+"', belmeter.max_metI = '"+our_object.Crash_boundaries_belmeter.max_MetI+"', belmeter.max_MetPwr = '"+our_object.Crash_boundaries_belmeter.max_MetPwr+"' WHERE mes_type = 1 and object_name ='"+our_object.object_name+"';";
                update_query = update_query + "UPDATE belmeter SET belmeter.min_MetU = '"+our_object.Alert_boundaries_belmeter.min_MetU+ "', belmeter.min_MetI = '"+our_object.Alert_boundaries_belmeter.min_MetI+ "', belmeter.min_MetPwr = '"+our_object.Alert_boundaries_belmeter.min_MetPwr+ "', belmeter.max_MetU = '"+our_object.Alert_boundaries_belmeter.max_MetU+ "', belmeter.max_metI = '"+our_object.Alert_boundaries_belmeter.max_MetI+ "', belmeter.max_MetPwr = '"+our_object.Alert_boundaries_belmeter.max_MetPwr+ "' WHERE mes_type = 0 and object_name = '"+our_object.object_name+"';";
                update_query = update_query + "UPDATE bpower SET bpower.min_in = '" + our_object.Crash_boundaries.min_in + "', bpower.min_out = '" + our_object.Crash_boundaries.min_out + "', bpower.max_in = '" + our_object.Crash_boundaries.max_in + "', bpower.max_out = '" + our_object.Crash_boundaries.max_out + "', bpower.max_leak = '" + our_object.Crash_boundaries.max_leak + "' WHERE mes_type = 1 and object_name ='" + our_object.object_name + "';";
                update_query = update_query + "UPDATE bpower SET bpower.min_in = '" + our_object.Alert_boundaries.min_in + "', bpower.min_out = '" + our_object.Alert_boundaries.min_out + "', bpower.max_in = '" + our_object.Alert_boundaries.max_in + "', bpower.max_out = '" + our_object.Alert_boundaries.max_out + "', bpower.max_leak = '" + our_object.Alert_boundaries.max_leak + "' WHERE mes_type = 0 and object_name = '" + our_object.object_name + "';";
                update_query = update_query + "UPDATE bverticality SET min_Vert = '" + our_object.Alert_verticality.min_Vert + "', max_Vert = '" + our_object.Alert_verticality.max_Vert + "' WHERE mes_type = 0 and object_name = '" + our_object.object_name + "';";
                update_query = update_query + "UPDATE bverticality SET min_Vert = '" + our_object.Crash_verticality.min_Vert + "', max_Vert = '" + our_object.Crash_verticality.max_Vert + "' WHERE mes_type = 1 and object_name = '" + our_object.object_name + "';";
                using (SqlCommand cmd = new SqlCommand(update_query, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                }
                con.Close();
            }

            our_object.flag = "true";
            return View(our_object);
        }

        private void SendCloudToDeviceMessageSettings()
        {
           iotserviceClient = ServiceClient.CreateFromConnectionString(iotconnectionString);
           var commandMessage = new Microsoft.Azure.Devices.Message(Encoding.ASCII.GetBytes(HomeController.send_message_object_settings));
           iotserviceClient.SendAsync(send_object_name, commandMessage).Wait();
        }

    }
}
