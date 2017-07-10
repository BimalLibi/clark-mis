using Newtonsoft.Json;
using Repository.Pattern.Infrastructure.Core;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    public class ProcessSheetSnapShotController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IProjectSheetScheduleService _projectSheetScheduleService;
        private readonly IProjectSheetService _projectSheetService;
        private readonly IProcessingStageService _processStageService;
        private readonly ICommonService _commonService;


        public ProcessSheetSnapShotController(
            IAuthenticationHelper authenticationHelper,
            IProjectSheetScheduleService projectSheetScheduleService,
            IProjectSheetService projectSheetService,
            IProcessingStageService processStageService,
            ICommonService commonService)
        {
            this._authenticationHelper = authenticationHelper;
            this._projectSheetScheduleService = projectSheetScheduleService;
            this._projectSheetService = projectSheetService;
            this._processStageService = processStageService;
            this._commonService = commonService;
        }

        //
        // GET: /ProcessSheetSnapShot/
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Velocity()
        {
            return View("VelocityVue");
        }

        public ActionResult VelocityIndex()
        {
            return View("VelocityIndex");
        }

        #region Goals

        public JsonResult GetAllProcessStage()
        {
            try
            {
                var result = _processStageService.GetAllProcessingStage().ToList();
                return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetConfigurations()
        {
            try
            {
                var configs = _commonService.GetAllConfiguration();
                var result = new
                {
                    DailyHours = configs.FirstOrDefault(x => x.KeySystemName == "DailyHours").KeyValue,
                    ShiftStartTime = configs.FirstOrDefault(x => x.KeySystemName == "ShiftStartTime").KeyValue,
                    LunchPeriod = configs.FirstOrDefault(x => x.KeySystemName == "LunchPeriod").KeyValue,
                    AllowLunchPeriodHrs = configs.FirstOrDefault(x => x.KeySystemName == "AllowLunchPeriodHrs").KeyValue
                };
                return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetPlannedSetGoals()
        {
            try
            {
                var result = _projectSheetService.GetPlannedSetGoals();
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
                System.IO.File.WriteAllText(path + "PlannedSetGoalsException-" + DateTime.Now.Ticks + ".txt",ex.ToString());
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetPlannedOfflineGoals()
        {
            try
            {
                var result = _projectSheetService.GetPlannedOfflineGoals();
                /*.Select(x => new
                {
                    name = x.name,
                    classLine = x.classLine, //pss.ProjectSheet.TruckModel.TruckModelCategory.Caption.ToLower(),
                    model = x.model,
                    sequenceNumber = x.sequenceNumber,
                    plannedDate = x.plannedDate.Value.ToString("MM/dd/yyyy") ?? null,
                    currentStation = x.currentStation,
                    projectNumber = x.projectNumber,
                    isDisplayed = x.isDisplayed,
                    actualSetDate = x.actualSetDate != null ? x.actualSetDate.Value.ToString("MM/dd/yyyy") : null,
                    actualOfflineDate = x.actualOfflineDate != null ? x.actualOfflineDate.Value.ToString("MM/dd/yyyy") : null,
                    stations = x.stations
                }).ToList();*/
                return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                var path = Server.MapPath("~/logs/");
                System.IO.File.WriteAllText(path + "PlannedOfflineGoalsException-" + DateTime.Now.Ticks + ".txt", ex.ToString());
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetMonthlySetGoals()
        {
            try
            {
                var result = _projectSheetService.GetMonthlySetGoals();
                return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetMonthlyOfflineGoals()
        {
            try
            {
                var result = _projectSheetService.GetMonthlyOfflineGoals();
                return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);

            }
             catch (Exception ex)
            {
                var path = Server.MapPath("~/logs/");
                System.IO.File.WriteAllText(path + "PlannedOfflineGoalsException-" + DateTime.Now.Ticks + ".txt", ex.ToString());
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion
    }
}