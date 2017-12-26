using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.UI.CustomAttribute;
using ManufacturingInformationSystem.UI.HubCollection;
using ManufacturingInformationSystem.UI.Models;
using Repository.Pattern.Infrastructure.Core;
using Service.Pattern.Service;
using Service.Pattern.Service.AndOnBulbService;
using System;
using System.Collections.Generic;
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
            notificationService.Test(result.srLocationDTO);
            msgnotificationService.BlinkColor(result.srColorBlink);
            notificationService.AandonColorForIneractiveUI(result.srLocationDTO);
            //msgnotificationService.BlinkColor(result.srColorBlink);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult StartEndShift(bool isStartShift)
        {
            var result = _commonService.StartEndShift(isStartShift);
            notificationService.EndShiftTime(result.srEndShiftTime);
            notificationService.EndShiftTimeInteractiveUI(result.srEndShiftTime);
            if(result.Output)
            {
                if(isStartShift)
                {
                    _andOnBulbService.TurnOffOnAllBulb(BulbAction.TurnOn);
                }
                else
                {
                    _andOnBulbService.TurnOffOnAllBulb(BulbAction.TurnOff);
                }
            }
            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

    }
}