using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.UI.HubCollection;
using Newtonsoft.Json;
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
    public class ProcessSheetSubScheduleController : Controller
    {
        private readonly IProcessSheetSubScheduleService _processSheetSubSchedulesService;
        private readonly IProjectSheetService _projectSheetService;
        private readonly IStoredProcedureRepository _storedProcedureRepository;
        private readonly IUserManagementService _userManagementService;
        private readonly IBlacklistPasscodeService _blacklistPasscodeService;
        private readonly IProcessSheetCTWTScheduleService _processSheetCTWTSchedulesService;
        private readonly IProcessSheetMaterialsService _processSheetMaterialsService;
        private MessageNotification _notificationService;

        public ProcessSheetSubScheduleController(
            IProcessSheetSubScheduleService processSheetSubSchedulesService,
            IProjectSheetService projectSheetService,
            IStoredProcedureRepository storedProcedureRepository,
            IUserManagementService userManagementService,
            IBlacklistPasscodeService blacklistPasscodeService,
            IProcessSheetCTWTScheduleService processSheetCTWTSchedulesService,
            IProcessSheetMaterialsService processSheetMaterialsService
            )
        {
            _processSheetSubSchedulesService = processSheetSubSchedulesService;
            _projectSheetService = projectSheetService;
            _storedProcedureRepository = storedProcedureRepository;
            _notificationService = MessageNotification.Instance;
            _userManagementService = userManagementService;
            _blacklistPasscodeService = blacklistPasscodeService;
            _processSheetCTWTSchedulesService = processSheetCTWTSchedulesService;
            _processSheetMaterialsService = processSheetMaterialsService;
        }

        // GET: SubSchedule
        public ActionResult Index()
        {
            ViewBag.Title = "Sub Schedule";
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

        public JsonResult QueueSubScheduleData(bool fromConsole = false)
        {
            try
            {
                var result = _processSheetSubSchedulesService.SyncProjectSheetWithSubScheduleProcess(fromConsole);
                if (result)
                {
                    // Broadcast to Sub Schedule Status
                    var subScheduleList = _processSheetSubSchedulesService.GetSubSchedules();
                    _notificationService.BroadcastSubSchedulePicklistChangeEvent(subScheduleList);

                    if (!fromConsole)
                    {
                        // Broadcast to CTWT Status
                        var ctwtScheduleList = _processSheetCTWTSchedulesService.GetCTWTSchedules();
                        _notificationService.BroadcastCTWTSchedulePicklistChangeEvent(ctwtScheduleList);

                        // Broadcast to Materials
                        var materialsList = _processSheetMaterialsService.GetMaterials();
                        _notificationService.BroadcastMaterialsChangeEvent(materialsList);
                    }

                    return Json(new { success = true, data = "", message = "Project Sheet data successfully synced." }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, data = "", message = "Error occurred while syncing Project Sheet data." }, JsonRequestBehavior.AllowGet);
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

                var projectnumber = _projectSheetService.GetById(pickListStatus.ProjectSheetId)?.ProjectNumber;
                Log.Info($"SubSchedules- Project Number: {projectnumber} => Changing {pickListStatus.SubScheduleProcessingStageName} stage status to {(pickListStatus.IsCompleted ? "Completed" : "Incomplete")}.");

                string checkPickList = _processSheetSubSchedulesService.CheckPickListChangeStatus(pickListStatus);
                if (checkPickList == "")
                {
                    bool? isAllComplete;
                    var result = _processSheetSubSchedulesService.ChangeSubSchedulePickListStatus(pickListStatus, out isAllComplete);
                    var subScheduleList = _processSheetSubSchedulesService.GetSubSchedules();
                    _notificationService.BroadcastSubSchedulePicklistChangeEvent(subScheduleList);
                    Log.Info($"SubSchedules- Project Number: {projectnumber} => {pickListStatus.SubScheduleProcessingStageName} stage status changed to {(pickListStatus.IsCompleted ? "Completed" : "Incomplete")}.");
                    if (isAllComplete == true || isAllComplete == null)
                    {
                        if (isAllComplete == true) // Broadcast to production status
                        {
                            List<Guid> _ids = new List<Guid>();
                            _ids.Add(pickListStatus.ProjectSheetId);
                            var data = _projectSheetService.GetGoalsByIds(_ids);
                            var plannedSetGoals = data.plannedSetGoals;
                            var plannedOfflineGoals = data.plannedOfflineGoals;
                            var monthlyOfflineGoals = _projectSheetService.GetMonthlyOfflineGoals();
                            _notificationService.BroadcastStationChangeEvent(plannedSetGoals, plannedOfflineGoals, monthlyOfflineGoals);
                            Log.Info($"SubSchedules- Project Number: {projectnumber} => Subschedule stage completed and published in Production Status Screen");
                        }

                        // Materials broadcast
                        var materialsList = _processSheetMaterialsService.GetMaterials();
                        _notificationService.BroadcastMaterialsChangeEvent(materialsList);

                        // CTWT broadcast
                        var ctwtScheduleList = _processSheetCTWTSchedulesService.GetCTWTSchedules();
                        _notificationService.BroadcastCTWTSchedulePicklistChangeEvent(ctwtScheduleList);
                    }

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

        public ActionResult WIPTraveler(Guid projectSheetId)
        {
            var result = new Rotativa.ActionAsPdf("GetSubScheduleForPrint", new { projectSheetId });
            return result;
        }

        public ActionResult GetSubScheduleForPrint(Guid projectSheetId)
        {
            var result = _storedProcedureRepository.GetSubSchedulesPickListPrintByProjectSheet(projectSheetId);
            return View(result);
        }

        [HttpPost]
        public JsonResult ValidatePasscodeForPrint(string passCode)
        {
            var user = _userManagementService.GetAllUser().Where(q => q.Passcode == passCode).FirstOrDefault();
            List<string> modules = new List<string>();
            if (user != null && user.Id != Guid.Empty)
            {
                modules = _userManagementService.GetUserModules(user.Id);

            }

            if (user == null || user.Id == Guid.Empty)
            {
                return Json(new { success = false, message = "Invalid Passcode!!!" }, JsonRequestBehavior.AllowGet);
            }

            passCode = passCode.Trim();
            var intPassCode = Int32.Parse(passCode);
            var isBlackListed = _blacklistPasscodeService.GetAllData().Where(q => q.Passcode == intPassCode).Any();
            if (isBlackListed)
            {
                return Json(new { success = false, message = "Invalid Passcode!!" }, JsonRequestBehavior.AllowGet);
            }

            if (!modules.Contains("PrintPickList"))
            {
                return Json(new { success = false, message = "You are not authorized to access this feature." }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                success = true,
                message = ""
            }, JsonRequestBehavior.AllowGet);

        }
    }
}