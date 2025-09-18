using elmon1606301406.Models;
using Microsoft.Azure.Devices;
using Microsoft.Azure.Devices.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace elmon1606301406.Controllers
{
    public class EditDeviceController : Controller
    {
        static string iotconnectionString = "HostName=elmoniothub.azure-devices.net;SharedAccessKeyName=iothubowner;SharedAccessKey=zLZKJ0+EELC1tln+pcmLE8jK76NO85O9fm8LQiWLzjw=";
        private string insert_into_massage = "INSERT INTO devices (object_name, status_id, StateIoTDevice, type_Bunker) VALUES (@object_name, @status_id, @StateIoTDevice, @type_Bunker)";
        private string secondaryKey;
        private RegistryManager registryManager;
        private string primaryKey;

        [HttpGet]
        public ActionResult CreateDevice()
        {                        
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> CreateDevice(CreateDevice createDevice)
        {
            int type_bunker;
            var name = createDevice.Name;
            if (Request.Form["type_bunker"].Equals("Бункер"))
            {
               type_bunker = 1;
            }
            else
            {
                type_bunker = 2;
            }

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(insert_into_massage, con))
                {
                    cmd.Parameters.Add("@object_name", SqlDbType.NChar, 20).Value = name;
                    cmd.Parameters.Add("@status_id", SqlDbType.Int).Value = 10;
                    cmd.Parameters.Add("@StateIoTDevice", SqlDbType.TinyInt).Value = 10;
                    cmd.Parameters.Add("@type_Bunker", SqlDbType.Int).Value = type_bunker;
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                }
                con.Close();

                autoGeneratetDeviceKeys();    //Генерирует первичный и вторичный ключи
                var device = new Device(name);   //Создаёт объект Device и кладёт в него имя создаваемого объекта из базы.
                device.Authentication = new AuthenticationMechanism();   // Создаётся механизм аунтетификации устройства

                device.Authentication.SymmetricKey.PrimaryKey = primaryKey;
                device.Authentication.SymmetricKey.SecondaryKey = secondaryKey;
                registryManager = RegistryManager.CreateFromConnectionString(iotconnectionString);

                await registryManager.AddDeviceAsync(device); // Ассинхронно добавляем устройство в IoT Hub
            }               
            return Redirect("~/Home/Contact");
        }

        [HttpGet]
        public async Task<ActionResult> DeleteDevice(string name)
        {
            RegistryManager registryManager = RegistryManager.CreateFromConnectionString(iotconnectionString);
            string selectedDeviceId = name;
            await registryManager.RemoveDeviceAsync(selectedDeviceId);

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM devices WHERE object_name = \'" + name + "\'", conn)) {
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                }
                conn.Close();
            }

            return Redirect("~/Home/Contact");
        }
        private void autoGeneratetDeviceKeys()
        {
            primaryKey = CryptoKeyGenerator.GenerateKey(32);
            secondaryKey = CryptoKeyGenerator.GenerateKey(32);
        }
    }
}
