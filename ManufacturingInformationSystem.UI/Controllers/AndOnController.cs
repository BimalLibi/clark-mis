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
using System.Configuration;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    //[Authorize]
    public class AndOnController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IAndOnService _andOnService;
        private readonly ICommonService _commonService;

        private AndOnNotification notificationService;
        private MessageNotification msgnotificationService;
        private IAndOnBulbService _andOnBulbService;
        public AndOnController(IAuthenticationHelper authenticationHelper,
            IAndOnService andOnService, ICommonService commonService, IAndOnBulbService andOnBulbService)
        {
            _authenticationHelper = authenticationHelper;
            _andOnService = andOnService;
            _commonService = commonService;
            this.notificationService = AndOnNotification.Instance;
            this.msgnotificationService = MessageNotification.Instance;
            this._andOnBulbService = andOnBulbService;
        }

        public JsonResult GetLocationMap(jQueryDataTableParamModel param)
        {
            var station = this._andOnService.GetAllAndOnStation().ToList();

            return Json(new
            {
                param.sEcho,
                iTotalRecords = station.Count(),
                iTotalDisplayRecords = station.Count(),
                aaData = station.ToList(),
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetColorForBlink(jQueryDataTableParamModel param)
        {
            var colorForBlink = this._andOnService.GetColorCodeForBlink().ToList();

            return Json(new
            {
                param.sEcho,
                iTotalRecords = colorForBlink.Count(),
                iTotalDisplayRecords = colorForBlink.Count(),
                aaData = colorForBlink.ToList(),
            }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetCategoryAndColor(Guid id)
        {
            var latestStatus = _andOnService.GetLatestStationStatus(id);
            ViewBag.color = _commonService.GetAllAndOnColor().ToList();
            ViewBag.category = _commonService.GetAllAndOnCategories().ToList();
            string[] text = { "All Okay", "Need Team lead", "Station Stopped", "Line Stopped" };
            ViewData["colorText"] = text;
            return View("AndOnIssueLevelChangeView", latestStatus);
            //return View("AndOnIssueLevelChangeView");
        }

        public ActionResult AndOnLocationMap()
        {
            return View(_commonService.IsStartShift());
        }

        public JsonResult ReportAndOnIssue(AndOnIssueLevelDTO model)
        {
            var result = _commonService.ReportAndOnIssue(model);
            //notificationService.Test(result.srLocationDTO);
            if (result.Output)
            {
                notificationService.AandonColorChange(result.srLocationDTO);
                msgnotificationService.BlinkColor(result.srColorBlink);
                if (model.IssueLevelId != _commonService.GetAllAndOnColor().Where(q => q.Color.ToLower() == "green").Select(q => q.Id).FirstOrDefault())
                {
                    var sound = _andOnService.GetActiveStationStatus();
                    if (sound == Entities.Enum.SoundAlertLevelEnum.NONE)
                    {
                        notificationService.SoundStatus(false, "");
                    }
                    else
                    {
                        notificationService.SoundStatus(true, sound == Entities.Enum.SoundAlertLevelEnum.LINE_DOWN ? "LineDown" : "StationDown");
                    }
                }
                //msgnotificationService.BlinkColor(result.srColorBlink);
            }

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult StartEndShift(bool isStartShift)
        {
            var result = _commonService.StartEndShift(isStartShift);

            //notificationService.EndShiftTimeInteractiveUI(isStartShift);
            if (result.Output)
            {
                var switchOnOffBulb = Convert.ToBoolean(ConfigurationManager.AppSettings["SwitchOnOffBulb"]);
                if (switchOnOffBulb)
                {
                    if (isStartShift)
                    {
                        _andOnBulbService.TurnOffOnAllBulb(BulbAction.TurnOn);
                        IScheduler scheduler = StdSchedulerFactory.GetDefaultScheduler();
                        scheduler.ResumeJob(new JobKey("bulbtriggerjob"));
                        scheduler.ResumeJob(new JobKey("Soundtriggerjob"));
                    }
                    else
                    {
                        _andOnBulbService.TurnOffOnAllBulb(BulbAction.TurnOff);
                        IScheduler scheduler = StdSchedulerFactory.GetDefaultScheduler();
                        scheduler.PauseJob(new JobKey("bulbtriggerjob"));
                        scheduler.PauseJob(new JobKey("Soundtriggerjob"));
                    }
                }
            }
            notificationService.EndShift(result.srEndShiftTime, isStartShift);
            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult StartEndShiftSchedular(bool isStartShift)
        {
            var result = new ValidationDTO();
            if (isStartShift)
            {
                result = _commonService.StartShiftSchedular();
            }
            else
            {
                result = _commonService.EndShiftSchedular();
            }
            notificationService.EndShift(result.srEndShiftTime, isStartShift);
            //notificationService.EndShiftTime(result.srEndShiftTime);
            //notificationService.EndShiftTimeInteractiveUI(isStartShift);
            if (result.Output)
            {
                var switchOnOffBulb = Convert.ToBoolean(ConfigurationManager.AppSettings["SwitchOnOffBulb"]);
                if (switchOnOffBulb)
                {
                    if (isStartShift)
                    {
                        _andOnBulbService.TurnOffOnAllBulb(BulbAction.TurnOn);
                        IScheduler scheduler = StdSchedulerFactory.GetDefaultScheduler();
                        scheduler.ResumeJob(new JobKey("bulbtriggerjob"));
                        scheduler.ResumeJob(new JobKey("Soundtriggerjob"));
                    }
                    else
                    {
                        _andOnBulbService.TurnOffOnAllBulb(BulbAction.TurnOff);
                        IScheduler scheduler = StdSchedulerFactory.GetDefaultScheduler();
                        scheduler.PauseJob(new JobKey("bulbtriggerjob"));
                        scheduler.PauseJob(new JobKey("Soundtriggerjob"));
                    }
                }
            }
            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        // respond API
        public JsonResult RespondAndOnIssue(Guid andOnStationId)
        {
            var result = _commonService.RespondAndOnIssue(andOnStationId);
            if (result.Output)
            {
                notificationService.AandonColorChange(result.srLocationDTO);
            }
            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

    }
}