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


        public ProcessSheetSnapShotController(
            IAuthenticationHelper authenticationHelper,
            IProjectSheetScheduleService projectSheetScheduleService,
            IProjectSheetService projectSheetService,
            IProcessingStageService processStageService)
        {
            this._authenticationHelper = authenticationHelper;
            this._projectSheetScheduleService = projectSheetScheduleService;
            this._projectSheetService = projectSheetService;
            this._processStageService = processStageService;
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

        public JsonResult GetPlannedGoals()
        {
            try
            {
                var result = _projectSheetService.GetPlannedGoals();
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
                return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetPlannedOfflineGoals()
        {
            try
            {
                var result = _projectSheetService.GetPlannedOfflineGoals();
                return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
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
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion
	}
}