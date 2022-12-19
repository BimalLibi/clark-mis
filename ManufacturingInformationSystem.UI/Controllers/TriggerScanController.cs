using ManufacturingInformationSystem.Data;
using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.UI.HubCollection;
using Microsoft.AspNet.Identity;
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
    public class TriggerScanController : Controller
    {
        private readonly IProjectSheetService _projectSheetService;
        private readonly IStationService _stationService;
        private readonly IProcessSheetCTWTScheduleService _processSheetCTWTScheduleService;
        private readonly IProcessSheetMaterialsService _processSheetMaterialsService;
        private MessageNotification notificationService;

        public TriggerScanController(IAuthenticationHelper authenticationHelper,
            IUserManagementService userManagementService,
            ISendEmailService sendEmailService,
            IRoleManagementService roleManagementService,
            IBlacklistPasscodeService blacklistPasscodeService,
            IProjectSheetService projectSheetService,
            IProcessSheetCTWTScheduleService processSheetCTWTScheduleService,
            IProcessSheetMaterialsService processSheetMaterialsService,
            IStationService stationService)
        {

            _projectSheetService = projectSheetService;
            _stationService = stationService;
            _processSheetCTWTScheduleService = processSheetCTWTScheduleService;
            _processSheetMaterialsService = processSheetMaterialsService;
            this.notificationService = MessageNotification.Instance;
        }
        // GET: TriggerScan
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult TriggerScan(Guid stationId, Guid projectSheetId, Guid userId)
        {           
            var result = _stationService.TriggerScan(stationId, projectSheetId, userId);
            return Json(new { success = true, message = "Scan Trigger Success" }, JsonRequestBehavior.AllowGet);
        }
    }
}