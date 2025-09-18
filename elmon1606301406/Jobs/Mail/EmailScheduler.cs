using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Quartz;
using Quartz.Impl;
using elmon1606301406.Jobs.Mail;

namespace elmon1606301406.Jobs.Mail
{
    public class EmailSheduler
    {
        public static async void Start()
        {
            IScheduler scheduler = await StdSchedulerFactory.GetDefaultScheduler(); //вылетает exeption
            await scheduler.Start();

            IJobDetail job = JobBuilder.Create<EmailSender>().Build();

            ITrigger trigger = TriggerBuilder.Create()   //Создаём триггер
                        .WithIdentity("trigger1", "group1")  //Идентифицируем триггер с именем и группой
                        .StartNow()                     //Запуск сразу после начала
                        .WithSimpleSchedule(x => x  // настройка выполнения действия
                        .WithIntervalInSeconds(10)    //Через минуту
                        .RepeatForever())       //бесконечное повторение
                         .Build();              //Создаём триггер
            await scheduler.ScheduleJob(job, trigger);  //Начинаем выполнение работы
        }
    }
}