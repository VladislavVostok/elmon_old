using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Quartz.Util;
using System.Data;
using System.Configuration;
using elmon1606301406.Models;
using Microsoft.Azure.Devices.Common;
using Microsoft.Azure.Devices;

namespace elmon1606301406.Jobs.DeviceInfo
{

    public class DevicesUpdateIoT : IJob
    {
        static string iotconnectionString = "HostName=elmoniothub.azure-devices.net;SharedAccessKeyName=iothubowner;SharedAccessKey=zLZKJ0+EELC1tln+pcmLE8jK76NO85O9fm8LQiWLzjw=";
        List<DeviceUpdateFromDB> listDeviceCreate = new List<DeviceUpdateFromDB>();
        List<DeviceUpdateFromDB> listDeviceDelete = new List<DeviceUpdateFromDB>();
        private string secondaryKey;
        private RegistryManager registryManager;
        private string primaryKey;

        public async Task Execute(IJobExecutionContext context)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT object_name FROM devices WHERE StateIoTDevice = 1", con))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            DeviceUpdateFromDB deviceUpdate = new DeviceUpdateFromDB();
                            deviceUpdate.object_name = reader.GetValue(0).ToString().TrimEnd();
                            listDeviceCreate.Add(deviceUpdate);
                        }
                    }
                }
                con.Close();
            }

            /**Добавление утройства занесённого в базу данных с пометкой 1
             */
            if (listDeviceCreate.Count != 0)
            {
                foreach (var deviceDB in listDeviceCreate)
                {
                    autoGeneratetDeviceKeys();    //Генерирует первичный и вторичный ключи
                    var device = new Device(deviceDB.object_name);   //Создаёт объект Device и кладёт в него имя создаваемого объекта из базы.
                    device.Authentication = new AuthenticationMechanism();   // Создаётся механизм аунтетификации устройства

                    device.Authentication.SymmetricKey.PrimaryKey = primaryKey;
                    device.Authentication.SymmetricKey.SecondaryKey = secondaryKey;
                    registryManager = RegistryManager.CreateFromConnectionString(iotconnectionString);
                    
                    await registryManager.AddDeviceAsync(device); // Ассинхронно добавляем устройство в IoT Hub

                    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString)) {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand("UPDATE devices SET StateIoTDevice = 10, PrimaryKey = \'" + primaryKey + "\', SecondaryKey = \'" + secondaryKey + "\' WHERE object_name = \'" + deviceDB.object_name + "\'", con)) {
                            cmd.CommandType = CommandType.Text;
                            cmd.ExecuteNonQuery();
                        }
                        con.Close();
                    }                             
                }
            }

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT object_name FROM devices WHERE StateIoTDevice = 0", con))
                {
                    cmd.CommandType = CommandType.Text;
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            DeviceUpdateFromDB deviceUpdate = new DeviceUpdateFromDB();
                            deviceUpdate.object_name = reader.GetValue(0).ToString().TrimEnd();
                            listDeviceDelete.Add(deviceUpdate);
                        }
                    }
                }
                con.Close();
            }

            /**Удаление устройств из IoT после изменения состояния IoT на 0*/
            if (listDeviceDelete.Count != 0)
            {
                foreach (var deviceDB in listDeviceDelete)
                {
                    RegistryManager registryManager = RegistryManager.CreateFromConnectionString(iotconnectionString);
                    string selectedDeviceId = deviceDB.object_name.Trim();

                    await registryManager.RemoveDeviceAsync(selectedDeviceId);

                    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ElmonConnect"].ConnectionString))
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM devices WHERE object_name = \'" + deviceDB.object_name + "\'", con))
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.ExecuteNonQuery();
                        }
                        con.Close();
                    }
                }
            }


        }
        private void autoGeneratetDeviceKeys()
        {
            primaryKey = CryptoKeyGenerator.GenerateKey(32);
            secondaryKey = CryptoKeyGenerator.GenerateKey(32);
        }
    }


}
