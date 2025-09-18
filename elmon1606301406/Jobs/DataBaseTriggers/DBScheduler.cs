using Quartz.Impl;
using Quartz;
using elmon1606301406.Jobs.DataBaseTrigger;
using System.Diagnostics;

namespace elmon1606301406.Jobs.DataBaseTriggers
{
    public class DBScheduler
    {
        public static async void Start()
        {
            IScheduler scheduler = await StdSchedulerFactory.GetDefaultScheduler();
            await scheduler.Start();

            //IJobDetail job1 = JobBuilder.Create<DBTriggerTSetUp>().Build();
            IJobDetail job2 = JobBuilder.Create<DBTriggerTBunker_kond>().Build();
            IJobDetail job3 = JobBuilder.Create<DBTriggerTVerticality>().Build();
            IJobDetail job4 = JobBuilder.Create<DBTriggerTBunker>().Build();
            //IJobDetail job5 = JobBuilder.Create<DBTriggerTSecurity>().Build();
            IJobDetail job6 = JobBuilder.Create<DBTriggerTPower>().Build();
            IJobDetail job7 = JobBuilder.Create<DBTriggerTElmeter>().Build();
            IJobDetail job8 = JobBuilder.Create<DBTriggerTControllerTime>().Build();
            //IJobDetail job8 = JobBuilder.Create<DBTriggerTControl>().Build();
            IJobDetail job9 = JobBuilder.Create<DBTriggerDeviceSelStatus>().Build();

            //ITrigger trigger1 = TriggerBuilder.Create()    //Создаём триггер
            //            .WithIdentity("TSetUp", "DB")      //Идентифицируем триггер с именем и группой
            //            .StartNow()                        //Запуск сразу после начала
            //            .WithSimpleSchedule(x => x         //Настройка выполнения действия
            //            .WithIntervalInSeconds(1)          //Через секунду
            //            .RepeatForever())                  //бесконечное повторение
            //            .Build();                          //Создаём триггер
            //await scheduler.ScheduleJob(job1, trigger1);   //Начинаем выполнение работы

            ITrigger trigger2 = TriggerBuilder.Create().WithIdentity("TBunker_kond", "DB")
                           .StartNow()
                           .WithSimpleSchedule(x => x
                           .WithIntervalInSeconds(1)
                           .RepeatForever())
                           .Build();
            await scheduler.ScheduleJob(job2, trigger2);

            ITrigger trigger3 = TriggerBuilder.Create().WithIdentity("TVerticality", "DB")
                            .StartNow()
                            .WithSimpleSchedule(x => x
                            .WithIntervalInSeconds(1)
                            .RepeatForever())
                            .Build();
            await scheduler.ScheduleJob(job3, trigger3);

            ITrigger trigger4 = TriggerBuilder.Create().WithIdentity("TBunker", "DB")
                            .StartNow()
                            .WithSimpleSchedule(x => x
                            .WithIntervalInSeconds(1)
                            .RepeatForever())
                            .Build();
            await scheduler.ScheduleJob(job4, trigger4);

            //ITrigger trigger5 = TriggerBuilder.Create().WithIdentity("TSecurity", "DB")
            //                .StartNow()
            //                .WithSimpleSchedule(x => x
            //                .WithIntervalInSeconds(1)
            //                .RepeatForever())
            //                .Build();
            //await scheduler.ScheduleJob(job5, trigger5);

            ITrigger trigger6 = TriggerBuilder.Create().WithIdentity("TPower", "DB")
                            .StartNow()
                            .WithSimpleSchedule(x => x
                            .WithIntervalInSeconds(1)
                            .RepeatForever())
                            .Build();
            await scheduler.ScheduleJob(job6, trigger6);

            ITrigger trigger7 = TriggerBuilder.Create().WithIdentity("TElmeter", "DB")
                            .StartNow()
                            .WithSimpleSchedule(x => x
                            .WithIntervalInSeconds(1)
                            .RepeatForever())
                            .Build();
            await scheduler.ScheduleJob(job7, trigger7);

            ITrigger trigger8 = TriggerBuilder.Create().WithIdentity("TController", "Time")
                .StartNow()
                .WithSimpleSchedule(x => x
                .WithIntervalInSeconds(1)
                .RepeatForever())
                .Build();
            await scheduler.ScheduleJob(job8, trigger8);

            //ITrigger trigger8 = TriggerBuilder.Create().WithIdentity("TControl", "DB")
            //                .StartNow()
            //                .WithSimpleSchedule(x => x
            //                .WithIntervalInSeconds(1)
            //                .RepeatForever())
            //                .Build();
            //await scheduler.ScheduleJob(job8, trigger8);

            ITrigger trigger9 = TriggerBuilder.Create().WithIdentity("DeviceSelStatus", "DB")
                                .StartNow()
                                .WithSimpleSchedule(x => x
                                .WithIntervalInSeconds(10)
                                .RepeatForever())
                                .Build();
            await scheduler.ScheduleJob(job9, trigger9);

        }
    }
}