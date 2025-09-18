using Quartz.Impl;
using Quartz;
using elmon1606301406.Jobs.DataBaseTrigger;
using System.Diagnostics;

namespace elmon1606301406.Jobs.DataBaseTriggers
{
    public class ClearScheduler
    {
        public static async void Start()
        {
            IScheduler scheduler = await StdSchedulerFactory.GetDefaultScheduler();
            await scheduler.Start();

            IJobDetail job1 = JobBuilder.Create<ClearTriggerNULL>().Build();

            ITrigger trigger1 = TriggerBuilder.Create()    //Создаём триггер
                        .WithIdentity("Clear", "DB")       //Идентифицируем триггер с именем и группой
                        .StartNow()                        //Запуск сразу после начала
                        .WithSimpleSchedule(x => x         //Настройка выполнения действия
                        .WithIntervalInSeconds(1)         //Через 30 минут
                        .RepeatForever())                  //бесконечное повторение
                        .Build();                          //Создаём триггер
            await scheduler.ScheduleJob(job1, trigger1);   //Начинаем выполнение работы
        }
    }
}