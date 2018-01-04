using Quartz;
using Quartz.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ManufacturingInformationSystem.UI.Models
{
    public class BulbTriggerJobScheduler
    {
        public static void Start()
        {
            IScheduler scheduler = StdSchedulerFactory.GetDefaultScheduler();
            scheduler.Start();

            IJobDetail job = JobBuilder.Create<BulbTriggerJobClass>()
                .WithIdentity("bulbtriggerjob")
                .Build();

            ITrigger trigger = TriggerBuilder.Create()
                .WithIdentity("bulbtrigger","bulbgroup")
                   .WithDailyTimeIntervalSchedule
                   (s =>
                       s.WithIntervalInSeconds(17)
                           .OnEveryDay()
                           .StartingDailyAt(TimeOfDay.HourAndMinuteOfDay(0, 0))
                   )
                   .Build();

            scheduler.ScheduleJob(job, trigger);
        }  
    }
}