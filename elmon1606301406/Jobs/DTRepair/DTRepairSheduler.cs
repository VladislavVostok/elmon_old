using Quartz;
using Quartz.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace elmon1606301406.Jobs.DTRepair
{
    public class DTRepairSheduler
    {

        public static async void Start()
        {
            IScheduler scheduler = await StdSchedulerFactory.GetDefaultScheduler();
            await scheduler.Start();

            IJobDetail job1 = JobBuilder.Create<DTRepairTrigger>().Build();


            ITrigger trigger1 = TriggerBuilder.Create()   //Создаём триггер
                        .WithIdentity("RepairTime", "IoT")   //Идентифицируем триггер с именем и группой
                        .StartNow()                       //Запуск сразу после начала
                        .WithSimpleSchedule(x => x        //Настройка выполнения действия
                        .WithIntervalInSeconds(1)       //Через секунду
                        .RepeatForever())                 //бесконечное повторение
                        .Build();                        //Создаём триггер
            await scheduler.ScheduleJob(job1, trigger1);        //Начинаем выполнение работы



        }
    }
}