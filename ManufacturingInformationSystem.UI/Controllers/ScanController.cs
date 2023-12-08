using ManufacturingInformationSystem.Data;
using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.UI.HubCollection;
using Newtonsoft.Json;
using Repository.Pattern.Infrastructure.Core;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    [AllowAnonymous]
    public class ScanController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUserManagementService _userManagementService;
        private readonly ISendEmailService _sendEmailService;
        private readonly IRoleManagementService _roleManagementService;
        private readonly IBlacklistPasscodeService _blacklistPasscodeService;
        private readonly IProjectSheetService _projectSheetService;
        private readonly IStationService _stationService;
        private readonly IProcessSheetCTWTScheduleService _processSheetCTWTScheduleService;
        private readonly IProcessSheetMaterialsService _processSheetMaterialsService;


        private MessageNotification notificationService;
        public ScanController(IAuthenticationHelper authenticationHelper,
            IUserManagementService userManagementService,
            ISendEmailService sendEmailService,
            IRoleManagementService roleManagementService,
            IBlacklistPasscodeService blacklistPasscodeService,
            IProjectSheetService projectSheetService,
            IProcessSheetCTWTScheduleService processSheetCTWTScheduleService,
            IProcessSheetMaterialsService processSheetMaterialsService,
            IStationService stationService)
        {
            _authenticationHelper = authenticationHelper;
            _userManagementService = userManagementService;
            _sendEmailService = sendEmailService;
            _roleManagementService = roleManagementService;
            _blacklistPasscodeService = blacklistPasscodeService;
            _projectSheetService = projectSheetService;
            _stationService = stationService;
            _processSheetCTWTScheduleService = processSheetCTWTScheduleService;
            _processSheetMaterialsService = processSheetMaterialsService;
            this.notificationService = MessageNotification.Instance;
        }
        //
        // GET: /Scan/
        public ActionResult Index()
        {
            //var monthlySetGoals = _projectSheetService.GetMonthlySetGoals();
            //var monthlyOfflineGoals = _projectSheetService.GetMonthlyOfflineGoals();
            //notificationService.BroadcastStationChangeEvent(new ProjectGoals() { name="test"}, monthlySetGoals, monthlyOfflineGoals);
            ViewBag.PasscodeLength = ConfigurationManager.AppSettings["PasscodeLength"];
            return View();
        }

        /// <summary>
        /// Check if Barcode is appropriate
        /// </summary>
        /// <param name="projectNumber">Barcode</param>
        /// <returns></returns>
        public JsonResult CheckAppropriateProjectBarcode(string projectBarcode)
        {
            if (!string.IsNullOrEmpty(projectBarcode.Trim()))
            {
                bool result = _projectSheetService.CheckProjectNumberExist(projectBarcode.Trim());
                if (!result)
                {
                    return Json(new { success = false }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { success = true }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpGet]
        public ActionResult GetProjectDetails(string projectBarcode)
        {
            var result = _projectSheetService.GetAllProjectSheet().Where(q => q.BarcodeNumber == projectBarcode.Trim())
                .OrderByDescending(p=>p.CreatedDate).FirstOrDefault();
            return View("_ProjectDetails", result);
        }

        public JsonResult CheckAppropriateBarCode(string barCode, string projectNumber)
        {
            if (!string.IsNullOrEmpty(barCode.Trim()))
            {
                bool result = _stationService.CheckBarCodeExist(barCode.Trim(), projectNumber.Trim());
                if (!result)
                {
                    return Json(new { success = false }, JsonRequestBehavior.AllowGet);
                }
                var stationName = _stationService.GetAllStation().Where(q => q.BarCode == barCode.Trim()).Select(x => x.Caption).FirstOrDefault();
                return Json(new { success = true, stationName = stationName }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult CheckIfScanAtSameStation(string stationBarcode, string projectBarcode)
        {
            var result = _stationService.checkIfScanAtSameStation(projectBarcode, stationBarcode);
            return Json(new { success = result }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SubmitScan(string barCode, string projectNumber, string passCode)
        {
            var user = _userManagementService.GetAllUser().Where(q => q.Passcode == passCode).FirstOrDefault();

            var validationResult = this._stationService.CanProjectBeScanned(barCode.Trim(), projectNumber.Trim());
            if(!validationResult.Output)
            {
                return Json(new
                {
                    success = validationResult.Output,
                    message = validationResult.Message
                }, JsonRequestBehavior.AllowGet);
            }
            var paintScanresult = this._stationService.CanProjectBeScannedForPaintStation(barCode.Trim(), projectNumber.Trim());
            if (!paintScanresult.Output)
            {
                return Json(new
                {
                    success = paintScanresult.Output,
                    message = paintScanresult.Message
                }, JsonRequestBehavior.AllowGet);
            }
           
            var userCanScan = false;
            
            if (user != null && user.Id != Guid.Empty)
            {
                using (ApplicationDBContext ctx = new ApplicationDBContext())
                {
                    var query = ((from applicationRoleModule in ctx.ApplicationRoleModule.AsNoTracking()
                                  join applicationUserRole in ctx.ApplicationUserRole.AsNoTracking()
                                  on applicationRoleModule.ApplicationRoleId equals applicationUserRole.RoleId
                                  where applicationUserRole.UserId == user.Id
                                  select applicationRoleModule.ApplicationModule.Name).ToList()).Union(
                                ctx.ApplicationUserModule.Where(x => x.ApplicationUserId == user.Id).Select(y => y.ApplicationModule.Name).ToList()).Distinct().ToList();

                    userCanScan = query.Where(x => x == "ScanUI").Any();
                }
            }

            if (!userCanScan)
            {
                return Json(new { success = false, message = "You are not authorized to scan at stations." }, JsonRequestBehavior.AllowGet);
            }

            passCode = passCode.Trim();
            var intPassCode = Int32.Parse(passCode);
            var isBlackListed = _blacklistPasscodeService.GetAllData().Where(q => q.Passcode == intPassCode).ToList();
            if (isBlackListed.Count > 0)
            {
                return Json(new { success = false }, JsonRequestBehavior.AllowGet);
            }

            //var user = _userManagementService.GetAllUser().Where(q => Crypto.VerifyHashedPassword(q.Passcode, passCode)).FirstOrDefault();

            if (user != null && user.Id != Guid.Empty)
            {
                string processingStage = "";
                var result = _stationService.SubmitScan(barCode.Trim(), projectNumber.Trim(), user.Id, out processingStage);
                if (!result.Output)
                {
                    return Json(new { success = false, message = "Query cannot be processed at the moment." }, JsonRequestBehavior.AllowGet);
                }

                var goals = JsonConvert.DeserializeObject<ProjectGoalsDTO>(result.Data);
                var plannedSetGoals = goals.plannedSetGoals;
                var plannedOfflineGoals = goals.plannedOfflineGoals;
                //var monthlySetGoals = _projectSheetService.GetMonthlySetGoals();
                var monthlyOfflineGoals = _projectSheetService.GetMonthlyOfflineGoals();
                notificationService.BroadcastStationChangeEvent(plannedSetGoals, plannedOfflineGoals, monthlyOfflineGoals);

                if (processingStage == "Set Station")
                {
                    // Broadcast remove from subschedule
                    string[] pNum = projectNumber.Split('-');
                    if (pNum.Length == 2)
                    {
                        notificationService.BroadcastRemoveSubScheduleEvent(pNum[1].Trim());                       
                    }

                    // Broadcast CTWT SET Stage change event
                    var ctwtScheduleList = _processSheetCTWTScheduleService.GetCTWTSchedules();
                    notificationService.BroadcastCTWTSchedulePicklistChangeEvent(ctwtScheduleList);

                    // Broadcast Materials SET Stage change event
                    var materialsList = _processSheetMaterialsService.GetMaterials();
                    notificationService.BroadcastMaterialsChangeEvent(materialsList);
                }
                else if (processingStage == "Offline Station")
                {
                    // Broadcast remove from CTWT Schedule
                    string[] pNum = projectNumber.Split('-');
                    if (pNum.Length == 2)
                    {
                        notificationService.BroadcastRemoveCTWTScheduleEvent(pNum[1].Trim());
                    }
                }
                else if (processingStage == "Closed Station")
                {
                    // Broadcast remove from Materials Status
                    string[] pNum = projectNumber.Split('-');
                    if (pNum.Length == 2)
                    {
                        notificationService.BroadcastRemoveMaterialsEvent(pNum[1].Trim());
                    }
                }
            }
            else
            {
                return Json(new { success = false, message = "Wrong Passcode" }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { success = true }, JsonRequestBehavior.AllowGet);
        }
    }
}