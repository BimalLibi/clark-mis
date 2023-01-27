using Repository.Pattern.Infrastructure.Core;
using Service.Pattern.Service;
using Service.Pattern.Service.QualityBuVisibility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    [Authorize]
    public class QualityBuVisibilityController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IProjectSheetScheduleService _projectSheetScheduleService;
        private readonly IProjectSheetService _projectSheetService;
        private readonly IProcessingStageService _processStageService;
        private readonly ICommonService _commonService;
        private readonly IQualityBuVisibilityService _qualityBuVisibilityService;


        public QualityBuVisibilityController(
            IAuthenticationHelper authenticationHelper,
            IProjectSheetScheduleService projectSheetScheduleService,
            IProjectSheetService projectSheetService,
            IProcessingStageService processStageService,
            ICommonService commonService,
            IQualityBuVisibilityService qualityBuVisibilityService)
        {
            this._authenticationHelper = authenticationHelper;
            this._projectSheetScheduleService = projectSheetScheduleService;
            this._projectSheetService = projectSheetService;
            this._processStageService = processStageService;
            this._commonService = commonService;
            _qualityBuVisibilityService = qualityBuVisibilityService;
        }


        public ActionResult Index()
        {
            ViewBag.Title = "QualityBuVisibility";
            ViewBag.PasscodeLength = ConfigurationManager.AppSettings["PasscodeLength"];
            return View();
        }
        public JsonResult GetOfflineCompletedStations()
        {
            try
            {
                var result = _qualityBuVisibilityService.GetCompletedOfflineStation();
                /*.Select(x=> new 
                             {
                                 name = x.name,
                                 classLine = x.classLine, //pss.ProjectSheet.TruckModel.TruckModelCategory.Caption.ToLower(),
                                 model = x.model,
                                 sequenceNumber = x.sequenceNumber,
                                 plannedDate = x.plannedDate.Value.ToString("MM/dd/yyyy") ?? null,
                                 currentStation = x.currentStation,
                                 projectNumber = x.projectNumber,
                                 isDisplayed = x.isDisplayed,
                                 actualSetDate =x.actualSetDate!=null?x.actualSetDate.Value.ToString("MM/dd/yyyy"): null,
                                 actualOfflineDate =x.actualOfflineDate!=null?x.actualOfflineDate.Value.ToString("MM/dd/yyyy"):null,
                                 stations =x.stations
                             }).ToList();*/
                return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {

                var path = Server.MapPath("~/logs/");
                System.IO.File.WriteAllText(path + "PlannedSetGoalsException-" + DateTime.Now.Ticks + ".txt", ex.ToString());
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}