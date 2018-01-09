using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.UI.CustomAttribute;
using ManufacturingInformationSystem.UI.HubCollection;
using ManufacturingInformationSystem.UI.Models;
using Quartz;
using Quartz.Impl;
using Repository.Pattern.Infrastructure.Core;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ManufacturingInformationSystem.UI.Controllers
{
    [Authorize]
    public class MasterController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IAndOnBulbService _andOnBulbService;
        private readonly ICommonService _commonService;
        private AndOnNotification msgnotificationService;

        public MasterController(IAuthenticationHelper authenticationHelper,
            IAndOnBulbService andOnBulbService, ICommonService commonService)
        {
            _authenticationHelper = authenticationHelper;
            _andOnBulbService = andOnBulbService;
            _commonService = commonService;
            this.msgnotificationService = AndOnNotification.Instance;
        }

        public ActionResult Index()
        {
            return View();
        }

        public JsonResult SynchronizeBulb()
        {
            _andOnBulbService.RestoreStaticData();
            var data = _andOnBulbService.TurnOffOnAllBulb(BulbAction.TurnOn);
            IScheduler scheduler = StdSchedulerFactory.GetDefaultScheduler();
            scheduler.ResumeJob(new JobKey("bulbtriggerjob"));
            scheduler.ResumeJob(new JobKey("Soundtriggerjob"));
            return Json(new { success = data }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult OnOffBulb(bool isBulbOn)
        {
            var action = isBulbOn == true ? BulbAction.TurnOn : BulbAction.TurnOff;
            var response = _andOnBulbService.TurnOffOnAllBulb(action);
            if(response)
            {
                if (!isBulbOn)
                {
                    IScheduler scheduler = StdSchedulerFactory.GetDefaultScheduler();
                    scheduler.PauseJob(new JobKey("bulbtriggerjob"));
                    scheduler.PauseJob(new JobKey("Soundtriggerjob"));

                }
                else if(isBulbOn)
                {
                    IScheduler scheduler = StdSchedulerFactory.GetDefaultScheduler();
                    scheduler.ResumeJob(new JobKey("bulbtriggerjob"));
                    scheduler.ResumeJob(new JobKey("Soundtriggerjob"));
                }
            }
            return Json(new { success = response, message = action }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult RefreshUIData()
        {
            msgnotificationService.SynchronizeData(true);
            return Json(new { success = true }, JsonRequestBehavior.AllowGet);
        }
    }
}