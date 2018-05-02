using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.UI.Models;
using Repository.Pattern.Infrastructure.Core;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;
using ManufacturingInformationSystem.UI.Utility;
using System.Data.Entity;
using ManufacturingInformationSystem.UI.CustomAttribute;
using ManufacturingInformationSystem.UI.HubCollection;
using Newtonsoft.Json;

namespace ManufacturingInformationSystem.UI.Controllers
{
    [Authorize]
    public class ProjectSheetScheduleController : Controller
    {

        #region Initialization


        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IProjectSheetScheduleService _projectSheetScheduleService;
        private readonly IProjectSheetService _projectSheetService;
        private readonly IProcessingStageService _processStageService;

        private MessageNotification notificationService;


        public ProjectSheetScheduleController(IAuthenticationHelper authenticationHelper,
            IProjectSheetScheduleService projectSheetScheduleService,
            IProjectSheetService projectSheetService,
            IProcessingStageService processStageService)
        {
            this._authenticationHelper = authenticationHelper;
            this._projectSheetScheduleService = projectSheetScheduleService;
            this._projectSheetService = projectSheetService;
            this._processStageService = processStageService;
            this.notificationService = MessageNotification.Instance;
        }

        #endregion

        [CustomAuthorize(Module = "ProjectSheetManagement")]
        public ActionResult Index()
        {
            ViewBag.ProcessStage = new SelectList(this._processStageService.GetAllProcessingStage().Where(x => x.Name == "Set Station" || x.Name == "Offline Station").ToList(), "Id", "Caption");
            return View();
        }

        [CustomAuthorize(Module = "ProjectSheetManagement")]
        public ActionResult GetAllProjectsForSchedule(jQueryDataTableParamModel param, Guid processingStageId)
        {
            var _lastStage = _processStageService.GetAllProcessingStage().OrderByDescending(x => x.SequenceNumber).FirstOrDefault();
            var projectSheet = this._projectSheetService.GetAllProjectSheet().Where(x => x.CurrentStation.ProcessingStageId != _lastStage.Id && x.SequenceNumber > 0);
            IQueryable<ProjectSheet> filteredProjectSheet = projectSheet;
            var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);
            Expression<Func<ProjectSheet, string>> orderingFunction = (c =>
                sortColumnIndex == 1 ? c.ProjectNumber.ToString() : c.ProjectNumber.ToString()
                );

            var sortDirection = Request["sSortDir_0"];

            if (sortDirection == "asc")
            {
                filteredProjectSheet = filteredProjectSheet.OrderBy(orderingFunction).AsQueryable();
            }
            else
            {
                filteredProjectSheet = filteredProjectSheet.OrderByDescending(orderingFunction).AsQueryable();
            }

            var displayedProjectSheetList = filteredProjectSheet.Skip(param.iDisplayStart).Take(param.iDisplayLength == 0 ? 10 : param.iDisplayLength).ToList();

            var _todaysScheculedProject = _projectSheetScheduleService.GetAllProjectSheetSchedule().Where(x => DbFunctions.TruncateTime(x.ScheduledDate) == DbFunctions.TruncateTime(DateTime.Now) && x.ProcessingStageId == processingStageId);
            var result = displayedProjectSheetList.Select(c => new
            {
                Id = c.Id,
                SequenceNumber = c.SequenceNumber,
                c.ProjectNumber,
                PlannedSetDate = c.PlannedSetDate.HasValue ? c.PlannedSetDate.Value.ToApplicationDateString() : string.Empty,
                PlannedOfflineDate = c.PlannedOfflineDate.HasValue ? c.PlannedOfflineDate.Value.ToApplicationDateString() : string.Empty,
                IsScheduled = _todaysScheculedProject.Where(x => x.ProjectSheetId == c.Id).Any() ? true : false
            });

            return Json(new
            {
                param.sEcho,
                iTotalRecords = projectSheet.Count(),
                iTotalDisplayRecords = filteredProjectSheet.Count(),
                aaData = result,
            }, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        [CustomAuthorize(Module = "ProjectSheetManagement")]
        public ActionResult SaveScheduleList(List<ProjectSheetSchedule> entity)
        {
            try
            {
                var result = _projectSheetScheduleService.SaveProjectScheduleList(entity);
                if (result.Output)
                {
                    var _data = JsonConvert.DeserializeObject<ProjectGoalsDTO>(result.Data);

                    var plannedSetGoals = _data.plannedSetGoals;
                    var plannedOfflineGoals = _data.plannedOfflineGoals;
                    var monthlySetGoals = _projectSheetService.GetMonthlySetGoals();
                    var monthlyOfflineGoals = _projectSheetService.GetMonthlyOfflineGoals();

                    notificationService.BroadcastStationChangeEvent(plannedSetGoals, plannedOfflineGoals,monthlyOfflineGoals);

                }

                return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "The query cannnot be processed because of error." }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        [CustomAuthorize(Module = "ProjectSheetManagement")]
        public ActionResult SaveSchedule(ProjectSheetSchedule entity)
        {
            try
            {
                if (entity.IsDisplayed)
                {
                    var projectSheet = _projectSheetService.GetById(entity.ProjectSheetId);
                    if (!projectSheet.PlannedSetDate.HasValue)
                    {
                        return Json(new { success = false, message = "Can't Schedule the project. Planned Set Date is not set in the respective project sheet." }, JsonRequestBehavior.AllowGet);

                    }
                }
                var result = _projectSheetScheduleService.SaveProjectSchedule(entity);
                if (result.Output)
                {
                   // var monthlySetGoals = _projectSheetService.GetMonthlySetGoals();
                    var monthlyOfflineGoals = _projectSheetService.GetMonthlyOfflineGoals();
                    if (entity.IsDisplayed)
                    {
                        var _data = JsonConvert.DeserializeObject<ProjectGoalsDTO>(result.Data);
                        var plannedSetGoals = _data.plannedSetGoals;
                        var plannedOfflineGoals = _data.plannedOfflineGoals;
                        notificationService.BroadcastStationChangeEvent(plannedSetGoals, plannedOfflineGoals,monthlyOfflineGoals);
                    }
                    else//remove from velocity index
                    {
                        notificationService.broadcastProjectUnScheduled("Set Station", result.Data,monthlyOfflineGoals);
                        notificationService.broadcastProjectUnScheduled("Offline Station", result.Data,monthlyOfflineGoals);

                    }

                }

                return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "The query cannnot be processed because of error." }, JsonRequestBehavior.AllowGet);
            }
        }

        [CustomAuthorize(Module = "ProjectSheetManagement")]
        public ActionResult UndoSchedule(Guid projectId, Guid processStageId)
        {
            try
            {
                var result = _projectSheetScheduleService.UndoSchedule(projectId, processStageId);
                if (result.Output)
                {
                    var stationName = _processStageService.GetAllProcessingStage().FirstOrDefault(x => x.Id == processStageId).Name;
                    var monthlySetGoals = _projectSheetService.GetMonthlySetGoals();
                    var monthlyOfflineGoals = _projectSheetService.GetMonthlyOfflineGoals();
                    notificationService.broadcastProjectUnScheduled(stationName, result.Data,monthlyOfflineGoals);
                }
                return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "The query cannnot be processed because of error." }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}