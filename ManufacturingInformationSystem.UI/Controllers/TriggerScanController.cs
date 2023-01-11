using ManufacturingInformationSystem.Data;
using ManufacturingInformationSystem.Entities.Constants;
using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.UI.HubCollection;
using Microsoft.AspNet.Identity;
using Newtonsoft.Json;
using Repository.Pattern.Infrastructure.Core;
using Repository.Pattern.Repositories;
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
        private readonly ITruckModelService _truckModelService;
        private readonly ITruckModelCategoryService _truckMCService;
        private readonly IProcessingStageRepository _processStageRepo;

        public TriggerScanController(IAuthenticationHelper authenticationHelper,
            IUserManagementService userManagementService,
            ISendEmailService sendEmailService,
            IRoleManagementService roleManagementService,
            IBlacklistPasscodeService blacklistPasscodeService,
            IProjectSheetService projectSheetService,
            IProcessSheetCTWTScheduleService processSheetCTWTScheduleService,
            IProcessSheetMaterialsService processSheetMaterialsService,
            IStationService stationService,
            ITruckModelService truckModelService,
            ITruckModelCategoryService truckMCService,
            IProcessingStageRepository processStageRepo)
        {

            _projectSheetService = projectSheetService;
            _stationService = stationService;
            _processSheetCTWTScheduleService = processSheetCTWTScheduleService;
            _processSheetMaterialsService = processSheetMaterialsService;
            this.notificationService = MessageNotification.Instance;
            _truckModelService = truckModelService;
            _truckMCService = truckMCService;
            _processStageRepo = processStageRepo;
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

        public Guid GetRecheckStationId(Guid ProjectSheetId)
        {
            var projectSheet = _projectSheetService.GetById(ProjectSheetId);
            var barCode = projectSheet.BarcodeNumber; //HV-208858

            var truckModel = _truckModelService.GetById(projectSheet.TruckModelId);
            var truckModelCategory = _truckMCService.GetAllCategory();
            var assemblyLine = truckModelCategory.Where(x => x.Id == truckModel.TruckModelCategoryId);
            var recheckStationId = _processStageRepo.TableAsNoTracking.Where(x => x.Name == ProcessingStageConstants.RECHECK_STATION).FirstOrDefault().Id;

            var assemblyCode = barCode.Substring(0, barCode.IndexOf("-")); //HV

            var station = _stationService.GetAllStation();

            var recheckStation = new Station();
            if (assemblyCode == "HV")
            {
                recheckStation = station.Where(x => x.Name == "HV-RecheckStation").FirstOrDefault();
            }
            else if (assemblyCode == "LV")
            {
                recheckStation = station.Where(x => x.Name == "LV-RecheckStation").FirstOrDefault();
            }
            else
            {
                recheckStation = station.Where(x => x.Name == "CL3-RecheckStation").FirstOrDefault();
            }

            return recheckStation.Id;

        }
    }
}