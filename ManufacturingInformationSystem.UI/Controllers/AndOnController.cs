using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.UI.CustomAttribute;
using ManufacturingInformationSystem.UI.Models;
using Repository.Pattern.Infrastructure.Core;
using Service.Pattern.Service;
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

        public AndOnController(IAuthenticationHelper authenticationHelper,
            IAndOnService andOnService, ICommonService commonService)
        {
            _authenticationHelper = authenticationHelper;
            _andOnService = andOnService;
            _commonService = commonService;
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
        public ActionResult GetCategoryAndColor()
        {
            
            ViewBag.color = _commonService.GetAllAndOnColor().ToList();
            ViewBag.category = _commonService.GetAllAndOnCategories().ToList();
           
            return View("AndOnIssueLevelChangeView");
            //return View("AndOnIssueLevelChangeView");
        }

        public ActionResult AndOnLocationMap()
        {
            return View(_commonService.IsStartShift());
        }

        public JsonResult ReportAndOnIssue(AndOnIssueLevelDTO model)
        {
            var result = _commonService.ReportAndOnIssue(model);
            var notificationList = new List<UserNotificationMatrixDTO>();
            if(result.Output)
            {
                notificationList = _commonService.GetUserNotificationMatrix(model.IssueLevelId, model.Category.Value, model.AndOnStationId);
            }

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult StartEndShift(bool isStartShift)
        {
            var result = _commonService.StartEndShift(isStartShift);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

    }
}