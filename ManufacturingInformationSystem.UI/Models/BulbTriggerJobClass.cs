using ManufacturingInformationSystem.Data;
using ManufacturingInformationSystem.UI.App_Start;
using Quartz;
using Service.Pattern.Service.AndOnBulbService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ManufacturingInformationSystem.UI.Models
{
    public class BulbTriggerJobClass:IJob
    {
        
        public void Execute(IJobExecutionContext context)
        {
            Bootstrapper1.Run();
             using (var container = Bootstrapper1.container.BeginLifetimeScope())
             {
                 var _andOnBulbService = Bootstrapper1.Resolve<IAndOnBulbService>();
                 _andOnBulbService.InitBulbBlink();
             }
        }
    }
}