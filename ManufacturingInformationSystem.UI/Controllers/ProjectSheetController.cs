using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.UI.CustomAttribute;
using ManufacturingInformationSystem.UI.Models;
using Repository.Pattern.Infrastructure.Core;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;
using ManufacturingInformationSystem.UI.Utility;
using ManufacturingInformationSystem.Entities.DTOModel;
using System.IO;
using System.Text.RegularExpressions;
using System.Configuration;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml;
using System.Globalization;
using ManufacturingInformationSystem.UI.HubCollection;
using Newtonsoft.Json;
namespace ManufacturingInformationSystem.UI.Controllers
{
    public class ProjectSheetController : Controller
    {

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IProjectSheetService _projectSheetService;
        private readonly ITruckModelService _truckModelService;
        private readonly IStationService _stationService;
        private readonly ICommonService _commonService;
        private readonly IProjectSheetStationScanLogService _projectSheetStationScanLogService;
        private readonly IProjectSheetScheduleService _projectSheetScheduleService;
        private readonly IProcessingStageService _processStageService;
        private readonly ITruckModelCategoryService _truckModelCategoryService;
        private MessageNotification notificationService;
        private readonly ISendEmailService _emailService;

        public ProjectSheetController(IAuthenticationHelper authenticationHelper,
            IProjectSheetService projectSheetService,
            ITruckModelService truckModelService,
            IStationService stationService,
            ICommonService commonService,
            IProjectSheetStationScanLogService projectSheetStationScanLogService,
            IProjectSheetScheduleService projectSheetScheduleService,
            IProcessingStageService processStageService,
            ITruckModelCategoryService truckModelCategoryService,
            ISendEmailService emailService,
            ISequenceMigrationService sequenceMigrationService
        )
        {
            _authenticationHelper = authenticationHelper;
            _projectSheetService = projectSheetService;
            _truckModelService = truckModelService;
            _stationService = stationService;
            _commonService = commonService;
            _projectSheetStationScanLogService = projectSheetStationScanLogService;
            _projectSheetScheduleService = projectSheetScheduleService;
            _processStageService = processStageService;
            _truckModelCategoryService = truckModelCategoryService;
            this.notificationService = MessageNotification.Instance;
            this._emailService = emailService;
            this._sequenceMigrationService = sequenceMigrationService;
        }

        #region ProjectSheet

        public static List<DirectoryBrowsingModel> filesAndFoldersList = new List<DirectoryBrowsingModel>();
        private readonly ISequenceMigrationService _sequenceMigrationService;

        [CustomAuthorize(Module = "ProjectSheetManagement")]
        public ActionResult Index()
        {
            var _truckModel = this._truckModelService.GetAllTruckModel().Where(x => x.IsActive == true).ToList().Select(x => new
            {
                x.Id,
                Caption = string.Format("{0} ({1})", x.Caption, x.TruckModelCategory.Caption)
            }).ToList();
            ViewBag.DateTypeList = new SelectList(this.GetDateTypeList(), "Key", "Value");
            ViewBag.TruckModelList = new SelectList(_truckModel, "Id", "Caption");
            ViewBag.TruckModelCategory = this._truckModelCategoryService.GetAllCategory().Where(x => x.IsActive == true).ToList();
            ViewBag.StationList = new SelectList(this._stationService.GetAllStation().ToList(), "Id", "Caption");
            return View();
        }



        [HttpPost]
        [CustomAuthorize(Module = "ProjectSheetManagement")]
        public JsonResult GetAllProjectSheets(jQueryDataTableParamModel param, string dateType = null, DateTime? from = null, DateTime? to = null, string currentStationIds = null, string projectNo = null, string truckModelIds = null, string truckCatIds = null, string keyword = null)
        {
            //_projectSheetService.ImportProjectSheetDataFromExcel();
            param.sEcho = Request.Params["draw"];
            param.iDisplayStart = Convert.ToInt32(Request.Params["start"]);
            param.sSearch = Request.Params["search[value]"];
            param.iDisplayLength = Convert.ToInt32(Request.Params["length"]);
            var sortDirection = Request.Params["order[0][dir]"];
            //var lastStage = _processStageService.GetAllProcessingStage().OrderByDescending(x => x.SequenceNumber).FirstOrDefault();
            var projectSheet = this._projectSheetService.GetAllProjectSheet();//.Where(x => x.CurrentStation.ProcessingStageId != lastStage.Id);
            IQueryable<ProjectSheet> filteredProjectSheetList = projectSheet;
            //var projectSheetIds = projectSheet.Select(x => x.Id).ToList();
            #region Search ProjectSheet
            if (!string.IsNullOrEmpty(currentStationIds))
            {
                var stationIds = currentStationIds.Split(',').Select(s => Guid.Parse(s)).ToList();
                filteredProjectSheetList = filteredProjectSheetList.Where(x => x.CurrentStationId != null && stationIds.Contains(x.CurrentStationId.Value));
                //filteredProjectSheetList = projectSheet.Where(x => stationIds.Contains(x.CurrentStationId.Value));
            }
            if (!string.IsNullOrEmpty(projectNo))
            {
                filteredProjectSheetList = filteredProjectSheetList.Where(x => x.ProjectNumber == projectNo.Trim());
            }
            if (!string.IsNullOrEmpty(truckModelIds))
            {
                var truckModels = truckModelIds.Split(',').Select(s => Guid.Parse(s)).ToList();
                filteredProjectSheetList = filteredProjectSheetList.Where(x => truckModels.Contains(x.TruckModelId));
            }

            if (!string.IsNullOrEmpty(truckCatIds))
            {
                var Ids = truckCatIds.Split(',').Select(s => Guid.Parse(s)).ToList();
                filteredProjectSheetList = filteredProjectSheetList.Where(x => Ids.Contains(x.TruckModel.TruckModelCategoryId));
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                filteredProjectSheetList = filteredProjectSheetList.Where(x => x.Keywords.Contains(keyword.Trim()));
            }

            if (!string.IsNullOrEmpty(dateType))
            {
                if (dateType.ToLower() == "importeddate")
                {
                    if (from.HasValue)
                    {
                        filteredProjectSheetList = filteredProjectSheetList.Where(x => DbFunctions.TruncateTime(x.CreatedDate) >= DbFunctions.TruncateTime(from.Value));
                    }
                    if (to.HasValue)
                    {
                        filteredProjectSheetList = filteredProjectSheetList.Where(x => DbFunctions.TruncateTime(x.CreatedDate) <= DbFunctions.TruncateTime(to.Value));
                    }
                }
                else if (dateType.ToLower() == "plannedsetdate")
                {
                    if (from.HasValue)
                    {
                        filteredProjectSheetList = filteredProjectSheetList.Where(x => DbFunctions.TruncateTime(x.PlannedSetDate) >= DbFunctions.TruncateTime(from.Value));
                    }
                    if (to.HasValue)
                    {
                        filteredProjectSheetList = filteredProjectSheetList.Where(x => DbFunctions.TruncateTime(x.PlannedSetDate) <= DbFunctions.TruncateTime(to.Value));
                    }
                }
                else if (dateType.ToLower() == "plannedofflinedate")
                {
                    if (from.HasValue)
                    {
                        filteredProjectSheetList = filteredProjectSheetList.Where(x => DbFunctions.TruncateTime(x.PlannedOfflineDate) >= DbFunctions.TruncateTime(from.Value));
                    }
                    if (to.HasValue)
                    {
                        filteredProjectSheetList = filteredProjectSheetList.Where(x => DbFunctions.TruncateTime(x.PlannedOfflineDate) <= DbFunctions.TruncateTime(to.Value));
                    }
                }
                else if (dateType.ToLower() == "actualsetdate")
                {
                    if (from.HasValue)
                    {
                        filteredProjectSheetList = filteredProjectSheetList.Where(x => DbFunctions.TruncateTime(x.ActualSetDate) >= DbFunctions.TruncateTime(from.Value));
                    }
                    if (to.HasValue)
                    {
                        filteredProjectSheetList = filteredProjectSheetList.Where(x => DbFunctions.TruncateTime(x.ActualSetDate) <= DbFunctions.TruncateTime(to.Value));
                    }
                }
                else if (dateType.ToLower() == "actualofflinedate")
                {
                    if (from.HasValue)
                    {
                        filteredProjectSheetList = filteredProjectSheetList.Where(x => DbFunctions.TruncateTime(x.ActualOfflineDate) >= DbFunctions.TruncateTime(from.Value));
                    }
                    if (to.HasValue)
                    {
                        filteredProjectSheetList = filteredProjectSheetList.Where(x => DbFunctions.TruncateTime(x.ActualOfflineDate) <= DbFunctions.TruncateTime(to.Value));
                    }
                }
                else if (dateType.ToLower() == "actualcompleteddate")
                {
                    if (from.HasValue)
                    {
                        filteredProjectSheetList = filteredProjectSheetList.Where(x => DbFunctions.TruncateTime(x.ProductionCompleteDate) >= DbFunctions.TruncateTime(from.Value));
                    }
                    if (to.HasValue)
                    {
                        filteredProjectSheetList = filteredProjectSheetList.Where(x => DbFunctions.TruncateTime(x.ProductionCompleteDate) <= DbFunctions.TruncateTime(to.Value));
                    }
                }
            }
            #endregion Search ProjectSheet

            #region Sort ProjectSheet
            var sortColumnIndex = Convert.ToInt32(Request.Params["order[0][column]"]);

            if (sortColumnIndex == 2)//sequence number
            {
                Expression<Func<ProjectSheet, int>> orderingFunction = (c => c.SequenceNumber);
                if (sortDirection == "asc")
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderBy(orderingFunction);
                }
                else
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderByDescending(orderingFunction);
                }
            }

            else if (sortColumnIndex == 3)//ProjectNumber
            {
                Expression<Func<ProjectSheet, string>> orderingFunction = (c => c.ProjectNumber);
                if (sortDirection == "asc")
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderBy(orderingFunction);
                }
                else
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderByDescending(orderingFunction);
                }
            }

            else if (sortColumnIndex == 4)//SerialNumber
            {
                Expression<Func<ProjectSheet, string>> orderingFunction = (c => c.SerialNumber);
                if (sortDirection == "asc")
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderBy(orderingFunction);
                }
                else
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderByDescending(orderingFunction);
                }
            }

            else if (sortColumnIndex == 7)
            {
                Expression<Func<ProjectSheet, DateTime?>> orderingFunction = (c => c.ActualSetDate);
                if (sortDirection == "asc")
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderBy(orderingFunction);
                }
                else
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderByDescending(orderingFunction);
                }
            }
            else if (sortColumnIndex == 8)
            {
                Expression<Func<ProjectSheet, DateTime?>> orderingFunction = (c => c.PlannedOfflineDate);
                if (sortDirection == "asc")
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderBy(orderingFunction);
                }
                else
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderByDescending(orderingFunction);
                }
            }
            else if (sortColumnIndex == 9)
            {
                Expression<Func<ProjectSheet, DateTime?>> orderingFunction = (c => c.ActualOfflineDate);
                if (sortDirection == "asc")
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderBy(orderingFunction);
                }
                else
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderByDescending(orderingFunction);
                }
            }
            else if (sortColumnIndex == 10)
            {
                Expression<Func<ProjectSheet, DateTime?>> orderingFunction = (c => c.ProductionCompleteDate);
                if (sortDirection == "asc")
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderBy(orderingFunction);
                }
                else
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderByDescending(orderingFunction);
                }
            }
            else if (sortColumnIndex == 11)
            {
                Expression<Func<ProjectSheet, DateTime?>> orderingFunction = (c => c.ProjectCloseDate);
                if (sortDirection == "asc")
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderBy(orderingFunction);
                }
                else
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderByDescending(orderingFunction);
                }
            }
            else if (sortColumnIndex == 12)
            {
                Expression<Func<ProjectSheet, DateTime?>> orderingFunction = (c => c.PromiseDate);
                if (sortDirection == "asc")
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderBy(orderingFunction);
                }
                else
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderByDescending(orderingFunction);
                }
            }
            else if (sortColumnIndex == 13)
            {
                Expression<Func<ProjectSheet, TruckModel>> orderingFunction = (c => c.TruckModel);
                if (sortDirection == "asc")
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderBy(orderingFunction);
                }
                else
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderByDescending(orderingFunction);
                }
            }
            else if (sortColumnIndex == 14)
            {
                Expression<Func<ProjectSheet, string>> orderingFunction = (c => c.SOLDFS);
                if (sortDirection == "asc")
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderBy(orderingFunction);
                }
                else
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderByDescending(orderingFunction);
                }
            }
            else if (sortColumnIndex == 15)
            {
                Expression<Func<ProjectSheet, decimal>> orderingFunction = (c => c.EstimatedCost);
                if (sortDirection == "asc")
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderBy(orderingFunction);
                }
                else
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderByDescending(orderingFunction);
                }
            }
            else if (sortColumnIndex == 16)
            {
                Expression<Func<ProjectSheet, ProductionOrdersStatus>> orderingFunction = (c => c.ProductionOrdersStatus);
                if (sortDirection == "asc")
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderBy(orderingFunction);
                }
                else
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderByDescending(orderingFunction);
                }
            }
            else if (sortColumnIndex == 17)
            {
                Expression<Func<ProjectSheet, JobCard>> orderingFunction = (c => c.JobCard);
                if (sortDirection == "asc")
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderBy(orderingFunction);
                }
                else
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderByDescending(orderingFunction);
                }
            }
            else if (sortColumnIndex == 18)
            {
                Expression<Func<ProjectSheet, string>> orderingFunction = (c => c.BarcodeNumber);
                if (sortDirection == "asc")
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderBy(orderingFunction);
                }
                else
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderByDescending(orderingFunction);
                }
            }
            else if (sortColumnIndex == 19)
            {
                Expression<Func<ProjectSheet, Station>> orderingFunction = (c => c.CurrentStation);
                if (sortDirection == "asc")
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderBy(orderingFunction);
                }
                else
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderByDescending(orderingFunction);
                }
            }
            else if (sortColumnIndex == 20)
            {
                Expression<Func<ProjectSheet, DateTime?>> orderingFunction = (c => c.CurrentStationDate);
                if (sortDirection == "asc")
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderBy(orderingFunction);
                }
                else
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderByDescending(orderingFunction);
                }
            }
            else if (sortColumnIndex == 21)
            {
                Expression<Func<ProjectSheet, string>> orderingFunction = (c => c.Notes);
                if (sortDirection == "asc")
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderBy(orderingFunction);
                }
                else
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderByDescending(orderingFunction);
                }
            }
            else if (sortColumnIndex == 22)
            {
                Expression<Func<ProjectSheet, string>> orderingFunction = (c => c.MFGNotes);
                if (sortDirection == "asc")
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderBy(orderingFunction);
                }
                else
                {
                    filteredProjectSheetList = filteredProjectSheetList.OrderByDescending(orderingFunction);
                }
            }
            else //planned set Date default
            {

                Expression<Func<ProjectSheet, DateTime?>> orderingFunction = (c =>
                    sortColumnIndex == 5 ? c.PlannedSetDate : c.PlannedSetDate
                    );

                if (sortDirection == "asc")
                {
                    // filteredProjectSheetList = filteredProjectSheetList.OrderBy(x => x.PlannedSetDate != null && x.ActualSetDate == null).ThenBy(x => x.PlannedSetDate != null && x.ActualSetDate != null);
                    //filteredProjectSheetList = filteredProjectSheetList.OrderBy(x=>x.PlannedSetDate !=null).ThenBy(x => x.ActualSetDate ?? DateTime.MinValue);

                    filteredProjectSheetList = filteredProjectSheetList.OrderBy(x => x.ActualSetDate ?? DateTime.MinValue)
                                                                      .ThenBy(x => x.PlannedSetDate == null)
                                                                      .ThenBy(x => x.PlannedSetDate);
                }
                else
                {
                    // filteredProjectSheetList = filteredProjectSheetList.OrderByDescending(x => x.PlannedSetDate != null && x.ActualSetDate == null).ThenBy(x => x.PlannedSetDate != null && x.ActualSetDate != null);
                    // filteredProjectSheetList = filteredProjectSheetList.OrderBy(orderingFunction).ThenByDescending(x => x.ActualSetDate ?? DateTime.MinValue);


                    filteredProjectSheetList = filteredProjectSheetList.OrderByDescending(x => x.ActualSetDate ?? DateTime.MaxValue)
                                                                       .ThenByDescending(x => x.PlannedSetDate == null)
                                                                       .ThenByDescending(x => x.PlannedSetDate);


                }
            }


            /* else
             {
                 Expression<Func<ProjectSheet, DateTime?>> orderingFunction = (c =>
                     sortColumnIndex == 5 ? c.PlannedSetDate : c.PlannedSetDate
                     );

                 //var sortDirection = Request["sSortDir_0"];
                 if (sortDirection == "asc")
                 {
                     filteredProjectSheetList = filteredProjectSheetList.OrderBy(orderingFunction).ThenBy(x => x.SequenceNumber).AsQueryable();
                 }
                 else
                 {
                     filteredProjectSheetList = filteredProjectSheetList.OrderByDescending(orderingFunction).ThenBy(x => x.SequenceNumber).AsQueryable();
                 }
             }*/

            #endregion Sort ProjectSheet

            var displayedProjectSheetList = filteredProjectSheetList.Skip(param.iDisplayStart).Take(param.iDisplayLength == 0 ? 10 : param.iDisplayLength).ToList();


            var result = displayedProjectSheetList.Select(c => new ProjectDto
            {
                Id = c.Id,
                SequenceNumber = c.SequenceNumber,
                ProjectNumber = c.ProjectNumber,
                SerialNumber = c.SerialNumber,
                InspectionLastScanDate = null,
                AdjustmentLastScanDate = null,
                RecheckLastScanDate = null,
                BULastScanDate = null,
                CompletionLastScanDate = null,
                PlannedSetDate = c.PlannedSetDate.HasValue ? c.PlannedSetDate.Value.ToApplicationDateString() : string.Empty,
                ActualSetDate = c.ActualSetDate.HasValue ? c.ActualSetDate.Value.ToApplicationDateString() : string.Empty,
                PlannedOfflineDate = c.PlannedOfflineDate.HasValue ? c.PlannedOfflineDate.Value.ToApplicationDateString() : string.Empty,
                ActualOfflineDate = c.ActualOfflineDate.HasValue ? c.ActualOfflineDate.Value.ToApplicationDateString() : string.Empty,
                ProductionCompleteDate = c.ProductionCompleteDate.HasValue ? c.ProductionCompleteDate.Value.ToApplicationDateString() : string.Empty,
                ProjectCloseDate = c.ProjectCloseDate.HasValue ? c.ProjectCloseDate.Value.ToApplicationDateString() : string.Empty,
                PromiseDate = c.PromiseDate != null ? c.PromiseDate.Value.ToApplicationDateString() : string.Empty,
                TruckModel = c.TruckModel.Caption,
                SOLDFS = c.SOLDFS,
                EstimatedCost = c.EstimatedCost,
                ProductionOrdersStatus = c.ProductionOrdersStatusId.HasValue ? c.ProductionOrdersStatus.Caption : string.Empty,
                ProductionOrdersStatusId = c.ProductionOrdersStatusId,
                JobCard = c.JobCardId.HasValue ? c.JobCard.Caption : string.Empty,
                JobCardId = c.JobCardId,
                //c.Notes,
                //c.MFGNotes,
                BarcodeNumber = c.BarcodeNumber,
                Notes = c.Notes ?? string.Empty,
                MFGNotes = c.MFGNotes ?? string.Empty,
                ProcessingStageName = c.CurrentStation != null ? c.CurrentStation.ProcessingStage.Name : string.Empty,
                CurrentStation = c.CurrentStationId.HasValue ? c.CurrentStation.Caption : string.Empty,
                CurrentStationDate = c.CurrentStationDate.HasValue ? c.CurrentStationDate.Value.ToApplicationDateString() : string.Empty,
                IsProblematic = c.CurrentStationId.HasValue ? _projectSheetService.IsInProblematicState(c.Id, c.CurrentStation.ProcessingStageId) : false,
                IsDisplayed = _projectSheetScheduleService.GetAllProjectSheetSchedule().Where(x => x.ProjectSheetId == c.Id).Any() ? _projectSheetScheduleService.GetAllProjectSheetSchedule().FirstOrDefault(x => x.ProjectSheetId == c.Id).IsDisplayed : false,
                // IsScannedAlready = _projectSheetStationScanLogService.GetAllProjectSheetStationScanLog().Where(x => x.ProjectSheetId == c.Id).Any() ? true : false
                IsECO = c.IsECO.HasValue && c.IsECO == true ? true : false,
                ECOComment = c.ECOComment ?? string.Empty
                //ECOComment = string.Empty
            }).ToList();

            var filteredProjectSheetIds = result.Select(c => c.Id).ToList();
            var projectSheetStationScanLogList = _projectSheetStationScanLogService.GetAllProjectSheetStationScanLog()
                .Where(c => filteredProjectSheetIds.Any(x => x == c.ProjectSheetId)).ToList();
           

            var stationScanned = (from projectSheetStationScanLog in projectSheetStationScanLogList                                 
                                  join station in _stationService.GetAllStation()
                                  on projectSheetStationScanLog.StationId equals station.Id into stationLeft
                                  from station in stationLeft.DefaultIfEmpty()
                                  join processingStage in _processStageService.GetAllProcessingStage()
                                  on station.ProcessingStageId equals processingStage.Id into processingStageLeft
                                  from processingStage in processingStageLeft.DefaultIfEmpty()
                                  //where projectSheetIds.Any(projectSheetId => projectSheetId == projectSheetStationScanLog.ProjectSheetId)
                                  group new { projectSheetStationScanLog, processingStage } by new { projectSheetStationScanLog.ProjectSheetId, projectSheetStationScanLog.StationId, processingStage.Name, projectSheetStationScanLog.ScannedDate }
                                  into grp
                                  select new
                                  {
                                      ProjectSheetId = grp.FirstOrDefault().projectSheetStationScanLog.ProjectSheetId,
                                      StationId = grp.FirstOrDefault().projectSheetStationScanLog.StationId,
                                      StationName = grp.FirstOrDefault().processingStage.Name,
                                      LastScanDate = grp.FirstOrDefault().projectSheetStationScanLog.ScannedDate

                                  }).OrderByDescending(x=>x.LastScanDate).ToList();


            foreach (var item in result)
            {
                var recheckLastScanDate = stationScanned.FirstOrDefault(x => item.Id == x.ProjectSheetId && x.StationName == "ReCheck Station");
                var adjustmentLastScanDate = stationScanned.FirstOrDefault(x => item.Id == x.ProjectSheetId && x.StationName == "Adjustment Station");
                var BULastScanDate = stationScanned.FirstOrDefault(x => item.Id == x.ProjectSheetId && x.StationName == "Paint Inspection Station");
                var CompletionLastScanDate = stationScanned.FirstOrDefault(x => item.Id == x.ProjectSheetId && x.StationName == "Completion Station");
                var InspectionLastScanDate = stationScanned.FirstOrDefault(x => item.Id == x.ProjectSheetId && x.StationName == "QA Station");


                item.RecheckLastScanDate = recheckLastScanDate != null ? recheckLastScanDate.LastScanDate.ToApplicationDateString() : null;
                item.AdjustmentLastScanDate = adjustmentLastScanDate != null ? adjustmentLastScanDate.LastScanDate.ToApplicationDateString() : null; //stationScanned.OrderByDescending(x => x.LastScanDate).Where(x => x.ProjectSheetId == item.Id && x.StationName == "Adjustment Station").FirstOrDefault().LastScanDate;
                item.BULastScanDate = BULastScanDate != null ? BULastScanDate.LastScanDate.ToApplicationDateString() : null; //stationScanned.OrderByDescending(x => x.LastScanDate).Where(x => x.ProjectSheetId == item.Id && x.StationName == "Paint Inspection Station").FirstOrDefault().LastScanDate;
                item.CompletionLastScanDate = CompletionLastScanDate != null ? CompletionLastScanDate.LastScanDate.ToApplicationDateString() : null; //stationScanned.OrderByDescending(x => x.LastScanDate).Where(x => x.ProjectSheetId == item.Id && x.StationName == "Completion Station").FirstOrDefault().LastScanDate;
                item.InspectionLastScanDate = InspectionLastScanDate != null ? InspectionLastScanDate.LastScanDate.ToApplicationDateString() : null; //stationScanned.OrderByDescending(x => x.LastScanDate).Where(x => x.ProjectSheetId == item.Id && x.StationName == "QA Station").FirstOrDefault().LastScanDate;
            }

            return Json(new
            {
                param.sEcho,
                iTotalRecords = projectSheet.Count(),
                iTotalDisplayRecords = filteredProjectSheetList.Count(),
                aaData = result,
            }, JsonRequestBehavior.AllowGet);
        }

        [CustomAuthorize(Module = "ProjectSheetManagement")]
        [HttpGet]
        public JsonResult CheckIfProjectClosed(Guid projectId)
        {
            try
            {
                if (_projectSheetService.IsProjectClosed(projectId))
                {
                    return Json(new { success = true }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { success = false }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "The query cannot be processed because of error." }, JsonRequestBehavior.AllowGet);
            }
        }

        [CustomAuthorize(Module = "ProjectSheetManagement")]
        public ActionResult Edit(Guid Id)
        {
            ViewBag.TruckModelList = new SelectList(this._truckModelService.GetAllTruckModel().Where(x => x.IsActive == true).ToList(), "Id", "Caption");
            ViewBag.StationList = new SelectList(this._stationService.GetAllStation().Where(x => x.IsActive == true).ToList(), "Id", "Caption");
            ViewBag.ProductionOrdersStation = new SelectList(this._commonService.GetAllProductionOrderStatus().ToList(), "Id", "Caption");
            ViewBag.JobCard = new SelectList(this._commonService.GetAllJobCard().ToList(), "Id", "Caption");
            List<dynamic> SoldFs = new List<dynamic>();
            SoldFs.Add(new
            {
                Text = "SOLD",
                Value = "SOLD"
            });
            SoldFs.Add(new
            {
                Text = "FS",
                Value = "FS"
            });

            ViewBag.SoldFs = new SelectList(SoldFs, "Text", "Value");

            //var isScanned = _projectSheetStationScanLogService.GetAllProjectSheetStationScanLog().Where(x => x.ProjectSheetId == Id).Any();
            //bool isDisplayed = false;
            //if(_projectSheetScheduleService.GetAllProjectSheetSchedule().Any(x => x.ProjectSheetId == Id))
            //{
            //    isDisplayed = _projectSheetScheduleService.GetAllProjectSheetSchedule().FirstOrDefault(x => x.ProjectSheetId == Id).IsDisplayed;
            //}

            //ViewBag.IsPlannedDateEditable = (isDisplayed || isScanned) ? false : true;

            ViewBag.IsPlannedDateEditable = IsPlannedSetDateEditable(Id);

            var configurations = this._commonService.GetAllConfiguration();
            ViewBag.HVLineOfflineDays = configurations.FirstOrDefault(x => x.KeySystemName.ToLower().Equals("HVLineOfflineDays".ToLower())).KeyValue;
            ViewBag.LVLineOfflineDays = configurations.FirstOrDefault(x => x.KeySystemName.ToLower().Equals("LVLineOfflineDays".ToLower())).KeyValue;
            ViewBag.CL3LineOfflineDays = configurations.FirstOrDefault(x => x.KeySystemName.ToLower().Equals("CL3LineOfflineDays".ToLower())).KeyValue;
            //ViewBag.NumberOfDays = _commonService.GetAllConfiguration().FirstOrDefault(x => x.KeySystemName == "NumberofDays").KeyValue;

            var _projectSheet = _projectSheetService.GetById(Id);

            ViewBag.TruckModelCategoryName = _projectSheet.TruckModel.TruckModelCategory.Name;

            return View("Form", _projectSheet);
        }

        [CustomAuthorize(Module = "ProjectSheetManagement")]
        [HttpPost]
        public JsonResult Save(ProjectSheet entity)
        {
            try
            {
                var result = new ValidationDTO();
                if (!ModelState.IsValid)
                {
                    foreach (var modelStateKey in ViewData.ModelState.Keys)
                    {
                        var modelStateVal = ViewData.ModelState[modelStateKey];
                        foreach (var error in modelStateVal.Errors)
                        {
                            var key = modelStateKey;
                            var errorMessage = error.ErrorMessage;
                            var exception = error.Exception;
                            // You may log the errors if you want
                        }
                    }
                    result.Message = "Please enter all the required(*) fields.";
                    return Json(new { success = false, message = result.Message }, JsonRequestBehavior.AllowGet);
                }

                var holidayDateList = _commonService.GetHolidayList();
                foreach (var item in holidayDateList)
                {
                    var date = DateTime.Parse(item);
                    if (entity.PlannedSetDate.HasValue)
                    {
                        if (date == entity.PlannedSetDate)
                        {
                            result.Message = "Date selected for Planned Set date is a holiday. Please select another date.";
                            return Json(new { success = false, message = result.Message }, JsonRequestBehavior.AllowGet);
                        }
                    }

                    if (entity.PlannedOfflineDate.HasValue)
                    {
                        if (date == entity.PlannedOfflineDate)
                        {
                            result.Message = "Date selected for Planned Offline date is a holiday. Please select another date.";
                            return Json(new { success = false, message = result.Message }, JsonRequestBehavior.AllowGet);
                        }
                    }
                }

                result = _projectSheetService.Edit(entity);
                return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "The query cannot be processed because of error." });
            }
        }

        [HttpGet]
        [CustomAuthorize(Module = "ProjectSheetManagement")]
        public JsonResult SetSequence(Guid id)
        {
            if (id != null)
            {
                var _project = _projectSheetService.GetById(id);
                if (_project != null && _project.SequenceNumber != 0)
                {
                    var model = new SequenceNumberDTO
                    {
                        Id = _project.Id,
                        SequenceNumber = _project.SequenceNumber,
                        Proposed = false
                    };

                    return Json(new { success = true, data = model }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    //var _lastStage = _processStageService.GetAllProcessingStage().OrderByDescending(x => x.SequenceNumber).FirstOrDefault();
                    var truckCategory = _projectSheetService.GetAllProjectSheet().Where(q => q.Id == id).Select(x => x.TruckModel.TruckModelCategory.Name).FirstOrDefault();
                    //var query = _projectSheetService.GetAllProjectSheet().Where(q => q.Id != id && q.CurrentStation.ProcessingStageId != _lastStage.Id && q.TruckModel.TruckModelCategory.Name == truckCategory).Select(y => y.SequenceNumber);
                    var query = _projectSheetService.GetAllProjectSheet().Where(q => q.Id != id && q.TruckModel.TruckModelCategory.Name == truckCategory).Select(y => y.SequenceNumber);
                    int seqNumber = query.Any() ? query.Max() + 1 : 1;
                    var model = new SequenceNumberDTO
                    {
                        Id = _project.Id,
                        SequenceNumber = seqNumber,
                        Proposed = true
                    };
                    return Json(new { success = true, data = model }, JsonRequestBehavior.AllowGet);
                }
            }
            return Json(new { success = false }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [CustomAuthorize(Module = "ProjectSheetManagement")]
        public JsonResult SetSequence(Guid id, int sequence)
        {
            var result = new ValidationDTO();
            var _project = _projectSheetService.GetById(id);
            var monthlyOfflineGoals = _projectSheetService.GetMonthlyOfflineGoals();
            //if (_sequenceMigrationService.CheckSequenceMigrationExist())
            //{
            if (!IsSequenceNumberEditable(_project))
            {
                return Json(new { success = false, message = "Sequence Number is not editable for this project." }, JsonRequestBehavior.AllowGet);
            }
            if (sequence == 0)
            {
                //var _project = _projectSheetService.GetById(id);
                var isProjectSet = _project.ActualSetDate;
                if (isProjectSet == null)
                {
                    result = _projectSheetService.SetSequenceOrder(id, sequence);
                    if (result.Output)
                    {
                        //, processStageId);
                        // result.Data = data.ProjectNumber;
                        //var monthlyOfflineGoals = _projectSheetService.GetMonthlyOfflineGoals();
                        notificationService.broadcastProjectUnScheduled("Set Station", _project.ProjectNumber, monthlyOfflineGoals);
                        notificationService.broadcastProjectUnScheduled("Offline Station", _project.ProjectNumber, monthlyOfflineGoals);
                        return Json(new { success = true, message = "Sequence has been set." }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new { success = false, message = "Error occured. Please try your query a while later." }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    return Json(new { success = false, message = "Cannot reset sequence number. Project already scanned at different station" }, JsonRequestBehavior.AllowGet);
                }
                //return Json(new { success = false, message = "Invalid Sequence Number." }, JsonRequestBehavior.AllowGet);
            }

            //var _lastStage = _processStageService.GetAllProcessingStage().OrderByDescending(x => x.SequenceNumber).FirstOrDefault();
            var truckCategory = _projectSheetService.GetAllProjectSheet().Where(q => q.Id == id).Select(x => x.TruckModel.TruckModelCategory.Caption).FirstOrDefault();

            //var data = _projectSheetService.GetAllProjectSheet().Where(q => q.SequenceNumber == sequence && q.Id != id && q.CurrentStation.ProcessingStageId != _lastStage.Id && q.TruckModel.TruckModelCategory.Caption == truckCategory).ToList();
            var data = _projectSheetService.GetAllProjectSheet().Where(q => q.SequenceNumber == sequence && q.Id != id && q.TruckModel.TruckModelCategory.Caption == truckCategory).ToList();
            if (data.Count == 0)
            {
                result = _projectSheetService.SetSequenceOrder(id, sequence);
                if (result.Output)
                {
                    var _data = JsonConvert.DeserializeObject<ProjectGoalsDTO>(result.Data);
                    var plannedSetGoals = _data.plannedSetGoals;
                    var plannedOfflineGoals = _data.plannedOfflineGoals;
                    notificationService.BroadcastProjectScheduled(plannedSetGoals, plannedOfflineGoals, monthlyOfflineGoals);
                    return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
                }
            }
            else
            {
                return Json(new { success = false, message = "Selected Sequence Number is in use." }, JsonRequestBehavior.AllowGet);
            }
            //}
            //else
            //{
            //    return Json(new { success = false, message = "Sequence Migration has not applied for current year." }, JsonRequestBehavior.AllowGet);
            //}

            #region auto generated sequence number logic

            //int sequenceOrder;
            //var data = _projectSheetService.GetAllProjectSheet().ToList();
            //var largestSequenceNumber = data.OrderByDescending(q => q.SequenceNumber).Select(q => q.SequenceNumber).FirstOrDefault();
            //foreach (var item in data)
            //{
            //    if (item.CurrentStation.Caption == "CompletionStationA")
            //    {
            //        var objSequenceList = _projectSheetService.GetAllProjectSheet().Where(q => q.SequenceNumber == item.SequenceNumber && q.Id != id && q.CurrentStation.Caption != "CompletionStationA").ToList();

            //        if (objSequenceList.Count == 0)
            //        {
            //            sequenceOrder = item.SequenceNumber;
            //            var obj = _projectSheetService.SetSequenceOrder(id, sequenceOrder);
            //            if (obj)
            //            {
            //                return Json(new { success = true, message = "Sequence has been set." }, JsonRequestBehavior.AllowGet);
            //            }
            //            else
            //            {
            //                return Json(new { success = false, message = "Error occured. Please try your query a while later." }, JsonRequestBehavior.AllowGet);
            //            }
            //        }
            //    }
            //}

            //sequenceOrder = largestSequenceNumber + 1;
            //var objSequence = _projectSheetService.SetSequenceOrder(id, sequenceOrder);

            //if (objSequence)
            //{
            //    return Json(new { success = true, message = "Sequence has been set." }, JsonRequestBehavior.AllowGet);
            //}
            //else
            //{
            //    return Json(new { success = false, message = "Error occured. Please try your query a while later." }, JsonRequestBehavior.AllowGet);
            //}
            #endregion
        }

        private bool IsSequenceNumberEditable(ProjectSheet entity)
        {
            //q.CurrentStation.ProcessingStageId
            var processingStage = entity.CurrentStationId != null ? entity.CurrentStation.ProcessingStageId != null ? entity.CurrentStation.ProcessingStage.Name : string.Empty : string.Empty;
            if (entity.PlannedSetDate.HasValue && entity.PlannedOfflineDate.HasValue && !processingStage.Equals("Completion Station"))
                return true;
            return false;
        }

        private List<dynamic> GetDateTypeList()
        {
            List<dynamic> dateTypeList = new List<dynamic>();
            dateTypeList.Add(new
            {
                Key = "ImportedDate",
                Value = "Imported Date"
            });
            dateTypeList.Add(new
            {
                Key = "PlannedSetDate",
                Value = "Planned Set Date"
            });
            dateTypeList.Add(new
            {
                Key = "PlannedOfflineDate",
                Value = "Planned Offline Date"
            });
            dateTypeList.Add(new
            {
                Key = "ActualSetDate",
                Value = "Actual Set Date"
            });
            dateTypeList.Add(new
            {
                Key = "ActualOfflineDate",
                Value = "Actual Offline Date"
            });
            dateTypeList.Add(new
            {
                Key = "ActualCompletedDate",
                Value = "Actual Completed Date"
            });
            return dateTypeList;
        }

        [HttpPost]
        [CustomAuthorize(Module = "NumberofDaysConfiguration")]
        public JsonResult UpdateConfigNumberOfDays(int day)
        {
            if (ManufacturingInformationSystem.UI.CustomAttribute.CheckAuthorityUtility.CheckAuthority("NumberofDaysConfiguration"))
            {
                var data = _commonService.UpdateConfigNumberOfDays(day);

                return Json(new { success = data.Output, message = data.Message }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, message = "You are not authorized to change the configuration days." }, JsonRequestBehavior.AllowGet);
            }
        }


        [CustomAuthorize(Module = "ProjectSheetManagement")]
        public JsonResult SyncProjectSheet(Guid projectId)
        {
            try
            {
                var result = _projectSheetService.SyncProjectSheet(projectId);
                if (result.Output)
                {
                    return Json(new { success = true, message = result.Message }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { success = false, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "The query cannot be processed because of error." }, JsonRequestBehavior.AllowGet);

            }
        }

        [HttpPost]
        [CustomAuthorize(Module = "ProjectSheetManagement")]
        public JsonResult DeleteProject(Guid ProjectId)
        {
            var _delproject = _projectSheetService.Delete(ProjectId);
            if (_delproject.Output)
            {
                var monthlyOfflineGoals = _projectSheetService.GetMonthlyOfflineGoals();
                notificationService.broadcastProjectUnScheduled("Set Station", _delproject.Data, monthlyOfflineGoals);
                notificationService.broadcastProjectUnScheduled("Offline Station", _delproject.Data, monthlyOfflineGoals);
            }
            return Json(new { success = _delproject.Output, message = _delproject.Message }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [CustomAuthorize(Module = "ProjectSheetManagement")]
        public JsonResult EnableESQECO(ProjectSheet model)
        {
            var result = new ValidationDTO();
            try
            {
                result = _projectSheetService.SaveESQECO(model);
                if (result.Output)
                {
                    var _data = JsonConvert.DeserializeObject<ProjectGoalsDTO>(result.Data);
                    var monthlyOfflineGoals = _projectSheetService.GetMonthlyOfflineGoals();
                    var plannedSetGoals = _data.plannedSetGoals;
                    var plannedOfflineGoals = _data.plannedOfflineGoals;
                    notificationService.BroadcastStationChangeEvent(plannedSetGoals, plannedOfflineGoals, monthlyOfflineGoals);
                    return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "The query cannot be processed because of error." });
            }
        }


        [CustomAuthorize(Module = "SyncLocalMISImportFromBAAN")]
        public ActionResult SyncFromBAAN()
        {
            return View();
        }

        [CustomAuthorize(Module = "SyncLocalMISImportFromBAAN")]
        public JsonResult SyncMISImportTable()
        {
            var _result = _projectSheetService.ImportProjectFromBAAN();

            if (!_result.Output)
            {
                var emailTemplate = new EmailTemplate();
                //send mail logic
                string mailBody = "";

                mailBody += "<p>Hi,</p>";
                mailBody += "<p>" + _result.Message + "</p><br>";

                mailBody += "<p>Thank you,</p>";
                mailBody += "<p>Webmaster</p>";

                var subject = "Project Import Failures";
                _emailService.SenEmailWhenImportFails(mailBody, subject);
            }
            return Json(new { success = _result.Output, message = _result.Message }, JsonRequestBehavior.AllowGet);

        }


        public JsonResult GetProductionOrderStatus()
        {
            var result = this._commonService.GetAllProductionOrderStatus().ToList();
            //var result = this._commonService.GetAllProductionOrderStatus().Select(p => new ProductionOrdersStatus
            //{
            //    Id = p.Id,
            //    Name = p.Name,
            //    Caption = p.Caption
            //}).ToList();
            return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [CustomAuthorize(Module = "ProjectSheetManagement")]
        public JsonResult SetProductionOrdersStatus(ProjectSheet model)
        {
            var result = new ValidationDTO();
            try
            {
                result = _projectSheetService.SaveProductionOrdersStatus(model);
                if (result.Output)
                {
                    return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "The query cannot be processed because of error." });
            }
        }

        public JsonResult GetJobCard()
        {
            var result = this._commonService.GetAllJobCard().ToList();
            //var result = this._commonService.GetAllJobCard().Select(j => new JobCard
            //{
            //    Id = j.Id,
            //    Name = j.Name,
            //    Caption = j.Caption
            //}).ToList();
            return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [CustomAuthorize(Module = "ProjectSheetManagement")]
        public JsonResult SetJobCard(ProjectSheet model)
        {
            var result = new ValidationDTO();
            try
            {
                result = _projectSheetService.SaveJobCard(model);
                if (result.Output)
                {
                    return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "The query cannot be processed because of error." });
            }
        }

        [HttpPost]
        [CustomAuthorize(Module = "ProjectSheetManagement")]
        public JsonResult SetPlannedSetDate(ProjectSheet entity)
        {
            var result = new ValidationDTO();
            try
            {
                var model = _projectSheetService.GetById(entity.Id);
                model.PlannedSetDate = entity.PlannedSetDate;

                result = ValidatePlannedSetDate(model);
                if (result.Output)
                {
                    model.PlannedOfflineDate = GetPlannedOfflineDate(model.TruckModel.TruckModelCategory.Name, model.PlannedSetDate.Value);

                    result = _projectSheetService.SavePlannedSetDate(model);
                    if (result.Output)
                    {
                        return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "The query cannot be processed because of error." });
            }
        }

        private bool IsPlannedSetDateEditable(Guid id)
        {
            //id => ProjectSheetId
            var result = new ValidationDTO();
            var isScanned = _projectSheetStationScanLogService.GetAllProjectSheetStationScanLog().Where(x => x.ProjectSheetId == id).Any();
            bool isDisplayed = false;
            if (_projectSheetScheduleService.GetAllProjectSheetSchedule().Any(x => x.ProjectSheetId == id))
            {
                isDisplayed = _projectSheetScheduleService.GetAllProjectSheetSchedule().FirstOrDefault(x => x.ProjectSheetId == id).IsDisplayed;
            }

            return (isDisplayed || isScanned) ? false : true;
        }

        private ValidationDTO ValidatePlannedSetDate(ProjectSheet entity)
        {
            var result = new ValidationDTO();
            result.Output = true;
            if (!IsPlannedSetDateEditable(entity.Id))
            {
                result.Output = false;
                result.Message = "Planned set date can't not be edited for this project. This project has already been scheduled.";
            }
            if (IsHoliday(entity.PlannedSetDate.Value))
            {
                result.Output = false;
                result.Message = "Date selected for Planned Set date is a holiday. Please select another date.";
            }
            return result;
        }

        private bool IsHoliday(DateTime date)
        {
            var holidayDateList = _commonService.GetHolidayList();
            int day = (int)date.DayOfWeek;
            if (day == 6 || day == 0 || holidayDateList.Contains(date.ToString("MM/dd/yyyy")))
                return true;
            return false;
        }

        private DateTime GetPlannedOfflineDate(string truckModelCategoryName, DateTime plannedOfflineDate)
        {
            int noOfDaysToAdd = GetOfflineDaysCount(truckModelCategoryName);

            var holidayDateList = _commonService.GetHolidayList();

            for (int i = 0; i < noOfDaysToAdd; i++)
            {
                plannedOfflineDate = plannedOfflineDate.AddDays(1);
                if (holidayDateList.Contains(plannedOfflineDate.ToString("MM/dd/yyyy")))
                    plannedOfflineDate = plannedOfflineDate.AddDays(1);
                if ((int)plannedOfflineDate.DayOfWeek == 6)
                    plannedOfflineDate = plannedOfflineDate.AddDays(1);
                if ((int)plannedOfflineDate.DayOfWeek == 0)
                    plannedOfflineDate = plannedOfflineDate.AddDays(1);
            }
            return plannedOfflineDate;
        }

        private int GetOfflineDaysCount(string truckModelCategoryName)
        {
            var configurations = this._commonService.GetAllConfiguration();
            if (truckModelCategoryName == "hvline")
            {
                return int.Parse(configurations.FirstOrDefault(x => x.KeySystemName.ToLower().Equals("HVLineOfflineDays".ToLower())).KeyValue);
            }
            else if (truckModelCategoryName == "lvline")
            {
                return int.Parse(configurations.FirstOrDefault(x => x.KeySystemName.ToLower().Equals("LVLineOfflineDays".ToLower())).KeyValue);
            }
            else
            {
                return int.Parse(configurations.FirstOrDefault(x => x.KeySystemName.ToLower().Equals("CL3LineOfflineDays".ToLower())).KeyValue);
            }
        }



        #region Details

        [CustomAuthorize(Module = "ProjectSheetManagement")]
        public JsonResult GetAllStationScanLog(jQueryDataTableParamModel param)
        {
            var projectSheetStationScanLog = this._projectSheetStationScanLogService.GetAllProjectSheetStationScanLog();
            IQueryable<ProjectSheetStationScanLog> filteredProjectSheetStationScanLogList = projectSheetStationScanLog;

            //if(string.IsNullOrEmpty(param.sSearch){

            //}

            var sortColumnIndex = Convert.ToInt32(Request.Params["order[0][column]"]);

            Expression<Func<ProjectSheetStationScanLog, DateTime>> orderingFunction = (c =>
                sortColumnIndex == 1 ? c.ScannedDate : c.ScannedDate
                );

            var sortDirection = Request["sSortDir_0"];

            if (sortDirection == "asc")
            {
                filteredProjectSheetStationScanLogList = filteredProjectSheetStationScanLogList.OrderBy(orderingFunction).AsQueryable();
            }
            else
            {
                filteredProjectSheetStationScanLogList = filteredProjectSheetStationScanLogList.OrderByDescending(orderingFunction).AsQueryable();
            }

            var displayedProjectSheetStationScanList = filteredProjectSheetStationScanLogList.Skip(param.iDisplayStart).Take(param.iDisplayLength == 0 ? 10 : param.iDisplayLength).ToList();

            var result = displayedProjectSheetStationScanList.Select(c => new
            {
                c.Id,
                StationName = c.Station.Caption,
                ScannedDate = c.ScannedDate.ToApplicationDateString()
            });
            return Json(new
            {
                param.sEcho,
                iTotalRecords = projectSheetStationScanLog.Count(),
                iTotalDisplayRecords = filteredProjectSheetStationScanLogList.Count(),
                aaData = result,
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        [CustomAuthorize(Module = "ProjectSheetManagement")]
        public ActionResult Detail(Guid id)
        {
            //var projectSheetStationScanLog = this._projectSheetStationScanLogService.GetByProjectId(id);
            List<dynamic> SoldFs = new List<dynamic>();
            SoldFs.Add(new
            {
                Text = "SOLD",
                Value = "SOLD"
            });
            SoldFs.Add(new
            {
                Text = "FS",
                Value = "FS"
            });

            ViewBag.SoldFs = new SelectList(SoldFs, "Text", "Value");
            ViewBag.TruckModelList = new SelectList(this._truckModelService.GetAllTruckModel().ToList(), "Id", "Caption");
            ViewBag.StationList = new SelectList(this._stationService.GetAllStation().ToList(), "Id", "Caption");
            ViewBag.ProductionOrdersStation = new SelectList(this._commonService.GetAllProductionOrderStatus().ToList(), "Id", "Caption");
            ViewBag.JobCard = new SelectList(this._commonService.GetAllJobCard().ToList(), "Id", "Caption");
            //ViewBag.CommentReasonList = new SelectList(this._commonService.GetAllReason().ToList(), "Id", "Caption");

            ViewBag.IsPlannedDateEditable = _projectSheetStationScanLogService.GetAllProjectSheetStationScanLog().Where(x => x.ProjectSheetId == id).Any() ? false : true;
            //ViewBag.ScanLogsAndComment = projectSheetStationScanLog;
            var _projectSheet = _projectSheetService.GetById(id);
            var scheduledDate = _projectSheetScheduleService.GetAllProjectSheetSchedule().Where(q => q.ProjectSheetId == _projectSheet.Id).Select(x => x.ScheduledDate == null ? "" : x.ScheduledDate.ToString()).FirstOrDefault();
            ViewBag.ScheduleDate = scheduledDate == null ? string.Empty : DateTime.Parse(scheduledDate).ToString("MM/dd/yyyy");
            return View(_projectSheet);
        }

        [CustomAuthorize(Module = "ProjectSheetManagement")]
        public ActionResult ScanLogsAndComment(Guid projectSheetId)
        {
            var projectSheetStationScanLog = this._projectSheetStationScanLogService.GetByProjectId(projectSheetId);

            ViewBag.CommentReasonList = new SelectList(this._commonService.GetAllReason().ToList(), "Id", "Caption");
            ViewBag.ScanLogsAndComment = projectSheetStationScanLog;

            return View("_ScanLogsAndComment");
        }

        [CustomAuthorize(Module = "ProjectSheetManagement")]
        public JsonResult GetHolidayList()
        {
            var holidayDates = this._commonService.GetHolidayList();

            return Json(new { data = holidayDates }, JsonRequestBehavior.AllowGet);
        }

        [CustomAuthorize(Module = "ProjectSheetManagement")]
        public ActionResult GetFilesAndFoldersForRelatedTrucks(Guid projectSheetId)
        {
            var filesAndFoldersList = new List<DirectoryBrowsingModel>();
            var truckFamilyName = _projectSheetService.GetAllProjectSheet().Where(q => q.Id == projectSheetId).Select(x => x.TruckModel.TruckFamilyName).FirstOrDefault().Trim();
            var ecrdirectoryFilesList = GetDirectoryInfo(truckFamilyName, ConfigurationManager.AppSettings["ProjectSheetTruckFileLocation"]);
            var ecrDirectoryFileLists = new List<DirectoryBrowsingModel>();
            foreach (var item in ecrdirectoryFilesList.Select(q => q.FileName).Distinct().ToList())
            {
                if (item.ToLower().IndexOf("pdf") != -1)
                {
                    ecrDirectoryFileLists.Add(ecrdirectoryFilesList.Where(q => q.FileName == item).FirstOrDefault());
                }
            }

            //ViewBag.ecrDirectoryFileList = ecrDirectoryFileLists;
            return View(ecrDirectoryFileLists);
        }

        private List<DirectoryBrowsingModel> GetDirectoryInfo(string truckFamilyName, string location)
        {
            filesAndFoldersList = new List<DirectoryBrowsingModel>();
            var folderNameforDirectorySearch = location + '/' + truckFamilyName.ToString();

            var path = System.Web.HttpContext.Current.Server.MapPath(folderNameforDirectorySearch);

            bool isExists = System.IO.Directory.Exists(path);

            System.IO.DirectoryInfo di = new DirectoryInfo(path);
            if (isExists)
            {
                if (di.GetDirectories().Count() > 0)
                {
                    //string[] folders = System.IO.Directory.GetDirectories(path);
                    var directories = Directory.GetDirectories(path, "*", SearchOption.AllDirectories);
                    foreach (var folderInfo in directories)
                    {
                        ProcessDirectory(folderInfo, folderNameforDirectorySearch, truckFamilyName);
                    }

                    if (di.GetFiles().Count() > 0)
                    {
                        //string[] folders = System.IO.Directory.GetDirectories(path);
                        foreach (FileInfo file in di.GetFiles().Where(f => !f.Attributes.HasFlag(FileAttributes.Hidden)))
                        {
                            var fileName = file.Name;

                            if (file.Name.Contains("&"))
                            {
                                //fileName = file.Name.Replace("&", "and");
                                //File.Move(file.DirectoryName + "\\" + file.Name, file.DirectoryName + "\\" + fileName);
                            }

                            filesAndFoldersList.Add(new DirectoryBrowsingModel
                            {
                                FileUrl = folderNameforDirectorySearch + "/" + file.Name,
                                FileName = file.Name
                            });
                        }
                    }
                }
                else if (di.GetFiles().Count() > 0)
                {

                    if (di.GetDirectories().Count() > 0)
                    {
                        //string[] folders = System.IO.Directory.GetDirectories(path);
                        var directories = Directory.GetDirectories(@"" + path + "");
                        foreach (var folderInfo in directories)
                        {
                            ProcessDirectory(folderInfo, folderNameforDirectorySearch, truckFamilyName);
                        }
                    }

                    foreach (FileInfo file in di.GetFiles().Where(f => !f.Attributes.HasFlag(FileAttributes.Hidden)))
                    {
                        var fileName = file.Name;

                        filesAndFoldersList.Add(new DirectoryBrowsingModel
                        {
                            FileUrl = folderNameforDirectorySearch + "/" + file.Name,
                            FileName = file.Name
                        });
                    }
                }
                else
                {
                    filesAndFoldersList.Add(new DirectoryBrowsingModel
                    {
                        FileUrl = folderNameforDirectorySearch,
                        FileName = ""
                    });
                }
            }

            return filesAndFoldersList;
        }

        public static List<DirectoryBrowsingModel> ProcessDirectory(string targetDirectory, string folderNameforDirectorySearch, string truckFamilyName)
        {
            //List<DirectoryBrowsingModel> filesAndFoldersList = new List<DirectoryBrowsingModel>();

            // Recurse into subdirectories of this directory.

            System.IO.DirectoryInfo direc = new DirectoryInfo(@"" + targetDirectory + "");
            var value = targetDirectory.Replace('\\', '/');
            var folderNameList = Regex.Split(value, truckFamilyName.Trim().ToString());
            var count = folderNameList.Count() - 1;
            var folderName = "";

            for (var i = 1; i <= count; i++)
            {
                folderName += folderNameList[i];
            }


            if (direc.GetFiles().Count() > 0)
            {
                //string[] folders = System.IO.Directory.GetDirectories(path);
                foreach (FileInfo file in direc.GetFiles().Where(f => !f.Attributes.HasFlag(FileAttributes.Hidden)))
                {
                    var fileName = file.Name;

                    if (file.Name.Contains("&"))
                    {
                        //fileName = file.Name.Replace("&", "and");
                        //File.Move(file.DirectoryName + "\\" + file.Name, file.DirectoryName + "\\" + fileName);
                    }

                    filesAndFoldersList.Add(new DirectoryBrowsingModel
                    {
                        FileUrl = folderNameforDirectorySearch + folderName + "/" + file.Name,
                        FileName = folderName.Substring(1, folderName.Count() - 1) + "/" + file.Name
                    });

                    //if (folderName.Length > 1)
                    //{


                    //}
                    //else
                    //{

                    //    filesAndFoldersList.Add(new DirectoryBrowsingModel
                    //    {
                    //        FileUrl = folderNameforDirectorySearch + folderName + "/" + file.Name,
                    //        FileName = file.Name
                    //    });
                    //}
                }
            }
            var directories = Directory.GetDirectories(targetDirectory, "*", SearchOption.AllDirectories);
            if (directories.Count() > 0)
            {
                foreach (var folderInfo in directories)
                {
                    ProcessDirectory(folderInfo, folderNameforDirectorySearch, truckFamilyName);
                }
            }
            return filesAndFoldersList;
        }

        [HttpPost]
        [CustomAuthorize(Module = "ProjectSheetManagement")]
        public JsonResult AddComment(Guid projectScanLogId, string comment, string reason)
        {
            if (string.IsNullOrEmpty(comment))
            {
                return Json(new { success = false, message = "The Comment section is required." }, JsonRequestBehavior.AllowGet);
            }
            if (projectScanLogId != Guid.Empty)
            {
                var reasondIds = new List<Guid>();
                if (!string.IsNullOrEmpty(reason))
                {
                    var reasonList = reason.Split(',');
                    foreach (var item in reasonList)
                    {
                        reasondIds.Add(Guid.Parse(item));
                    }
                }

                var data = _projectSheetStationScanLogService.AddComment(projectScanLogId, comment, reasondIds);
                if (!data)
                {
                    return Json(new { success = false, message = "Error occurred." }, JsonRequestBehavior.AllowGet);
                }
            }
            return Json(new { success = true, message = "Comment has been added." }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #endregion

        #region ImportUnimportedProject

        public ActionResult ImportProcessSheet()
        {
            return View();
        }

        //[CustomAuthorize(Module = "ProjectSheetManagement")]
        //public ActionResult GetAllProjectsFromBAAN(jQueryDataTableParamModel param, DateTime? fromDate = null, DateTime? toDate = null)
        //{
        //    if (fromDate.HasValue && toDate.HasValue)
        //    {
        //        if (fromDate.Value > toDate.Value)
        //        {
        //            return Json(new
        //{
        //    param.sEcho,
        //    iTotalRecords = 0,
        //    iTotalDisplayRecords = 0,
        //    aaData = new { },
        //}, JsonRequestBehavior.AllowGet);
        //        }
        //    }
        //    var totalCount = 0;
        //    var projectSheet = this._projectSheetService.GetProjectFromBAAN(out totalCount, param.iDisplayStart, param.iDisplayLength, fromDate, toDate).AsQueryable();
        //    IQueryable<ProjectImported> filteredProjectSheetList = projectSheet;
        //    var sortColumnIndex = Convert.ToInt32(Request.Params["order[0][column]"]);
        //    Expression<Func<ProjectImported, DateTime>> orderingFunction = (c =>
        //        sortColumnIndex == 1 ? c.PlannedStartDate : c.PlannedStartDate
        //        );

        //    var sortDirection = Request["sSortDir_0"];

        //    if (sortDirection == "asc")
        //    {
        //        filteredProjectSheetList = filteredProjectSheetList.OrderBy(orderingFunction).AsQueryable();
        //    }
        //    else
        //    {
        //        filteredProjectSheetList = filteredProjectSheetList.OrderByDescending(orderingFunction).AsQueryable();
        //    }

        //    var result = projectSheet.ToList().Select(c => new
        //    {
        //        c.ProjectNumber,
        //        SRNumber = c.SRNumber.ToString(),
        //        PlannedStartDate = (c.PlannedStartDate != null || c.PlannedStartDate != DateTime.MinValue) ? c.PlannedStartDate.ToApplicationDateString() : string.Empty,
        //        PlannedFinishedDate = (c.PlannedFinishedDate != null || c.PlannedFinishedDate != DateTime.MinValue) ? c.PlannedFinishedDate.ToApplicationDateString() : string.Empty,
        //        PromiseDate = (c.PromiseDate != null || c.PromiseDate != DateTime.MinValue) ? c.PromiseDate.ToApplicationDateString() : string.Empty,
        //        TruckModel = c.TruckModel,
        //        c.SalesOrder,
        //        CostPrice = c.CostPrice,
        //        SOLD_FS=c.SOLD_FS
        //    });
        //    return Json(new
        //    {
        //        param.sEcho,
        //        iTotalRecords = totalCount,
        //        iTotalDisplayRecords = totalCount,
        //        aaData = result,
        //    }, JsonRequestBehavior.AllowGet);
        //}

        [CustomAuthorize(Module = "ProjectSheetManagement")]
        public ActionResult GetAllProjectsFromMISImport(jQueryDataTableParamModel param, DateTime? fromDate = null, DateTime? toDate = null)
        {
            if (fromDate.HasValue && toDate.HasValue)
            {
                if (fromDate.Value > toDate.Value)
                {
                    return Json(new
                    {
                        param.sEcho,
                        iTotalRecords = 0,
                        iTotalDisplayRecords = 0,
                        aaData = new { },
                    }, JsonRequestBehavior.AllowGet);
                }
            }

            var projectSheet = _projectSheetService.GetProjectsFromMISImport();
            IQueryable<MISImport> filteredProjectSheetList = projectSheet;

            if (fromDate != null)
            {
                filteredProjectSheetList = projectSheet.Where(x => DbFunctions.TruncateTime(x.PlannedStartDate) >= DbFunctions.TruncateTime(fromDate.Value));
            }

            if (toDate != null)
            {
                filteredProjectSheetList = projectSheet.Where(x => DbFunctions.TruncateTime(x.PlannedStartDate) <= DbFunctions.TruncateTime(toDate.Value));
            }


            var sortColumnIndex = Convert.ToInt32(Request.Params["order[0][column]"]);
            Expression<Func<MISImport, DateTime>> orderingFunction = (c =>
                sortColumnIndex == 1 ? c.PlannedStartDate : c.PlannedStartDate
                );

            var sortDirection = Request["sSortDir_0"];

            if (sortDirection == "asc")
            {
                filteredProjectSheetList = filteredProjectSheetList.OrderBy(orderingFunction);
            }
            else
            {
                filteredProjectSheetList = filteredProjectSheetList.OrderByDescending(orderingFunction);
            }
            var displayedProjectSheetList = filteredProjectSheetList.Skip(param.iDisplayStart).Take(param.iDisplayLength == 0 ? 10 : param.iDisplayLength).ToList();

            var result = _projectSheetService.SyncMISImportProject(displayedProjectSheetList).Select(c => new
            {
                c.ProjectNumber,
                SRNumber = c.SRNumber.ToString(),
                PlannedStartDate = (c.PlannedStartDate != null || c.PlannedStartDate != DateTime.MinValue) ? c.PlannedStartDate.ToApplicationDateString() : string.Empty,
                PlannedFinishedDate = (c.PlannedFinishedDate != null || c.PlannedFinishedDate != DateTime.MinValue) ? c.PlannedFinishedDate.ToApplicationDateString() : string.Empty,
                PromiseDate = (c.PromiseDate != null || c.PromiseDate != DateTime.MinValue) ? c.PromiseDate.ToApplicationDateString() : string.Empty,
                TruckModel = c.TruckModel,
                c.SalesOrder,
                CostPrice = c.CostPrice,
                SOLD_FS = c.SOLD_FS
            });
            return Json(new
            {
                param.sEcho,
                iTotalRecords = projectSheet.Count(),
                iTotalDisplayRecords = filteredProjectSheetList.Count(),
                aaData = result,
            }, JsonRequestBehavior.AllowGet);
        }

        [CustomAuthorize(Module = "ProjectSheetManagement")]
        [HttpPost]
        public ActionResult SaveProject(List<ProjectImported> model)
        {
            try
            {
                var result = _projectSheetService.CreateProjectSheet(model);

                return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "The querry cannot be processed because of error." }, JsonRequestBehavior.AllowGet);
            }
            return View();
        }

        [CustomAuthorize(Module = "ProjectSheetManagement")]
        [HttpPost]
        public ActionResult DeleteMISImportProjects(List<ProjectImported> model)
        {
            try
            {
                var result = _projectSheetService.DeleteProjectSheet(model);

                return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "The querry cannot be processed because of error." }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion

        #region ExportToExcel

        public JsonResult ExportProcessSheet(string dateType = null, DateTime? from = null, DateTime? to = null, string currentStationIds = null, string projectNo = null, string truckModelIds = null, string truckCatIds = null, string keyword = null)
        {
            //var lastStage = _processStageService.GetAllProcessingStage().OrderByDescending(x => x.SequenceNumber).FirstOrDefault();
            var projectSheet = this._projectSheetService.GetAllProjectSheet();//.Where(x => x.CurrentStation.ProcessingStageId != lastStage.Id);
            //var projectSheet = this._projectSheetService.GetAllProjectSheet();
            IQueryable<ProjectSheet> filteredProjectSheetList = projectSheet;

            if (!string.IsNullOrEmpty(currentStationIds))
            {
                var stationIds = currentStationIds.Split(',').Select(s => Guid.Parse(s)).ToList();
                filteredProjectSheetList = filteredProjectSheetList.Where(x => x.CurrentStationId != null && stationIds.Contains(x.CurrentStationId.Value));
                //filteredProjectSheetList = projectSheet.Where(x => stationIds.Contains(x.CurrentStationId.Value));
            }
            if (!string.IsNullOrEmpty(projectNo))
            {
                filteredProjectSheetList = filteredProjectSheetList.Where(x => x.ProjectNumber == projectNo.Trim());
            }
            if (!string.IsNullOrEmpty(truckModelIds))
            {
                var truckModels = truckModelIds.Split(',').Select(s => Guid.Parse(s)).ToList();
                filteredProjectSheetList = filteredProjectSheetList.Where(x => truckModels.Contains(x.TruckModelId));
            }

            if (!string.IsNullOrEmpty(truckCatIds))
            {
                var Ids = truckCatIds.Split(',').Select(s => Guid.Parse(s)).ToList();
                filteredProjectSheetList = filteredProjectSheetList.Where(x => Ids.Contains(x.TruckModel.TruckModelCategoryId));
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                filteredProjectSheetList = filteredProjectSheetList.Where(x => x.Keywords.Contains(keyword.Trim()));
            }

            if (!string.IsNullOrEmpty(dateType))
            {
                if (dateType.ToLower() == "importeddate")
                {
                    if (from.HasValue)
                    {
                        filteredProjectSheetList = filteredProjectSheetList.Where(x => DbFunctions.TruncateTime(x.CreatedDate) >= DbFunctions.TruncateTime(from.Value));
                    }
                    if (to.HasValue)
                    {
                        filteredProjectSheetList = filteredProjectSheetList.Where(x => DbFunctions.TruncateTime(x.CreatedDate) <= DbFunctions.TruncateTime(to.Value));
                    }
                }
                else if (dateType.ToLower() == "plannedsetdate")
                {
                    if (from.HasValue)
                    {
                        filteredProjectSheetList = filteredProjectSheetList.Where(x => DbFunctions.TruncateTime(x.PlannedSetDate) >= DbFunctions.TruncateTime(from.Value));
                    }
                    if (to.HasValue)
                    {
                        filteredProjectSheetList = filteredProjectSheetList.Where(x => DbFunctions.TruncateTime(x.PlannedSetDate) <= DbFunctions.TruncateTime(to.Value));
                    }
                }
                else if (dateType.ToLower() == "plannedofflinedate")
                {
                    if (from.HasValue)
                    {
                        filteredProjectSheetList = filteredProjectSheetList.Where(x => DbFunctions.TruncateTime(x.PlannedOfflineDate) >= DbFunctions.TruncateTime(from.Value));
                    }
                    if (to.HasValue)
                    {
                        filteredProjectSheetList = filteredProjectSheetList.Where(x => DbFunctions.TruncateTime(x.PlannedOfflineDate) <= DbFunctions.TruncateTime(to.Value));
                    }
                }
                else if (dateType.ToLower() == "actualsetdate")
                {
                    if (from.HasValue)
                    {
                        filteredProjectSheetList = filteredProjectSheetList.Where(x => DbFunctions.TruncateTime(x.ActualSetDate) >= DbFunctions.TruncateTime(from.Value));
                    }
                    if (to.HasValue)
                    {
                        filteredProjectSheetList = filteredProjectSheetList.Where(x => DbFunctions.TruncateTime(x.ActualSetDate) <= DbFunctions.TruncateTime(to.Value));
                    }
                }
                else if (dateType.ToLower() == "actualofflinedate")
                {
                    if (from.HasValue)
                    {
                        filteredProjectSheetList = filteredProjectSheetList.Where(x => DbFunctions.TruncateTime(x.ActualOfflineDate) >= DbFunctions.TruncateTime(from.Value));
                    }
                    if (to.HasValue)
                    {
                        filteredProjectSheetList = filteredProjectSheetList.Where(x => DbFunctions.TruncateTime(x.ActualOfflineDate) <= DbFunctions.TruncateTime(to.Value));
                    }
                }
                else if (dateType.ToLower() == "actualcompleteddate")
                {
                    if (from.HasValue)
                    {
                        filteredProjectSheetList = filteredProjectSheetList.Where(x => DbFunctions.TruncateTime(x.ProductionCompleteDate) >= DbFunctions.TruncateTime(from.Value));
                    }
                    if (to.HasValue)
                    {
                        filteredProjectSheetList = filteredProjectSheetList.Where(x => DbFunctions.TruncateTime(x.ProductionCompleteDate) <= DbFunctions.TruncateTime(to.Value));
                    }
                }
            }

            var intermediateResult = filteredProjectSheetList.Select(c => new
            {
                Id = c.Id,
                SequenceNumber = c.SequenceNumber,
                ProjectNumber = c.ProjectNumber,
                SerialNumber = c.SerialNumber,
                PlannedSetDate = c.PlannedSetDate,
                ActualSetDate = c.ActualSetDate,
                PlannedOfflineDate = c.PlannedOfflineDate,
                ActualOfflineDate = c.ActualOfflineDate,
                ProductionCompleteDate = c.ProductionCompleteDate,
                ProjectCloseDate = c.ProjectCloseDate,
                PromiseDate = c.PromiseDate,
                TruckModel = c.TruckModel.Caption,
                SOLDFS = c.SOLDFS,
                EstimatedCost = c.EstimatedCost,
                ProductionOrdersStatus = c.ProductionOrdersStatusId.HasValue ? c.ProductionOrdersStatus.Caption : string.Empty,
                ProductionOrdersStatusId = c.ProductionOrdersStatusId,
                JobCard = c.JobCardId.HasValue ? c.JobCard.Caption : string.Empty,
                JobCardId = c.JobCardId,
                //c.Notes,
                //c.MFGNotes,
                BarcodeNumber = c.BarcodeNumber,
                Notes = c.Notes ?? string.Empty,
                MFGNotes = c.MFGNotes ?? string.Empty,
                ProcessingStageName = c.CurrentStation != null ? c.CurrentStation.ProcessingStage.Name : string.Empty,
                CurrentStation = c.CurrentStationId.HasValue ? c.CurrentStation.Caption : string.Empty,
                CurrentStationDate = c.CurrentStationDate,
                CurrentStationProcessingStageId = c.CurrentStation != null ? c.CurrentStation.ProcessingStageId : Guid.Empty,
                IsECO = c.IsECO.HasValue && c.IsECO == true ? true : false,
                ECOComment = c.ECOComment ?? string.Empty
                //ECOComment = string.Empty
            }).ToList();

            var result = intermediateResult.Select(c => new ProjectDto
            {
                Id = c.Id,
                SequenceNumber = c.SequenceNumber,
                ProjectNumber = c.ProjectNumber,
                SerialNumber = c.SerialNumber,
                InspectionLastScanDate = null,
                AdjustmentLastScanDate = null,
                RecheckLastScanDate = null,
                BULastScanDate = null,
                CompletionLastScanDate = null,
                PlannedSetDate = c.PlannedSetDate.HasValue ? c.PlannedSetDate.Value.ToApplicationDateString() : string.Empty,
                ActualSetDate = c.ActualSetDate.HasValue ? c.ActualSetDate.Value.ToApplicationDateString() : string.Empty,
                PlannedOfflineDate = c.PlannedOfflineDate.HasValue ? c.PlannedOfflineDate.Value.ToApplicationDateString() : string.Empty,
                ActualOfflineDate = c.ActualOfflineDate.HasValue ? c.ActualOfflineDate.Value.ToApplicationDateString() : string.Empty,
                ProductionCompleteDate = c.ProductionCompleteDate.HasValue ? c.ProductionCompleteDate.Value.ToApplicationDateString() : string.Empty,
                ProjectCloseDate = c.ProjectCloseDate.HasValue ? c.ProjectCloseDate.Value.ToApplicationDateString() : string.Empty,
                PromiseDate = c.PromiseDate != null ? c.PromiseDate.Value.ToApplicationDateString() : string.Empty,
                TruckModel = c.TruckModel,
                SOLDFS = c.SOLDFS,
                EstimatedCost = c.EstimatedCost,
                ProductionOrdersStatus = c.ProductionOrdersStatus,
                ProductionOrdersStatusId = c.ProductionOrdersStatusId,
                JobCard = c.JobCard,
                JobCardId = c.JobCardId,
                //c.Notes,
                //c.MFGNotes,
                BarcodeNumber = c.BarcodeNumber,
                Notes = c.Notes ?? string.Empty,
                MFGNotes = c.MFGNotes ?? string.Empty,
                ProcessingStageName = c.ProcessingStageName,
                CurrentStation = c.CurrentStation,
                CurrentStationDate = c.CurrentStationDate.HasValue ? c.CurrentStationDate.Value.ToApplicationDateString() : string.Empty,
               // IsProblematic = c.CurrentStationProcessingStageId != Guid.Empty ? _projectSheetService.IsInProblematicState(c.Id, c.CurrentStationProcessingStageId) : false,
                IsECO = c.IsECO,
                ECOComment = c.ECOComment
                //ECOComment = string.Empty
            }).ToList();

            var filteredProjectSheetIds = result.Select(c => c.Id).ToList();


            var index = 0;
            var batchSize = 1000;
            var totalProjectCount = filteredProjectSheetIds.Count();
            var stationScanned = new List<StationScanLogDto>();
            while (index * batchSize < totalProjectCount)
            {
                var batchedProjectIds = filteredProjectSheetIds.Skip(batchSize * index).Take(batchSize);
                index++;
                var projectSheetStationScanLogList = _projectSheetStationScanLogService.GetAllProjectSheetStationScanLog()
                    .Where(c => batchedProjectIds.Any(x => x == c.ProjectSheetId)
                )
                    .Select(c => new
                    {
                        c.StationId,
                        c.ProjectSheetId,
                        c.ScannedDate
                    })
                    .ToList();

               stationScanned.AddRange((from projectSheetStationScanLog in projectSheetStationScanLogList
                                      join station in _stationService.GetAllStation()
                                      on projectSheetStationScanLog.StationId equals station.Id into stationLeft
                                      from station in stationLeft.DefaultIfEmpty()
                                      join processingStage in _processStageService.GetAllProcessingStage()
                                      on station.ProcessingStageId equals processingStage.Id into processingStageLeft
                                      from processingStage in processingStageLeft.DefaultIfEmpty()
                                          //where projectSheetIds.Any(projectSheetId => projectSheetId == projectSheetStationScanLog.ProjectSheetId)
                                      group new { projectSheetStationScanLog, processingStage } by new { projectSheetStationScanLog.ProjectSheetId, projectSheetStationScanLog.StationId, processingStage.Name, projectSheetStationScanLog.ScannedDate }
                                      into grp
                                      select new StationScanLogDto
                                      {
                                          ProjectSheetId = grp.FirstOrDefault().projectSheetStationScanLog.ProjectSheetId,
                                          StationId = grp.FirstOrDefault().projectSheetStationScanLog.StationId,
                                          StationName = grp.FirstOrDefault().processingStage.Name,
                                          LastScanDate = grp.FirstOrDefault().projectSheetStationScanLog.ScannedDate

                                      }).OrderByDescending(x => x.LastScanDate).ToList());

            }

            foreach (var item in result)
            {
                var recheckLastScanDate = stationScanned.FirstOrDefault(x => item.Id == x.ProjectSheetId && x.StationName == "ReCheck Station");
                var adjustmentLastScanDate = stationScanned.FirstOrDefault(x => item.Id == x.ProjectSheetId && x.StationName == "Adjustment Station");
                var BULastScanDate = stationScanned.FirstOrDefault(x => item.Id == x.ProjectSheetId && x.StationName == "Paint Inspection Station");
                var CompletionLastScanDate = stationScanned.FirstOrDefault(x => item.Id == x.ProjectSheetId && x.StationName == "Completion Station");
                var InspectionLastScanDate = stationScanned.FirstOrDefault(x => item.Id == x.ProjectSheetId && x.StationName == "QA Station");


                item.RecheckLastScanDate = recheckLastScanDate != null ? recheckLastScanDate.LastScanDate.ToApplicationDateString() : null;
                item.AdjustmentLastScanDate = adjustmentLastScanDate != null ? adjustmentLastScanDate.LastScanDate.ToApplicationDateString() : null; //stationScanned.OrderByDescending(x => x.LastScanDate).Where(x => x.ProjectSheetId == item.Id && x.StationName == "Adjustment Station").FirstOrDefault().LastScanDate;
                item.BULastScanDate = BULastScanDate != null ? BULastScanDate.LastScanDate.ToApplicationDateString() : null; //stationScanned.OrderByDescending(x => x.LastScanDate).Where(x => x.ProjectSheetId == item.Id && x.StationName == "Paint Inspection Station").FirstOrDefault().LastScanDate;
                item.CompletionLastScanDate = CompletionLastScanDate != null ? CompletionLastScanDate.LastScanDate.ToApplicationDateString() : null; //stationScanned.OrderByDescending(x => x.LastScanDate).Where(x => x.ProjectSheetId == item.Id && x.StationName == "Completion Station").FirstOrDefault().LastScanDate;
                item.InspectionLastScanDate = InspectionLastScanDate != null ? InspectionLastScanDate.LastScanDate.ToApplicationDateString() : null; //stationScanned.OrderByDescending(x => x.LastScanDate).Where(x => x.ProjectSheetId == item.Id && x.StationName == "QA Station").FirstOrDefault().LastScanDate;
            }

            var folderName = ConfigurationManager.AppSettings["ProcessReport"];
            var actualFileName = CreateExcel(result, folderName);
            return Json(new { success = string.IsNullOrEmpty(actualFileName) ? false : true, actualFileName = actualFileName }, JsonRequestBehavior.AllowGet);

        }

        public FileResult DownLoadExcel(string actualFileName)
        {
            var _fileName = actualFileName;
            var folderName = ConfigurationManager.AppSettings["ProcessReport"];
            string fileSource = Path.Combine(Server.MapPath("~/" + folderName), _fileName);
            return File(fileSource, "application/vnd.ms-excel", "ProcessReport" + ".xlsx");
        }

        public string CreateExcel(IEnumerable<ProjectDto> entity, string folderName)
        {
            try
            {
                var uniqueFileName = Guid.NewGuid();
                var fileName = uniqueFileName + ".xlsx";
                var path = Server.MapPath("~/" + folderName);
                string fileSource = Path.Combine(Server.MapPath("~/" + folderName), fileName);
                bool isExists = Directory.Exists(path);
                if (!isExists)
                {
                    Directory.CreateDirectory(path);
                }
                if (System.IO.File.Exists(fileSource))
                {
                    System.IO.File.Delete(fileSource);
                }


                using (
                    SpreadsheetDocument document = SpreadsheetDocument.Create(fileSource,
                        SpreadsheetDocumentType.Workbook))
                {
                    WorkbookPart workbookPart = document.AddWorkbookPart();
                    workbookPart.Workbook = new Workbook();

                    WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                    worksheetPart.Worksheet = new Worksheet();

                    WorkbookStylesPart stylePart = workbookPart.AddNewPart<WorkbookStylesPart>();
                    stylePart.Stylesheet = CreateStylesheet();
                    stylePart.Stylesheet.Save();


                    // Setting up columns for Custom Width
                    Columns columns = new Columns(
                        new Column
                        {
                            Min = 4,//column start index
                            Max = 4,//column end index
                            Width = 25,
                            CustomWidth = true
                        },
                            new Column
                            {
                                Min = 5,//column start index
                                Max = 11,//column end index
                                Width = 20,
                                CustomWidth = true
                            });

                    worksheetPart.Worksheet.AppendChild(columns);

                    Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());
                    Sheet sheet = new Sheet()
                    {
                        Id = workbookPart.GetIdOfPart(worksheetPart),
                        SheetId = 1,
                        Name = "Sheet1"
                    };
                    sheets.Append(sheet);
                    workbookPart.Workbook.Save();
                    SheetData sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());

                    // Constructing header
                    Row row = new Row();
                    // Insert the header row to the Sheet Data
                    sheetData.AppendChild(this.GetHeader());


                    var allData = entity.OrderBy(x => x.PlannedSetDate).ToList().Select(c => new
                    {
                        c.Id,
                        c.SequenceNumber,
                        c.ProjectNumber,
                        c.SerialNumber,
                        PlannedSetDate = c.PlannedSetDate,
                        ActualSetDate = c.ActualSetDate,
                        PlannedOfflineDate = c.PlannedOfflineDate,
                        ActualOfflineDate = c.ActualOfflineDate,
                        ProductionCompleteDate = c.ProductionCompleteDate,
                        ProjectCloseDate = c.ProjectCloseDate,
                        PromiseDate = c.PromiseDate,
                        TruckModel = c.TruckModel,
                        c.SOLDFS,
                        c.EstimatedCost,
                        ProductionOrdersStatus = c.ProductionOrdersStatus,
                        JobCard = c.JobCard,
                        c.Notes,
                        c.MFGNotes,
                        c.BarcodeNumber,
                        ProcessingStageName = c.ProcessingStageName,
                        CurrentStation = c.CurrentStation,
                        CurrentStationDate = c.CurrentStationDate,
                        c.AdjustmentLastScanDate,
                        c.BULastScanDate,
                        c.CompletionLastScanDate,
                        c.InspectionLastScanDate,
                        c.RecheckLastScanDate                       
                    }).ToList();
                    // Inserting
                    uint rowIndex = 2;
                    //var plannedSetDate = "";


                    foreach (var x in allData)
                    {
                        if (x != null)
                        {
                            row = new Row();
                            row.RowIndex = new UInt32Value(rowIndex);

                            rowIndex = row.RowIndex.Value + 1;
                            //rowIndex++;
                            row.Append(
                 ConstructCell("", CellValues.String),
                 ConstructCell(x.SequenceNumber.ToString(), CellValues.Number),
                 ConstructCell(x.ProjectNumber, CellValues.Number),
                 ConstructCell(x.SerialNumber, CellValues.Number),
                 ConstructCell(x.PlannedSetDate, CellValues.Date),
                 ConstructCell(x.ActualSetDate, CellValues.Date),
                 ConstructCell(x.PlannedOfflineDate, CellValues.Date),
                 ConstructCell(x.InspectionLastScanDate, CellValues.Date),
                 ConstructCell(x.AdjustmentLastScanDate, CellValues.Date),
                 ConstructCell(x.RecheckLastScanDate, CellValues.Date),
                 ConstructCell(x.BULastScanDate, CellValues.Date),
                 ConstructCell(x.ActualOfflineDate, CellValues.Date),
                 ConstructCell(x.ProductionCompleteDate, CellValues.Date),
                 ConstructCell(x.ProjectCloseDate, CellValues.Date),
                 ConstructCell(x.PromiseDate, CellValues.Date),
                 ConstructCell(x.TruckModel, CellValues.String),
                 ConstructCell(x.SOLDFS, CellValues.String),
                 ConstructCell(x.EstimatedCost.ToString(), CellValues.Number),
                 ConstructCell(x.ProductionOrdersStatus, CellValues.String),
                 ConstructCell(x.JobCard, CellValues.String),
                 ConstructCell(x.BarcodeNumber, CellValues.String),
                 ConstructCell(x.CurrentStation, CellValues.String),
                 ConstructCell(x.CurrentStationDate, CellValues.Date),
                 ConstructCell(x.Notes, CellValues.String),
                 ConstructCell(x.MFGNotes, CellValues.String)
                 );

                            sheetData.AppendChild(row);


                        }
                    }
                    worksheetPart.Worksheet.Save();

                }
                // Merge(fileSource);
                return fileName;

            }
            catch (Exception ex)
            {
                return string.Empty;
            }


        }

        private Stylesheet CreateStylesheet()
        {
            var StyleSheet = new Stylesheet();

            StyleSheet.NumberingFormats = new NumberingFormats();
            var numberingFormats = StyleSheet.NumberingFormats;

            //start : custom date format
            string dateFormatCode = "dd/mm/yyyy";
            var dateFormat = new NumberingFormat
            {
                NumberFormatId = UInt32Value.FromUInt32(164),//deafault upto 163 so any custom should start from 164
                FormatCode = StringValue.FromString(dateFormatCode)
            };
            numberingFormats.AppendChild(dateFormat);
            numberingFormats.Count = Convert.ToUInt32(numberingFormats.Count());

            // Create "fonts" node.
            var Fonts = new Fonts();
            Fonts.Append(new Font()
            {
                FontName = new FontName() { Val = "Calibri" },
                FontSize = new FontSize() { Val = 11 },
                FontFamilyNumbering = new FontFamilyNumbering() { Val = 2 },
            });

            Fonts.Count = (uint)Fonts.ChildElements.Count;

            // Create "fills" node.
            var Fills = new Fills();
            Fills.Append(new Fill()
            {
                PatternFill = new PatternFill() { PatternType = PatternValues.None }
            });
            Fills.Append(new Fill()
            {
                PatternFill = new PatternFill() { PatternType = PatternValues.Gray125 }
            });

            Fills.Count = (uint)Fills.ChildElements.Count;

            // Create "borders" node.
            var Borders = new Borders();
            Borders.Append(new Border()
            {
                LeftBorder = new LeftBorder(),
                RightBorder = new RightBorder(),
                TopBorder = new TopBorder(),
                BottomBorder = new BottomBorder(),
                DiagonalBorder = new DiagonalBorder()
            });

            Borders.Count = (uint)Borders.ChildElements.Count;

            // Create "cellStyleXfs" node.
            var CellStyleFormats = new CellStyleFormats();
            CellStyleFormats.Append(new CellFormat()
            {
            });

            CellStyleFormats.Count = (uint)CellStyleFormats.ChildElements.Count;

            // Create "cellXfs" node.
            var CellFormats = new CellFormats();
            CellFormats.Append(new CellFormat()
            {
                BorderId = 0,
                FillId = 0,
                FontId = 0,
                NumberFormatId = 164, /*see //social.msdn.microsoft.com/Forums/office/en-US/e27aaf16-b900-4654-8210-83c5774a179c/xlsx-numfmtid-predefined-id-14-doesnt-match?forum=oxmlsdk */
                FormatId = 0,
                ApplyNumberFormat = true
            });

            CellFormats.Count = (uint)CellFormats.ChildElements.Count;

            // Create "cellStyles" node.
            var CellStyles = new CellStyles();
            CellStyles.Append(new CellStyle()
            {
                Name = "Normal",
                FormatId = 0,
                BuiltinId = 0
            });
            CellStyles.Count = (uint)CellStyles.ChildElements.Count;
            CellFormats cellFormats = new CellFormats(
                   new CellFormat()
                   {
                       FontId = 0,
                       BorderId = 0,
                       FillId = 0,
                   }, // default
                   new CellFormat()
                   {
                       BorderId = 0,
                       FillId = 0,
                       FontId = 0,
                       NumberFormatId = 14,
                       FormatId = 0,
                       ApplyNumberFormat = true
                   }
               );

            Stylesheet styleSheet = new Stylesheet(Fonts, Fills, Borders, cellFormats);
            return styleSheet;

            //return StyleSheet;
        }
        private void Merge(string filesource)
        {
            string docName = filesource;
            string sheetName = "Sheet1";
            string cell1Name = "A2";
            string cell2Name = "A6";



            using (SpreadsheetDocument document = SpreadsheetDocument.Open(docName, true))
            {

                Worksheet worksheet = GetWorksheet(document, sheetName);


                //foreach (var item in cells)
                //{
                //Create Spreadsheet cells.
                CreateSpreadsheetCell(worksheet, cell1Name);
                CreateSpreadsheetCell(worksheet, cell2Name);
                MergeCells mergeCells;

                if (worksheet.Elements<MergeCells>().Count() > 0)
                    mergeCells = worksheet.Elements<MergeCells>().First();
                else
                {
                    mergeCells = new MergeCells();

                    // Insert a MergeCells object into the specified position.
                    if (worksheet.Elements<CustomSheetView>().Count() > 0)
                        worksheet.InsertAfter(mergeCells, worksheet.Elements<CustomSheetView>().First());
                    else
                        worksheet.InsertAfter(mergeCells, worksheet.Elements<SheetData>().First());
                }

                // Create the merged cell and append it to the MergeCells collection.
                MergeCell mergeCell = new MergeCell()
                {
                    Reference =
                        new StringValue(cell1Name + ":" + cell2Name)

                };
                mergeCells.Append(mergeCell);
                worksheet.Save();
                //}
            }
        }
        private static Worksheet GetWorksheet(SpreadsheetDocument document, string worksheetName)
        {
            IEnumerable<Sheet> sheets = document.WorkbookPart.Workbook
                .Descendants<Sheet>().Where(s => s.Name == worksheetName);
            WorksheetPart worksheetPart = (WorksheetPart)document.WorkbookPart
                .GetPartById(sheets.First().Id);
            return worksheetPart.Worksheet;
        }

        // Create a spreadsheet cell. 
        private static void CreateSpreadsheetCell(Worksheet worksheet, string cellName)
        {
            string columnName = GetColumnName(cellName);
            uint rowIndex = GetRowIndex(cellName);
            IEnumerable<Row> rows = worksheet.Descendants<Row>().Where(r => r
                .RowIndex.Value == rowIndex);
            Row row = rows.First();
            IEnumerable<Cell> cells = row.Elements<Cell>().Where(c => c.CellReference
                .Value == cellName);
            //var cells =worksheet.Descendants<Cell>();//.Where(c => c.CellReference == cellName).FirstOrDefault();
        }
        private static uint GetRowIndex(string cellName)
        {
            // Create a regular expression to match the row index portion the cell name.
            Regex regex = new Regex(@"\d+");
            Match match = regex.Match(cellName);

            return uint.Parse(match.Value);
        }
        // Parse the cell name to get the column name.
        private static string GetColumnName(string cellName)
        {
            // Create a regular expression to match the column name portion of the cell name.
            Regex regex = new Regex("[A-Za-z]+");
            Match match = regex.Match(cellName);
            return match.Value;
        }

        private Cell ConstructCell(string value, CellValues dataType
            // , UInt32 dateStyleIndex = 0
            )
        {

            if (dataType == CellValues.Date)
            {
                /*  if (!string.IsNullOrEmpty(value))
                  {
                      return new Cell()
                      {
                          CellValue = new CellValue(DateTime.Parse(value).ToString("s")),
                          DataType = new EnumValue<CellValues>(CellValues.Date),
                          StyleIndex = 1
                      };
                  }
                  else
                  {
                      return new Cell()
                      {
                          CellValue = new CellValue(""),
                          DataType = new EnumValue<CellValues>(CellValues.String),
                          StyleIndex = 0
                      };
                  }*/

                return new Cell()
                {
                    CellValue = new CellValue(!string.IsNullOrEmpty(value) ? DateTime.Parse(value).ToString("s") : value),
                    DataType = new EnumValue<CellValues>(CellValues.Date),
                    StyleIndex = 1
                };

            }
            return new Cell()
            {
                CellValue = new CellValue(value),
                DataType = new EnumValue<CellValues>(dataType),
                StyleIndex = 0
            };
        }

        private Row GetHeader()
        {
            //var _list = new ArrayList();
            // Constructing header
            Row row = new Row();
            row.RowIndex = 1;
            row.Append(
            ConstructCell("MONTH SCHEDULE", CellValues.String),
            ConstructCell("SEQ", CellValues.String),
            ConstructCell("CMHC PJCT", CellValues.String),
            ConstructCell("SERIAL Number", CellValues.String),
            ConstructCell("PLANNED SET DATE", CellValues.String),
            ConstructCell("ACTUAL SET DATE", CellValues.String),
            ConstructCell("PLANNED OFFLINE DATE", CellValues.String),
            ConstructCell("INSPECTION LAST SCAN DATE", CellValues.String),
            ConstructCell("ADJUSTMENT LAST SCAN DATE", CellValues.String),
            ConstructCell("RECHECK LAST SCAN DATE", CellValues.String),
            ConstructCell("BU LAST SCAN DATE", CellValues.String),
            ConstructCell("ACTUAL OFFLINE DATE", CellValues.String),
            ConstructCell("PRODUCTION N COMPLETE DATE", CellValues.String),
            ConstructCell("PROJECT CLOSE DATE", CellValues.String),
            ConstructCell("PROMISE DATE", CellValues.String),
            ConstructCell("MODEL", CellValues.String),
            ConstructCell("SOLD/FS", CellValues.String),
            ConstructCell("EST COST", CellValues.String),
            ConstructCell("PRODUCTION ORDER STATUS", CellValues.String),
            ConstructCell("JOB CARD", CellValues.String),
            ConstructCell("BARCODE", CellValues.String),
            ConstructCell("CURRENT STATION", CellValues.String),
            ConstructCell("CURRENT STATION DATE", CellValues.String),
            ConstructCell("NOTES", CellValues.String),
            ConstructCell("MFG NOTES", CellValues.String)
            );

            return row;
        }

        #endregion


    }
}