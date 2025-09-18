using Quartz;
using Quartz.Impl;

namespace elmon1606301406.Jobs.DeviceInfo
{
    public class DeviceInfoSheduler
    {
        public static async void Start()
        {
            IScheduler scheduler = await StdSchedulerFactory.GetDefaultScheduler();
            await scheduler.Start();

            IJobDetail job1 = JobBuilder.Create<DeviceInfoTrigger>().Build();
            //IJobDetail job2 = JobBuilder.Create<TriggerForAlarmDisconnectDevice>().Build();
            IJobDetail job3 = JobBuilder.Create<DevicesUpdateIoT>().Build();

            ITrigger trigger1 = TriggerBuilder.Create()       //Создаём триггер
                        .WithIdentity("ListDevices", "IoT")   //Идентифицируем триггер с именем и группой
                        .StartNow()                           //Запуск сразу после начала
                        .WithSimpleSchedule(x => x            //Настройка выполнения действия
                        .WithIntervalInSeconds(1)             //Через секунду
                        .RepeatForever())                     //бесконечное повторение
                        .Build();                             //Создаём триггер
            await scheduler.ScheduleJob(job1, trigger1);      //Начинаем выполнение работы

            //ITrigger trigger2 = TriggerBuilder.Create()       
            //            .WithIdentity("Disconnect", "IoT")  
            //            .StartNow()                          
            //            .WithSimpleSchedule(x => x          
            //          .WithIntervalInMinutes(3)            
            //        .RepeatForever())                    
            //            .Build();                            
            //await scheduler.ScheduleJob(job2, trigger2);      

            ITrigger trigger3 = TriggerBuilder.Create()
                        .WithIdentity("CreateDeleteDevicesIoT", "IoT")
                        .StartNow()
                        .WithSimpleSchedule(x => x
                        .WithIntervalInMinutes(1)
                        .RepeatForever())
                        .Build();
            await scheduler.ScheduleJob(job3, trigger3);
        }
    }
}