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

        public JsonResult GetMaterials()
        {
            try
            {
                var result = _processSheetMaterialsService.GetMaterials();
                return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error($"SubSchedules-{ex.Message}", ex);
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}