using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.UI.HubCollection;
using Repository.Pattern.Repositories;
using Service.Pattern.Service;
using Service.Pattern.Utilities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    public class ProcessSheetMaterialsController : Controller
    {
        private readonly IProcessSheetSubScheduleService _processSheetSubSchedulesService;
        private readonly IProjectSheetService _projectSheetService;
        private readonly IStoredProcedureRepository _storedProcedureRepository;
        private readonly IUserManagementService _userManagementService;
        private readonly IBlacklistPasscodeService _blacklistPasscodeService;
        private readonly IProcessSheetMaterialsService _processSheetMaterialsService;
        private MessageNotification _notificationService;

        public ProcessSheetMaterialsController(
            IProcessSheetSubScheduleService processSheetSubSchedulesService,
            IProjectSheetService projectSheetService,
            IStoredProcedureRepository storedProcedureRepository,
            IUserManagementService userManagementService,
            IBlacklistPasscodeService blacklistPasscodeService,
            IProcessSheetMaterialsService processSheetMaterialsService
            )
        {
            _processSheetSubSchedulesService = processSheetSubSchedulesService;
            _projectSheetService = projectSheetService;
            _storedProcedureRepository = storedProcedureRepository;
            _notificationService = MessageNotification.Instance;
            _userManagementService = userManagementService;
            _blacklistPasscodeService = blacklistPasscodeService;
            _processSheetMaterialsService = processSheetMaterialsService;
        }


        // GET: ProcessSheetMaterials
        public ActionResult Index()
        {
            ViewBag.Title = "Materials";
            ViewBag.PasscodeLength = ConfigurationManager.AppSettings["PasscodeLength"];
            return View();
        }

        public JsonResult QueueMaterialsData()
        {
            try
            {
                var result = _processSheetMaterialsService.SyncProjectSheetWithMaterials();
                if (result)
                {
                    // Broadcast to Materials
                    var materialsList = _processSheetMaterialsService.GetMaterials();
                    _notificationService.BroadcastMaterialsChangeEvent(materialsList);

                    return Json(new { success = true, data = "", message = "Project Sheet data successfully imported." }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, data = "", message = "Error occurred while importing from Project Sheet to Materials." }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                Log.Error($"Materials-{ex.Message}", ex);
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }

        //public JsonResult RemoveCompletedProjectNumberFromMaterials()
        //{
        //    try
        //    {
        //        var projectSheetIdList = _processSheetMaterialsService.UnShcheduleFromMaterials();
        //        if(projectSheetIdList.Count > 0)
        //        {
        //            // Broadcast to Materials
        //            _notificationService.BroadcastRemoveMaterialsEvent(projectSheetIdList);
        //        }                

        //        return Json(new { success = true, data = "", message = "Materials Status successfully updated." }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error($"Materials-{ex.Message}", ex);
        //        return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
        //    }
        //}

        public JsonResult GetMaterials()
        {
            try
            {
                var result = _processSheetMaterialsService.GetMaterials();
                return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error($"Materials-{ex.Message}", ex);
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetMaterialsStageStatus(MaterialsProcessStageDTO materialStatus)
        {
            try
            {
                var result = _processSheetMaterialsService.GetMaterialStageStatus(materialStatus);
                return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error($"Materials-{ex.Message}", ex);
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult ChangeMaterialsStageStatus(MaterialsProcessStageDTO materialStatus)
        {
            try
            {
                if (materialStatus == null || materialStatus.Id == Guid.Empty || materialStatus.ProjectSheetId == Guid.Empty)
                {
                    return Json(new { success = false, data = "", message = "Invalid request." }, JsonRequestBehavior.AllowGet);
                }

                if (string.IsNullOrEmpty(materialStatus.Passcode))
                {
                    return Json(new { success = false, data = "", message = "Passcode is invalid." }, JsonRequestBehavior.AllowGet);
                }

                string checkMaterialsStatus = _processSheetMaterialsService.CheckMaterialsChangeStatus(materialStatus);
                if (checkMaterialsStatus == "")
                {
                    var result = _processSheetMaterialsService.UpdateMaterialsProcessingStage(materialStatus);
                    var materialList = _processSheetMaterialsService.GetMaterials();
                    _notificationService.BroadcastMaterialsChangeEvent(materialList);

                    return Json(new { success = true, data = "" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, data = "", message = checkMaterialsStatus }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                Log.Error($"Materials-{ex.Message}", ex);
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}