using Quartz;
using Quartz.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ManufacturingInformationSystem.UI.Models
{
    public class SoundTriggerJobScheduler
    {
        public static void Start()
        {
            IScheduler scheduler = StdSchedulerFactory.GetDefaultScheduler();
            scheduler.Start();

            IJobDetail job = JobBuilder.Create<SoundTriggerJobClass>()
                .WithIdentity("Soundtriggerjob")
                .Build();

            ITrigger trigger = TriggerBuilder.Create()
                .WithIdentity("soundtrigger", "soundgroup")
                   .WithDailyTimeIntervalSchedule
                   (s =>
                       s.WithIntervalInMinutes(5)
                           .OnEveryDay()
                           .StartingDailyAt(TimeOfDay.HourAndMinuteOfDay(0, 0))
                   )
                   .Build();

            scheduler.ScheduleJob(job, trigger);
        }  
    }
}