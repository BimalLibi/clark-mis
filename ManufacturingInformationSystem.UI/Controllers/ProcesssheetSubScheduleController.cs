using ManufacturingInformationSystem.Entities.DTOModel;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Linq;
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
            return View();
        }

        public ActionResult SyncSubSchedulesFromProjectSheet()
        {
            return View();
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
                var path = Server.MapPath("~/logs/");
                System.IO.File.WriteAllText(path + "SubSchedules-" + DateTime.Now.Ticks + ".txt", ex.ToString());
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
                var path = Server.MapPath("~/logs/");
                System.IO.File.WriteAllText(path + "SubSchedules-" + DateTime.Now.Ticks + ".txt", ex.ToString());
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
                var path = Server.MapPath("~/logs/");
                System.IO.File.WriteAllText(path + "SubSchedules-" + DateTime.Now.Ticks + ".txt", ex.ToString());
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
                var path = Server.MapPath("~/logs/");
                System.IO.File.WriteAllText(path + "SubSchedules-" + DateTime.Now.Ticks + ".txt", ex.ToString());
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}