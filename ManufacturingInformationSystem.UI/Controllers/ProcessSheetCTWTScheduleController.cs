using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.UI.HubCollection;
using Repository.Pattern.Repositories;
using Service.Pattern.Service;
using Service.Pattern.Utilities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    public class ProcessSheetCTWTScheduleController : Controller
    {
        private readonly IProcessSheetCTWTScheduleService _processSheetCTWTSchedulesService;
        private readonly IProjectSheetService _projectSheetService;
        private readonly IStoredProcedureRepository _storedProcedureRepository;
        private MessageNotification _notificationService;

        public ProcessSheetCTWTScheduleController(
            IProcessSheetCTWTScheduleService processSheetCTWTSchedulesService,
            IProjectSheetService projectSheetService,
            IStoredProcedureRepository storedProcedureRepository
            )
        {
            _processSheetCTWTSchedulesService = processSheetCTWTSchedulesService;
            _projectSheetService = projectSheetService;
            _storedProcedureRepository = storedProcedureRepository;
            _notificationService = MessageNotification.Instance;
        }

        // GET: ProcessSheetCTWTSchedule
        public ActionResult Index()
        {
            ViewBag.Title = "CTWT Schedule";
            ViewBag.PasscodeLength = ConfigurationManager.AppSettings["PasscodeLength"];
            return View();
        }

        public JsonResult QueueCTWTScheduleData()
        {
            try
            {
                var result = _processSheetCTWTSchedulesService.SyncProjectSheetWithCTWTScheduleProcess();
                if (result)
                {
                    return Json(new { success = true, data = "", message = "Project Sheet data successfully imported." }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, data = "", message = "Error occurred while importing from Project Sheet to CTWT Schedules." }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                Log.Error($"CTWTSchedules-{ex.Message}", ex);
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetCTWTSchedulePicklistByProject(Guid projectSheetId)
        {
            try
            {
                var result = _processSheetCTWTSchedulesService.GetCTWTSchedulePicklistByProjectSheet(projectSheetId);
                if (result == null)
                {
                    return Json(new { success = false, data = "", message = "ProjectSheetId not found." }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error($"CTWTSchedules-{ex.Message}", ex);
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetCTWTSchedulePicklistViewByProject(Guid projectSheetId)
        {
            try
            {
                var result = _processSheetCTWTSchedulesService.GetCTWTSchedulePicklistByProjectSheet(projectSheetId);
                return PartialView("_ctwtSchedulePicklist", result);
            }
            catch (Exception ex)
            {
                Log.Error($"SubSchedules-{ex.Message}", ex);
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "Error");
            }
        }

        public JsonResult GetCTWTSchedules()
        {
            try
            {
                var result = _processSheetCTWTSchedulesService.GetCTWTSchedules();
                return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error($"CTWTSchedules-{ex.Message}", ex);
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult WIPTraveler(Guid projectSheetId)
        {
            var result = new Rotativa.ActionAsPdf("GetCTWTScheduleForPrint", new { projectSheetId });
            return result;
        }

        public ActionResult GetCTWTScheduleForPrint(Guid projectSheetId)
        {
            var result = _storedProcedureRepository.GetCTWTSchedulesPickListPrintByProjectSheet(projectSheetId);
            return View(result);
        }

        public JsonResult CanOpenViewDetails(Guid projectSheetId)
        {
            try
            {
                var result = _processSheetCTWTSchedulesService.CanViewCTWTDetails(projectSheetId);
                return Json(new { success = true, message = "", data = result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error($"CTWTSchedules-{ex.Message}", ex);
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult ChangeCTWTSchedulePicklistStatus(ChangeCTWTSchedulePickListStatusDTO pickListStatus)
        {
            try
            {
                if (pickListStatus == null || pickListStatus.Id == Guid.Empty || pickListStatus.ProjectSheetId == Guid.Empty)
                {
                    return Json(new { success = false, data = "", message = "Invalid request." }, JsonRequestBehavior.AllowGet);
                }

                string checkPickList = _processSheetCTWTSchedulesService.CheckCTWTPickListChangeStatus(pickListStatus);
                if (checkPickList == "")
                {
                    var result = _processSheetCTWTSchedulesService.ChangeCTWTSchedulePickListStatus(pickListStatus);
                    var ctwtScheduleList = _processSheetCTWTSchedulesService.GetCTWTSchedules();
                    _notificationService.BroadcastCTWTSchedulePicklistChangeEvent(ctwtScheduleList);

                    return Json(new { success = true, data = "" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, data = "", message = checkPickList }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                Log.Error($"CTWTSchedules-{ex.Message}", ex);
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}