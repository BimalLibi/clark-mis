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
        // GET: TriggerScan
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult TriggerScan(Guid stationId, Guid projectSheetId)
        {
            //var user = _userManagementService.GetAllUser().Where(q => q.Passcode == passCode).FirstOrDefault();
            var projectSheet = _projectSheetService.GetById(projectSheetId);

            //var validationResult = this._stationService.CanProjectBeScanned(projectSheet.BarcodeNumber.Trim(), projectSheet.ProjectNumber.Trim());
            //if (!validationResult.Output)
            //{
            //    return Json(new
            //    {
            //        success = validationResult.Output,
            //        message = validationResult.Message
            //    }, JsonRequestBehavior.AllowGet);
            //}

            //var userCanScan = false;

            //if (user != null && user.Id != Guid.Empty)
            //{
            //    using (ApplicationDBContext ctx = new ApplicationDBContext())
            //    {
            //        var query = ((from applicationRoleModule in ctx.ApplicationRoleModule.AsNoTracking()
            //                      join applicationUserRole in ctx.ApplicationUserRole.AsNoTracking()
            //                      on applicationRoleModule.ApplicationRoleId equals applicationUserRole.RoleId
            //                      where applicationUserRole.UserId == user.Id
            //                      select applicationRoleModule.ApplicationModule.Name).ToList()).Union(
            //                    ctx.ApplicationUserModule.Where(x => x.ApplicationUserId == user.Id).Select(y => y.ApplicationModule.Name).ToList()).Distinct().ToList();

            //        userCanScan = query.Where(x => x == "ScanUI").Any();
            //    }
            //}

            //if (!userCanScan)
            //{
            //    return Json(new { success = false, message = "You are not authorized to scan at stations." }, JsonRequestBehavior.AllowGet);
            //}

            //passCode = passCode.Trim();
            //var intPassCode = Int32.Parse(passCode);
            //var isBlackListed = _blacklistPasscodeService.GetAllData().Where(q => q.Passcode == intPassCode).ToList();
            //if (isBlackListed.Count > 0)
            //{
            //    return Json(new { success = false }, JsonRequestBehavior.AllowGet);
            //}
            //if (user != null && user.Id != Guid.Empty)
            //{
                var userId = Guid.Parse(User.Identity.GetUserId()); 
            
                string processingStage = "";
                var result = _stationService.TriggerScan(stationId, projectSheetId, userId, out processingStage);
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
                    string[] pNum = projectSheet.ProjectNumber.Split('-');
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
                    string[] pNum = projectSheet.ProjectNumber.Split('-');
                    if (pNum.Length == 2)
                    {
                        notificationService.BroadcastRemoveCTWTScheduleEvent(pNum[1].Trim());
                    }
                }
                else if (processingStage == "Closed Station")
                {
                    // Broadcast remove from Materials Status
                    string[] pNum = projectSheet.ProjectNumber.Split('-');
                    if (pNum.Length == 2)
                    {
                        notificationService.BroadcastRemoveMaterialsEvent(pNum[1].Trim());
                    }
                }
            //}
            //else
            //{
            //    return Json(new { success = false, message = "Wrong Passcode" }, JsonRequestBehavior.AllowGet);
            //}

            return Json(new { success = true }, JsonRequestBehavior.AllowGet);

        }
    }
}