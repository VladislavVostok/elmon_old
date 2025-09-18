using elmon1606301406.Jobs.DataBaseTriggers;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

//Пространства имен работ и триггеров
using elmon1606301406.Jobs.Mail;
using elmon1606301406.Jobs.TriggersOfAnswersToDevice;
using elmon1606301406.Jobs.DeviceInfo;
using elmon1606301406.Jobs.DTRepair;

namespace elmon1606301406
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            //Запуск выполнения работы Отправка e-mail.
            //EmailSheduler.Start();

            //Запуск выполнения работы перенесённых тирггеров из базы данных.
            DBScheduler.Start();

            //Запуск выполнения работы триггеров ответа на запрос устройства.
            AnswerScheduller.Start();

            //Запуск выполнения работы триггера сбора информации по устройству из IoT Hub 
            DeviceInfoSheduler.Start();

            //Запуск выполнения работы триггера для удаления нулевых строк из таблицы tbunker_kond
            ClearScheduler.Start();
            
            //Запуск триггера для ремонта DT после сбоя
            DTRepairSheduler.Start();
        }
    }
}
