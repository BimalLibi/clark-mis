using ManufacturingInformationSystem.UI.App_Start;
using ManufacturingInformationSystem.UI.HubCollection;
using Quartz;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ManufacturingInformationSystem.UI.Models
{
    public class SoundTriggerJobClass : IJob
    {
        public void Execute(IJobExecutionContext context)
        {
            Bootstrapper1.Run();
            using (var container = Bootstrapper1.container.BeginLifetimeScope())
            {
                var _andOnService = Bootstrapper1.Resolve<IAndOnService>();
                var _andOnNotification = AndOnNotification.Instance;
                var sound= _andOnService.GetActiveStationStatus();
                if (sound == Entities.Enum.SoundAlertLevelEnum.NONE)
                {
                    _andOnNotification.SoundStatus(false, "");
                }
                else
                {
                    _andOnNotification.SoundStatus(true, sound == Entities.Enum.SoundAlertLevelEnum.LINE_DOWN ? "LineDown" : "StationDown");
                }                
            }
        }
    }
}