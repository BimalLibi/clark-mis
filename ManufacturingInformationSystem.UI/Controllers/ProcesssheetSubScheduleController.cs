using ManufacturingInformationSystem.Entities.DTOModel;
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
    public class ProcessSheetSubScheduleController : Controller
    {
        private readonly IProcessSheetSubScheduleService _processSheetSubSchedulesService;

        public ProcessSheetSubScheduleController(
            IProcessSheetSubScheduleService processSheetSubSchedulesService
            )
        {
            _processSheetSubSchedulesService = processSheetSubSchedulesService;
        }

        // GET: SubSchedule
        public ActionResult Index()
        {
            ViewBag.Title = "SubSchedule";
            ViewBag.PasscodeLength = ConfigurationManager.AppSettings["PasscodeLength"];
            return View();
        }

        public ActionResult SyncSubSchedulesFromProjectSheet()
        {
            return View();
        }

        public ActionResult GetSubSchedulePicklistViewByProject(Guid projectSheetId)
        {
            try
            {
                var result = _processSheetSubSchedulesService.GetSubSchedulePicklistByProjectSheet(projectSheetId);
                return PartialView("_subSchedulePicklist", result);
            }
            catch (Exception ex)
            {
                Log.Error($"SubSchedules-{ex.Message}", ex);
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "Error");
            }
        }

        public JsonResult QueueSubScheduleData()
        {
            try
            {
                var result = _processSheetSubSchedulesService.SyncProjectSheetWithSubScheduleProcess();
                if (result)
                {
                    return Json(new { success = true, data = "", message = "Project Sheet data successfully imported to Process Sheet Sub-Schedules." }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, data = "", message = "Error occurred while importing from Project Sheet data to Process Sheet Sub-Schedules." }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                Log.Error($"SubSchedules-{ex.Message}", ex);
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetSubSchedules()
        {
            try
            {
                var result = _processSheetSubSchedulesService.GetSubSchedules();
                return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error($"SubSchedules-{ex.Message}", ex);
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetSubSchedulePicklistByProject(Guid projectSheetId)
        {
            try
            {
                var result = _processSheetSubSchedulesService.GetSubSchedulePicklistByProjectSheet(projectSheetId);
                if (result == null)
                {
                    return Json(new { success = false, data = "", message = "ProjectSheetId not found." }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error($"SubSchedules-{ex.Message}", ex);
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult ChangeSubSchedulePicklistStatus(ChangeSubSchedulePickListStatusDTO pickListStatus)
        {
            try
            {
                if (pickListStatus == null || pickListStatus.Id == Guid.Empty || pickListStatus.ProjectSheetId == Guid.Empty)
                {
                    return Json(new { success = false, data = "", message = "Invalid request." }, JsonRequestBehavior.AllowGet);
                }

                string checkPickList = _processSheetSubSchedulesService.CheckPickListChangeStatus(pickListStatus);
                if (checkPickList == "")
                {
                    var result = _processSheetSubSchedulesService.ChangeSubSchedulePickListStatus(pickListStatus);
                    return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, data = "", message = checkPickList }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                Log.Error($"SubSchedules-{ex.Message}", ex);
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}