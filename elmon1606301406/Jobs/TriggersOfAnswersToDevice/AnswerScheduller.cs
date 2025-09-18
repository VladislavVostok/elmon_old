using Quartz.Impl;
using Quartz;
using elmon1606301406.Jobs.DataBaseTrigger;
using System.Diagnostics;

namespace elmon1606301406.Jobs.TriggersOfAnswersToDevice
{
    public class AnswerScheduller
    {
        public static async void Start()
        {
            IScheduler scheduler = await StdSchedulerFactory.GetDefaultScheduler();
            await scheduler.Start();

            IJobDetail job1 = JobBuilder.Create<ATriggerToTSetUP>().Build();
            IJobDetail job2 = JobBuilder.Create<ATriggerToTControl>().Build();

            ITrigger trigger1 = TriggerBuilder.Create()   //Создаём триггер
                     .WithIdentity("trigger1", "A")   //Идентифицируем триггер с именем и группой
                        .StartNow()                       //Запуск сразу после начала
                        .WithSimpleSchedule(x => x        //Настройка выполнения действия
                        .WithIntervalInSeconds(1)        //Через секунду
                        .RepeatForever())                 //бесконечное повторение
                        .Build();                        //Создаём триггер
            await scheduler.ScheduleJob(job1, trigger1);        //Начинаем выполнение работы   

            ITrigger trigger2 = TriggerBuilder.Create()   //Создаём триггер
                      .WithIdentity("trigger2", "A")
                        .StartNow()
                        .WithSimpleSchedule(x => x
                        .WithIntervalInSeconds(1)
                        .RepeatForever())
                         .Build();
            await scheduler.ScheduleJob(job2, trigger2);
        }
    }
}