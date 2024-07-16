using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.Entities.DTOModel;
using Repository.Identity;
using Repository.Pattern.Infrastructure.Core;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Data.Entity.Infrastructure;
using System.Data.Entity;
using Newtonsoft.Json;
using ManufacturingInformationSystem.Entities.Constants;
using Service.Pattern.Utilities;
using Service.Pattern.Service.MessageNotification;

namespace Service.Pattern.Service
{
    public class StationService : IStationService
    {
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IStationRepository _stationRepository;
        private readonly IProjectSheetRepository _projectSheetRepository;
        private readonly IApplicationUserRepository _applicationUserRepository;
        private readonly IProjectSheetStationScanLogRepository _projectSheetStationScanLogRepository;
        private readonly IProjectSheetStationScanSnapShotRepository _projectSheetStationScanSnapShotRepo;
        private readonly IScanStatusRepository _scanStatusRepo;
        private readonly IProcessingStageRepository _processStageRepo;
        private readonly IProjectSheetScheduleRepository _projectSheetScheduleRepo;
        private readonly IProjectSheetQualityModuleRepository _projectSheetQualityModuleRepository;
        private readonly IProjectSheetQualityModuleDetailRepository _projectSheetQualityModuleDetailRepository;
        private readonly IProcessSheetSubScheduleService _processSheetSubSchedulesService;
        private readonly IProcessSheetCTWTScheduleService _processSheetCTWTSchedulesService;
        private readonly IProcessSheetMaterialsService _processSheetMaterialsService;
        private readonly IMessageNotification _iMessageNotification;
        private readonly IProjectSheetService _projectSheetService;
        private readonly IProcessSheetCTWTScheduleService _processSheetCTWTScheduleService;
        private readonly IProjectSheetQualityModuleReturnToAdjustCountRepository _projectSheetQualityModuleReturnToAdjustCount;
        private readonly IProjectSheetQualityModuleReturnToAdjustRepository _projectSheetQualityModuleReturnToAdjust;


        public StationService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IStationRepository stationRepository,
            IProjectSheetRepository projectSheetRepository,
            IApplicationUserRepository applicationUserRepository,
            IProjectSheetStationScanLogRepository projectSheetStationScanLogRepository,
            IProjectSheetStationScanSnapShotRepository projectSheetStationScanSnapShotRepo,
            IScanStatusRepository scanStatusRepo,
            IProcessingStageRepository processStageRepo,
            IProjectSheetScheduleRepository projectSheetScheduleRepo,
            IProjectSheetQualityModuleRepository projectSheetQualityModuleRepository,
            IProcessSheetSubScheduleService processSheetSubSchedulesService,
            IProcessSheetCTWTScheduleService processSheetCTWTSchedulesService,
            IProcessSheetMaterialsService processSheetMaterialsService
,
            IMessageNotification iMessageNotification,
            IProjectSheetService projectSheetService,
            IProcessSheetCTWTScheduleService processSheetCTWTScheduleService,
            IProjectSheetQualityModuleDetailRepository projectSheetQualityModuleDetailRepository
,
            IProjectSheetQualityModuleReturnToAdjustCountRepository projectSheetQualityModuleReturnToAdjustCount,
            IProjectSheetQualityModuleReturnToAdjustRepository projectSheetQualityModuleReturnToAdjust)
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            _stationRepository = stationRepository;
            _projectSheetRepository = projectSheetRepository;
            _applicationUserRepository = applicationUserRepository;
            _projectSheetStationScanLogRepository = projectSheetStationScanLogRepository;
            this._projectSheetStationScanSnapShotRepo = projectSheetStationScanSnapShotRepo;
            this._scanStatusRepo = scanStatusRepo;
            this._processStageRepo = processStageRepo;
            this._projectSheetScheduleRepo = projectSheetScheduleRepo;
            this._projectSheetQualityModuleRepository = projectSheetQualityModuleRepository;
            _processSheetSubSchedulesService = processSheetSubSchedulesService;
            _processSheetCTWTSchedulesService = processSheetCTWTSchedulesService;
            _processSheetMaterialsService = processSheetMaterialsService;
            _iMessageNotification = iMessageNotification;
            _projectSheetService = projectSheetService;
            _processSheetCTWTScheduleService = processSheetCTWTScheduleService;
            _projectSheetQualityModuleDetailRepository = projectSheetQualityModuleDetailRepository;
            _projectSheetQualityModuleReturnToAdjustCount = projectSheetQualityModuleReturnToAdjustCount;
            _projectSheetQualityModuleReturnToAdjust = projectSheetQualityModuleReturnToAdjust;
        }

        #endregion

        #region Sation
        public IQueryable<Station> GetAllStation()
        {
            return _stationRepository.TableAsNoTracking;
        }

        public bool CheckBarCodeExist(string barCode, string barcodeNumber)
        {
            bool exist = false;
            var query = _stationRepository.GetAllQueryable().Where(q => q.BarCode == barCode && q.IsActive).ToList();

            if (query.Count > 0)
            {
                exist = true;
            }

            return exist;
        }

        public bool checkIfScanAtSameStation(string projectBarcode, string stationBarcode)
        {
            try
            {
                var ok = true;
                var _projectAssemblyLine = projectBarcode.Split('-')[0].ToLower();
                var _station = stationBarcode.Split('-')[0].ToLower();

                if (_projectAssemblyLine != _station)
                {
                    ok = false;
                }

                return ok;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public ValidationDTO CanProjectBeScanned(string barcode, string barcodeNumber)
        {
            var check = ConfigurationManager.AppSettings["CheckQAModuleValidationApproval"];

            if (check.Equals("true"))
            {
                var processingStageName = this._stationRepository.TableAsNoTracking
                .Where(x =>
                    x.BarCode.Equals(barcode) && x.IsActive
                ).FirstOrDefault().ProcessingStage.Name;


                //==== new validation inforced
                if (processingStageName.Equals(ProcessingStageConstants.QA_STATION))
                {
                    //inspection sacn requested
                    var inspectionRule_QAOfflineNotStarted = this.CanProjectBeScanned_ForInspectionStation(barcode, barcodeNumber);
                    if (inspectionRule_QAOfflineNotStarted.Output == false)
                    {
                        return inspectionRule_QAOfflineNotStarted;
                    }

                }
                else if (processingStageName.Equals(ProcessingStageConstants.CLOSED_STATION))
                {
                    //inspection sacn requested
                    var closedRule1_QACompletionScan = this.CanProjectBeScanned_ForClosedStation(barcode, barcodeNumber);
                    var closedRule2_InspectionApproveScan = this.CanProjectBeScanned_InspectionApproveScan(barcode, barcodeNumber);

                    if (closedRule1_QACompletionScan.Item1 == false || closedRule2_InspectionApproveScan.Item1 == false)
                    {
                        //display all possible Invalid Reason in bulleted list accordingly
                        var errorMessage = "<b style='font-weight:600;'>Scan Unsuccessful!</b><ul class=\"errorListStyle\">";

                        var errorDTOList = closedRule1_QACompletionScan.Item2
                            .Union(closedRule2_InspectionApproveScan.Item2)
                            .ToList();

                        foreach (var item in errorDTOList)
                        {
                            errorMessage += $"<li>{item.Message}</li>";
                        }
                        errorMessage += "</ul>";

                        return new ValidationDTO { Output = false, Message = errorMessage };
                    }

                }
                else if (processingStageName.Equals(ProcessingStageConstants.COMPLETION_STATION))
                {
                    //inspection sacn requested
                    var completionRule1_QAEitherOfflineOrFinalNotStart = this.CanProjectBeScanned_ForCompletionStation(barcode, barcodeNumber);
                    var completionRule2_QAStationNotScan = this.CanProjectBeScanned_InspectionScan_ForCompletionStation(barcode, barcodeNumber);
                    var completionRule3_InspectionApproveScan = this.CanProjectBeScanned_InspectionApproveScan(barcode, barcodeNumber);

                    if (completionRule1_QAEitherOfflineOrFinalNotStart.Item1 == false || completionRule2_QAStationNotScan.Item1 == false || completionRule3_InspectionApproveScan.Item1 == false)
                    {
                        //display all possible Invalid Reason in bulleted list accordingly
                        var errorMessage = "<b style='font-weight: 600;'>Scan Unsuccessful!</b><ul class=\"errorListStyle\">";

                        var errorDTOList = completionRule1_QAEitherOfflineOrFinalNotStart.Item2
                            .Union(completionRule2_QAStationNotScan.Item2)
                            .Union(completionRule3_InspectionApproveScan.Item2)
                            .ToList();

                        foreach (var item in errorDTOList)
                        {
                            errorMessage += $"<li>{item.Message}</li>";
                        }
                        errorMessage += "</ul>";

                        return new ValidationDTO { Output = false, Message = errorMessage };

                    }



                }


                ////==== previous logic 
                //if (processingStageName == ProcessingStageConstants.COMPLETION_STATION || processingStageName == ProcessingStageConstants.CLOSED_STATION)
                //{
                //    var projectSheet = this._projectSheetRepository.TableAsNoTracking.Where(q => q.BarcodeNumber == barcodeNumber && q.PlannedSetDate.HasValue && q.PlannedOfflineDate.HasValue).FirstOrDefault();

                //    var anyQualityInspectionNotApproved = this._projectSheetQualityModuleRepository.TableAsNoTracking
                //        .Where(x => x.ProjectSheetId.Equals(projectSheet.Id))
                //        .Any(x => !x.FinalApprovalDoneBy.HasValue);

                //    if (anyQualityInspectionNotApproved)
                //    {
                //        return new ValidationDTO
                //        {
                //            Message = "Quality Modules Inspection has not been approved. So scan cannot be completed.",
                //            Output = false
                //        };
                //    }
                //}

            }

            return new ValidationDTO { Output = true };
        }
        public ValidationDTO CanProjectBeScannedForPaintStation(string barcode, string barcodeNumber)
        {
            var processingStageName = this._stationRepository.TableAsNoTracking
          .Where(x =>
              x.BarCode.Equals(barcode) && x.IsActive
          ).FirstOrDefault().ProcessingStage.Name;
            // 
            if (processingStageName.Equals(ProcessingStageConstants.PAINT_STATION))
            {
                var projectSheet = this._projectSheetRepository.TableAsNoTracking.Where(q => q.BarcodeNumber == barcodeNumber && q.PlannedSetDate.HasValue && q.PlannedOfflineDate.HasValue).FirstOrDefault();
                var currentStation = this._stationRepository.TableAsNoTracking.Where(x => x.Id == projectSheet.CurrentStationId).FirstOrDefault().ProcessingStage.Name;
                if (currentStation.Equals(ProcessingStageConstants.RECHECK_STATION))
                {
                    return new ValidationDTO { Output = true, Message = "Scan Successful" };
                }
                else if (currentStation.Equals(ProcessingStageConstants.COMPLETION_STATION))
                {
                    return new ValidationDTO { Output = true, Message = "Scan Successful" };
                }
                else if (currentStation.Equals(ProcessingStageConstants.PAINT_STATION))
                {
                    return new ValidationDTO { Output = true, Message = "Scan Successful" };
                }
                else
                {
                    return new ValidationDTO { Output = false, Message = "This Project cannot be scanned on B/U station because the REC station is blank." };
                }

            }
            else if (processingStageName.Equals(ProcessingStageConstants.COMPLETION_STATION))
            {
                var project = this._projectSheetRepository.TableAsNoTracking.Where(q => q.BarcodeNumber == barcodeNumber && q.PlannedSetDate.HasValue && q.PlannedOfflineDate.HasValue).FirstOrDefault();
                var currentStation = this._stationRepository.TableAsNoTracking.Where(x => x.Id == project.CurrentStationId).FirstOrDefault().ProcessingStage.Name;
                if (currentStation.Equals(ProcessingStageConstants.RECHECK_STATION))
                {
                    return new ValidationDTO { Output = false, Message = "This Project cannot be scanned on Completion station because the B/U station is blank." };
                }
                else
                {
                    return new ValidationDTO { Output = true, Message = "Scan Successful" };
                }
            }
            else if (processingStageName.Equals(ProcessingStageConstants.ADJUSTMENT_STATION))
            {
                var checkQAStationScanHistoryQuery = (from projectSheetStationScanSnapShotItem in this._projectSheetStationScanSnapShotRepo.TableAsNoTracking
                                                      join projectSheetStationScanLogItem in this._projectSheetStationScanLogRepository.TableAsNoTracking
                                                      on projectSheetStationScanSnapShotItem.ProjectSheetStationScanLogId equals projectSheetStationScanLogItem.Id
                                                      join projectSheetItem in this._projectSheetRepository.TableAsNoTracking
                                                      on projectSheetStationScanLogItem.ProjectSheetId equals projectSheetItem.Id
                                                      join processStageItem in this._processStageRepo.TableAsNoTracking
                                                      on projectSheetStationScanSnapShotItem.ProcessingStageId equals processStageItem.Id
                                                      where projectSheetItem.BarcodeNumber == barcodeNumber
                                                      && processStageItem.Name == ProcessingStageConstants.QA_STATION
                                                      select projectSheetItem.Id);
                if(!checkQAStationScanHistoryQuery.Any())
                {
                    return new ValidationDTO { Output = false, Message = "This Project cannot be scanned on Adjustment station because the Inspection station has not been scanned." };
                }
                else
                {
                    return new ValidationDTO { Output = true, Message = "Scan Successful" };
                }
            }
            else
            {
                return new ValidationDTO { Output = true, Message = "Scan Successful" };
            }
          
        }



        public ValidationDTO SubmitScan(string barCode, string barcodeNumber, Guid userId, out string processingStage)
        {
            //bool exist = false;
            var result = new ValidationDTO();
            result.Output = false;
            var query = _stationRepository.GetAllQueryable().Where(q => q.BarCode == barCode && q.IsActive).FirstOrDefault();
            var projectSheet = _projectSheetRepository.GetAllQueryable().Where(q => q.BarcodeNumber == barcodeNumber && q.PlannedSetDate.HasValue && q.PlannedOfflineDate.HasValue).OrderByDescending(b => b.CreatedDate).FirstOrDefault();


            // Check 
            if (query != null)
            {
                result = this.UpdateProjectSheet(projectSheet.Id, query.ProcessingStage.Name, userId, query.Id);
                processingStage = query.ProcessingStage.Name;

                var broadCastData = this.PreparedDataForBroadCastingDailyProductionStatus(projectSheet.Id);
                result.Data = broadCastData.Data;

                this.BroadCastDailyProductionStatus(processingStage, result, projectSheet);
            }
            else
            {
                processingStage = "";
            }
            return result;

        }


        private bool ZeroDefectProject(Guid projectSheetId)
        {
            var projectSheetIdWithDefects = (from projectSheetQualityModuleItem in _projectSheetQualityModuleRepository.TableAsNoTracking
                                             join projectSheetQualityModuleDetailItem in _projectSheetQualityModuleDetailRepository.TableAsNoTracking
                                             on projectSheetQualityModuleItem.Id equals projectSheetQualityModuleDetailItem.ProjectSheetQualityModuleId
                                             where projectSheetQualityModuleItem.QualityModule.Name.Equals("Quality Module1") && projectSheetQualityModuleItem.ProjectSheetId.Equals(projectSheetId)
                                             //projectSheetIds.Any(projectSheetId => projectSheetId == projectSheetQualityModuleItem.ProjectSheetId)
                                             &&
                                             (projectSheetQualityModuleDetailItem.HadIssue.HasValue && projectSheetQualityModuleDetailItem.HadIssue.Value == true)
                                             &&
                                             projectSheetQualityModuleItem.FinalApprovalDoneDateTime.HasValue
                                             select
                                             projectSheetQualityModuleItem.ProjectSheetId).Distinct().ToList();

            var projectSheetWithQaOfflineCompleted = (from projectSheetQualityModuleItem in _projectSheetQualityModuleRepository.TableAsNoTracking
                                                      join projectSheetQualityModuleDetailItem in _projectSheetQualityModuleDetailRepository.TableAsNoTracking
                                                      on projectSheetQualityModuleItem.Id equals projectSheetQualityModuleDetailItem.ProjectSheetQualityModuleId
                                                      where projectSheetQualityModuleItem.QualityModule.Name.Equals("Quality Module1") && projectSheetQualityModuleItem.ProjectSheetId.Equals(projectSheetId)
                                                      //projectSheetIds.Any(projectSheetId => projectSheetId == projectSheetQualityModuleItem.ProjectSheetId)

                                                       &&
                                                   projectSheetQualityModuleItem.FinalApprovalDoneDateTime.HasValue

                                                      select
                                                projectSheetQualityModuleItem.ProjectSheetId).Distinct().ToList();

            var zeroDefectProject = projectSheetWithQaOfflineCompleted.Except(projectSheetIdWithDefects);

            if (zeroDefectProject.Any())
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool ShowX(Guid ProjectSheetId)
        {
            var showXQuery = (from psqm in _projectSheetQualityModuleRepository.TableAsNoTracking
                              join radj in _projectSheetQualityModuleReturnToAdjust.TableAsNoTracking
                              on psqm.Id equals radj.ProjectSheetQualityModuleId
                              where psqm.ProjectSheetId.Equals(ProjectSheetId) &&
                              psqm.QualityModule.Name.Equals("Quality Module1") &&
                              radj.IsReturnedToAdjust == true && radj.IsSentBackToRecheck == false
                              select psqm.ProjectSheetId).Distinct().ToList();



            if (showXQuery.Any())
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public class ReturnToAdjustDTO
        {
            public Guid ProjectSheetId { get; set; }
            public int ReturnToAdjustCount { get; set; }
        }

        private List<ReturnToAdjustDTO> ReturnToAdjustCountSum(Guid projectSheetId)
        {

            var returnToAdjustCountQuery = (from psqm in _projectSheetQualityModuleRepository.TableAsNoTracking

                                            join rc in _projectSheetQualityModuleReturnToAdjustCount.TableAsNoTracking
                                            on psqm.Id equals rc.ProjectSheetQualityModuleId into repairCountsDetails
                                            from rcd in repairCountsDetails.DefaultIfEmpty()
                                            where psqm.QualityModule.Name.Equals("Quality Module1") && psqm.ProjectSheetId.Equals(projectSheetId)

                                            group new { psqm, rcd } by new { psqm.ProjectSheetId, rcd.ProjectSheetQualityModuleId, rcd.Count }
                                          into grp
                                            select new
                                            {
                                                projectSheetId = grp.FirstOrDefault().psqm.ProjectSheetId,
                                                projectSheetQualityModuleId = grp.FirstOrDefault().psqm.Id,
                                                returnToAdjustcount = grp.FirstOrDefault().rcd.Count ==null ? 0 : grp.FirstOrDefault().rcd.Count
                                            }).Distinct().ToList();

            var returnadjustCount = returnToAdjustCountQuery.GroupBy(x => x.projectSheetId).Select(x => new ReturnToAdjustDTO
            {
                ProjectSheetId = x.FirstOrDefault().projectSheetId,
                ReturnToAdjustCount = x.Sum(y => y.returnToAdjustcount),

            }).ToList();


            return returnadjustCount;

        }

        public ValidationDTO TriggerScan(Guid stationId, Guid projectSheetId, Guid userId)
        {
            //bool exist = false;
            var projectSheet = _projectSheetService.GetById(projectSheetId);
            var result = new ValidationDTO();
            result.Output = false;
            var query = _stationRepository.GetAllQueryable().Where(q => q.Id == stationId && q.IsActive).FirstOrDefault();
            var model = _projectSheetRepository.GetAllQueryable().Where(q => q.Id == projectSheetId && q.PlannedSetDate.HasValue && q.PlannedOfflineDate.HasValue).OrderByDescending(b => b.CreatedDate).FirstOrDefault();

            // Check 
            string processingStage = "";
            if (query != null)
            {
                result = this.UpdateProjectSheet(model.Id, query.ProcessingStage.Name, userId, query.Id);
                processingStage = query.ProcessingStage.Name;
                if (!result.Output)
                {
                    result.Message = "Query cannot be processed at the moment.";
                    return result;
                    //return Json(new { success = false, message = "Query cannot be processed at the moment." }, JsonRequestBehavior.AllowGet);
                }

                //call braoadcast here
                var broadCastData = this.PreparedDataForBroadCastingDailyProductionStatus(projectSheetId);
                result.Data = broadCastData.Data;

                this.BroadCastDailyProductionStatus(processingStage, result, projectSheet);
            }
            else
            {
                processingStage = "";
            }

            return result;
        }

        public ValidationDTO UndoTriggerScan(Guid stationId, Guid projectSheetId, Guid userId)
        {
            var result = TriggerScan(stationId, projectSheetId, userId);
            return result;
        }

        public string GetCurrentStation(Guid projectSheetId)
        {
            var projectSheet = _projectSheetService.GetById(projectSheetId);
            var currentStationId = projectSheet.CurrentStationId;
            var stationService = GetById((Guid)currentStationId);
            var processingStage = stationService.ProcessingStage.Name;
            return processingStage;
        }
        public ValidationDTO UpdateProjectSheet(Guid projectId, string processingStage, Guid userId, Guid stationId)
        {
            var result = new ValidationDTO();

            try
            {
                var model = _projectSheetRepository.GetAllQueryable().Where(q => q.Id == projectId).FirstOrDefault();
                if (processingStage == "Set Station")
                {
                    model.ActualSetDate = DateTime.Now;

                    // Unschedule project number from subschedule status.
                    _processSheetSubSchedulesService.UnScheduleFromSubSchedules(projectId, userId);

                    // Update ctwt SET status.
                    _processSheetCTWTSchedulesService.UpdateCTWTScheduleProcessingStage(projectId, userId, AppConstants.CTWTStageSet, false);

                    // Update Materials SET status.
                    _processSheetMaterialsService.UpdateMaterialsProcessingStage(projectId, userId, AppConstants.CTWTStageSet, false);
                }
                else if (processingStage == "Offline Station")
                {
                    model.ActualOfflineDate = DateTime.Now;

                    // Update subschedule status.
                    _processSheetCTWTSchedulesService.UnScheduleFromCTWTSchedules(projectId, userId);
                }
                else if (processingStage == "Completion Station")
                {
                    model.ProductionCompleteDate = DateTime.Now;
                }
                else if (processingStage == "Closed Station")
                {
                    // Unschedule project number from Material Status.
                    _processSheetMaterialsService.UnShcheduleFromMaterials(projectId, userId);

                    model.ProjectCloseDate = DateTime.Now;
                }

                model.CurrentStationId = stationId;
                model.CurrentStationDate = DateTime.Now;
                model.ModifiedDate = DateTime.Now;
                model.ModifiedBy = userId;

                _projectSheetRepository.Update(model);
                var objProjectSheetStationScanLog = new ProjectSheetStationScanLog();
                objProjectSheetStationScanLog.Id = Guid.NewGuid();
                objProjectSheetStationScanLog.ProjectSheetId = projectId;
                objProjectSheetStationScanLog.StationId = stationId;
                objProjectSheetStationScanLog.ScannedById = userId;
                objProjectSheetStationScanLog.ScannedDate = DateTime.Now;

                _projectSheetStationScanLogRepository.Insert(objProjectSheetStationScanLog);

                #region ProjectSheetStationScanlogSnapShot

                var allScanLog = _projectSheetStationScanLogRepository.GetAllQueryable().Where(x => x.ProjectSheetId == projectId).OrderByDescending(cs => cs.ScannedDate).ToList();
                // allScanLog.AddRange(_projectSheetStationScanLogRepository.TableLocal.ToList());
                var _allScanLog = _projectSheetStationScanLogRepository.TableLocal.ToList().OrderByDescending(cc => cc.ScannedDate);
                var _currentStageSequenceNumber = _processStageRepo.TableAsNoTracking.FirstOrDefault(y => y.Name == processingStage).SequenceNumber;
                var _isThisJumpedStation = _allScanLog.Where(x => x.Station.ProcessingStage.SequenceNumber > _currentStageSequenceNumber).Any();
                var _scanStatus = _scanStatusRepo.TableAsNoTracking.ToList();
                var _previousAndCurrentScannedStages = _allScanLog.Select(x => x.Station.ProcessingStage).Distinct();

                var lastStage = _processStageRepo.TableAsNoTracking.OrderByDescending(x => x.SequenceNumber).FirstOrDefault();
                var isLastStage = false;//use for broadcast
                //var _previousAndCurrentStages = _processStageRepo.TableAsNoTracking.Where(x => x.SequenceNumber <= _currentStageSequenceNumber).OrderByDescending(x => x.SequenceNumber).ToList();//Order by descendding so that first item is current station
                if (processingStage == lastStage.Name)//when scan station is at completion station the there are no issues in previous stations so all station status is resolved/Green
                {
                    isLastStage = true;
                    foreach (var item in _previousAndCurrentScannedStages)
                    {
                        this.InsertToProjectSheetStationScanSnapShot(item.Id, objProjectSheetStationScanLog.Id, _scanStatus.FirstOrDefault(x => x.Name == "Resolved").Id, item.SequenceNumber, userId);

                    }
                    //unschedule project when scanned at completed stage
                    var unscheduleProject = _projectSheetScheduleRepo.GetAllQueryable().FirstOrDefault(x => x.ProjectSheetId == projectId);
                    unscheduleProject.IsDisplayed = false;
                    unscheduleProject.ModifiedDate = DateTime.Now;
                    unscheduleProject.ModifiedBy = userId;
                    _projectSheetScheduleRepo.Update(unscheduleProject);
                }
                else if (_isThisJumpedStation)//jumped to previous station
                {
                    //If project reverts back to previous station then the destination station becomes orange and source station and station in between becomes red.
                    //var allStages = _processStageRepo.TableAsNoTracking.Where(x => x.Name != "Completion Station").OrderByDescending(x => x.SequenceNumber).ToList();//Order by descendding so that first item is current station
                    var allScannedStages = _previousAndCurrentScannedStages.Where(x => x.Name != lastStage.Name).OrderByDescending(x => x.SequenceNumber).ToList();//Order by descendding so that first item is current station
                    var currentStage = _processStageRepo.TableAsNoTracking.FirstOrDefault(x => x.Name == processingStage);
                    foreach (var item in allScannedStages)
                    {
                        var scanStatusId = Guid.Empty;
                        if (item.SequenceNumber > currentStage.SequenceNumber)//all station from source and in between station becomes RED(Problem)
                        {
                            scanStatusId = _scanStatus.FirstOrDefault(x => x.Name == "Problem").Id;
                        }
                        else if (item.SequenceNumber == currentStage.SequenceNumber)//Current Station(Destination) becomes ORANGE(InProcess)
                        {
                            var count = 0;
                            var isConsecutiveScan = this.IsConsecutiveScan(processingStage, _allScanLog.ToList(), out count);
                            if (!isConsecutiveScan)//since no consecutive scan color is orange
                            {
                                scanStatusId = _scanStatus.FirstOrDefault(x => x.Name == "InProcess").Id;
                            }
                            else
                            {
                                scanStatusId = ((count % 2) != 0) ? _scanStatus.FirstOrDefault(x => x.Name == "InProcess").Id : _scanStatus.FirstOrDefault(x => x.Name == "Problem").Id;
                            }
                        }
                        else //all Previouse station are resolves GREEN
                        {
                            scanStatusId = _scanStatus.FirstOrDefault(x => x.Name == "Resolved").Id;
                        }
                        this.InsertToProjectSheetStationScanSnapShot(item.Id, objProjectSheetStationScanLog.Id, scanStatusId, item.SequenceNumber, userId);
                    }
                }
                else
                {
                    /*bool isConsecutiveScan = false;
                    var count = 0;
                    //check if last scan is current station
                    foreach (var __ in _allScanLog.ToList())
                    {
                        if (__.Station.ProcessingStage.Name == processingStage) //check if last scanned station is current sation
                        {
                            //if (DbFunctions.TruncateTime(__.ScannedDate) == DbFunctions.TruncateTime(DateTime.Now))
                            //{
                            count++;
                            isConsecutiveScan = true;
                            //}
                        }
                        else
                        {
                            // isConsecutiveScan = false;
                            break;
                        }
                    }*/

                    if (_allScanLog.Count() == 0)
                    {
                        var scanStatusId = _scanStatus.FirstOrDefault(x => x.Name == "InProcess").Id;
                        var firstStage = _processStageRepo.TableAsNoTracking.OrderBy(x => x.SequenceNumber).FirstOrDefault();
                        this.InsertToProjectSheetStationScanSnapShot(firstStage.Id, objProjectSheetStationScanLog.Id, scanStatusId, firstStage.SequenceNumber, userId);
                    }
                    else
                    {
                        var count = 0;
                        var isConsecutiveScan = this.IsConsecutiveScan(processingStage, _allScanLog.ToList(), out count);
                        foreach (var item in _previousAndCurrentScannedStages)
                        {
                            var scanStatusId = Guid.Empty;
                            if (item.Name == processingStage)//check if it is current station or not
                            {
                                //check if oddScan or even scan
                                if (!isConsecutiveScan)//since no consecutive scan color is orange
                                {
                                    scanStatusId = _scanStatus.FirstOrDefault(x => x.Name == "InProcess").Id;
                                }
                                else
                                {
                                    scanStatusId = ((count % 2) != 0) ? _scanStatus.FirstOrDefault(x => x.Name == "InProcess").Id : _scanStatus.FirstOrDefault(x => x.Name == "Problem").Id;
                                }
                            }
                            else
                            {
                                scanStatusId = _scanStatus.FirstOrDefault(x => x.Name == "Resolved").Id;
                            }
                            this.InsertToProjectSheetStationScanSnapShot(item.Id, objProjectSheetStationScanLog.Id, scanStatusId, item.SequenceNumber, userId);
                        }
                    }
                }

                #endregion

                result.Output = _unitOfWork.Commit();

                //result.Message = "The process cannot be continued because of error.";
                return result;

            }
            catch (DbUpdateException ex)
            {
                result.Output = false;
                result.Message = ex.Message;
                return result;
            }
        }

        private bool IsConsecutiveScan(string processingStage, List<ProjectSheetStationScanLog> _allScanLog, out int count)
        {
            bool isConsecutiveScan = false;
            count = 0;
            foreach (var __ in _allScanLog)
            {
                if (__.Station.ProcessingStage.Name == processingStage) //check if last scanned station is current sation
                {
                    count++;
                    isConsecutiveScan = true;
                }
                else
                {
                    break;
                }
            }
            return isConsecutiveScan;
        }

        private bool IsThisProjectScheduled(Guid projectSheetId, bool isLastStage)
        {
            if (isLastStage)
            {
                return true;
            }
            //return _projectSheetScheduleRepo.TableAsNoTracking.Where(x => DbFunctions.TruncateTime(x.ScheduledDate) == DbFunctions.TruncateTime(DateTime.Now) && x.ProjectSheetId == projectSheetId && x.ProcessingStage.Name == processStageName).Any();
            return _projectSheetScheduleRepo.TableAsNoTracking.Where(x => x.ProjectSheetId == projectSheetId && x.IsDisplayed).Any();
        }

        private void InsertToProjectSheetStationScanSnapShot(Guid processingStageId, Guid projectSheetStationScanLogId, Guid scanStatus, int sequenceNumber, Guid userID)
        {
            var entity = new ProjectSheetStationScanSnapShot();
            entity.CreatedBy = userID;
            entity.CreatedDate = DateTime.Now;
            entity.Id = Guid.NewGuid();
            entity.ProcessingStageId = processingStageId;
            entity.ProjectSheetStationScanLogId = projectSheetStationScanLogId;
            entity.SequenceNumber = sequenceNumber;
            entity.ScanStatusId = scanStatus;

            _projectSheetStationScanSnapShotRepo.Insert(entity);
        }


        public Station GetById(Guid id)
        {
            return _stationRepository.Find(id);
        }
        public ValidationDTO Create(Station entity)
        {
            var result = new ValidationDTO();
            try
            {
                result = ValidateStation(entity);
                if (result.Output)
                {
                    var loggedInUser = _authenticationHelper.LoggedInUserID;
                    entity.Id = Guid.NewGuid();
                    entity.CreatedBy = loggedInUser;
                    entity.CreatedDate = DateTime.Now;
                    entity.ModifiedDate = DateTime.Now;
                    entity.ModifiedBy = loggedInUser;

                    _stationRepository.Insert(entity);

                    result.Output = _unitOfWork.Commit();
                    result.Message = "Station Successfully Created";
                }

                return result;
            }
            catch (Exception ex)
            {
                result.Output = false;
                result.Message = ex.Message;
                return result;
            }
        }
        public ValidationDTO Edit(Station entity)
        {
            var result = new ValidationDTO();
            try
            {
                result = ValidateStation(entity);
                if (result.Output)
                {
                    var model = _stationRepository.GetAllQueryable().Where(q => q.Id == entity.Id).FirstOrDefault();
                    model.ModifiedDate = DateTime.Now;
                    model.ModifiedBy = _authenticationHelper.LoggedInUserID;
                    model.Name = entity.Name;
                    model.Caption = entity.Caption;
                    model.IsActive = entity.IsActive;
                    model.BarCode = entity.BarCode;
                    model.ProcessingStageId = entity.ProcessingStageId;

                    _stationRepository.Update(model);

                    result.Output = _unitOfWork.Commit();
                    result.Message = "Station Successfully Updated";
                }

                return result;
            }
            catch (Exception ex)
            {
                result.Output = false;
                result.Message = ex.Message;
                return result;
            }
        }
        private ValidationDTO ValidateStation(Station entity)
        {
            var res = new ValidationDTO();
            if (string.IsNullOrEmpty(entity.Caption))
            {
                res.Output = false;
                res.Message = "Caption field is required";
                return res;
            }

            if (string.IsNullOrEmpty(entity.Name))
            {
                res.Output = false;
                res.Message = "Name field is required";
                return res;
            }

            if (_stationRepository.TableAsNoTracking.Where(q => q.Id != entity.Id && q.Name == entity.Name).Any())
            {
                res.Output = false;
                res.Message = "Name cannot be duplicate";
                return res;
            }

            if (string.IsNullOrEmpty(entity.BarCode))
            {
                res.Output = false;
                res.Message = "Barcode field is required";
                return res;
            }
            if (_stationRepository.TableAsNoTracking.Where(q => q.Id != entity.Id && q.BarCode == entity.BarCode).Any())
            {
                res.Output = false;
                res.Message = "Barcode cannot be duplicate";
                return res;
            }
            if (entity.ProcessingStageId == Guid.Empty)
            {
                res.Output = false;
                res.Message = "Processing stage is required";
                return res;
            }

            res.Output = true;
            return res;
        }
        public ValidationDTO Delete(Guid id)
        {
            var ok = new ValidationDTO();
            try
            {
                //var entity = _stationRepository.TableAsNoTracking;

                _stationRepository.Delete(id);
                ok.Output = _unitOfWork.Commit();
                return ok;
            }
            catch (DbUpdateException ex)
            {
                ok.Output = false;
                ok.Message = "Cannot delete this station because of dependencies.";
                return ok;
            }
            catch (Exception ex)
            {
                ok.Output = false;
                ok.Message = ex.Message;
                return ok;
            }
        }

        #endregion

        #region Scan-Validation

        public ValidationDTO CanProjectBeScanned_ForInspectionStation(string barcode, string barcodeNumber)
        {
            //QA Station(INSP Station) scan will not take if QA offline is not started

            var processingStageName = this._stationRepository.TableAsNoTracking
            .Where(x =>
                x.BarCode.Equals(barcode) && x.IsActive
            ).FirstOrDefault().ProcessingStage.Name;


            var projectSheet = this._projectSheetRepository.TableAsNoTracking.Where(q => q.BarcodeNumber == barcodeNumber && q.PlannedSetDate.HasValue && q.PlannedOfflineDate.HasValue).FirstOrDefault();

            var anyOfflineQualityInspectionFound = this._projectSheetQualityModuleRepository.TableAsNoTracking
                .Any(x => x.ProjectSheetId.Equals(projectSheet.Id) && x.QualityModule.Name.Equals("Quality Module1"));
            if (anyOfflineQualityInspectionFound == false)
            {
                return new ValidationDTO
                {
                    Message = "Scan Unsuccessful! QA Offline Inspection has to be started before the Project can be scanned in QA Station.",
                    Output = false
                };
            }

            return new ValidationDTO { Output = true };
        }

        public Tuple<bool, List<ValidationDTO>> CanProjectBeScanned_ForCompletionStation(string barcode, string barcodeNumber)
        {
            // QA Completion(Completion) scan will not take if either QA offline and/or QA final not started.
            var processingStageName = this._stationRepository.TableAsNoTracking.Where(x => x.BarCode.Equals(barcode) && x.IsActive).FirstOrDefault().ProcessingStage.Name;

            var result = new List<ValidationDTO>();

            var projectSheet = this._projectSheetRepository.TableAsNoTracking.Where(q => q.BarcodeNumber == barcodeNumber && q.PlannedSetDate.HasValue && q.PlannedOfflineDate.HasValue).FirstOrDefault();
            if (projectSheet == null)
            {
                result.Add(new ValidationDTO
                {
                    Message = "ProjectSheet not found.",
                    Output = false
                });

                // return invalid response
                return Tuple.Create(false, result);

            }

            var projectSheetQualityModules = this._projectSheetQualityModuleRepository.TableAsNoTracking
                .Where(x => x.ProjectSheetId.Equals(projectSheet.Id))
                .ToList();

            var projectSheetQualityModules_offline = projectSheetQualityModules.Where(x => x.QualityModule.Name.Equals("Quality Module1")).SingleOrDefault();


            if (projectSheetQualityModules_offline == null)
            {
                result.Add(new ValidationDTO
                {
                    // Message = "QA Offline and/or QA Final has not started for this Project.",
                    Message = "QA Offline Inspection has not been started.",
                    Output = false
                });

            }

            if (projectSheetQualityModules_offline == null || projectSheetQualityModules_offline.FinalApprovalDoneDateTime == null)
            {
                result.Add(new ValidationDTO
                {
                    // Message = "QA Offline and/or QA Final has not started for this Project.",
                    Message = "QA Offline Inspection has not been completed.",
                    Output = false
                });

            }


            var projectSheetQualityModules_final = projectSheetQualityModules.Where(x => x.QualityModule.Name.Equals("Quality Module2")).SingleOrDefault();

            if (projectSheetQualityModules_final == null)
            {
                result.Add(new ValidationDTO
                {
                    // Message = "QA Offline and/or QA Final has not started for this Project.",
                    Message = "QA Final Inspection has not been started.",
                    Output = false
                });

            }

            if (projectSheetQualityModules_final == null || projectSheetQualityModules_final.FinalApprovalDoneDateTime == null)
            {
                result.Add(new ValidationDTO
                {
                    // Message = "Quality Modules Inspection for QA final has not been completed. So scan cannot be completed.",
                    Message = "QA Final Inspection has not been completed.",
                    Output = false
                });
            }


            if (result.Count == 0)
            {
                // return its valid
                return Tuple.Create(true, result);
            }

            // return invalid response
            return Tuple.Create(false, result);
        }

        public Tuple<bool, List<ValidationDTO>> CanProjectBeScanned_ForClosedStation(string barcode, string barcodeNumber)
        {
            // QA closed(Closed) scan will not take if no QA completion scan
            var projectSheet = this._projectSheetRepository.TableAsNoTracking.Where(q => q.BarcodeNumber == barcodeNumber && q.PlannedSetDate.HasValue && q.PlannedOfflineDate.HasValue).FirstOrDefault();

            var result = new List<ValidationDTO>();


            if (projectSheet == null)
            {
                result.Add(new ValidationDTO
                {
                    Message = "ProjectSheet not found. So scan cannot be completed.",
                    Output = false
                });
                //return Tuple.Create(false, result);
            }
            else if (projectSheet.CurrentStationId.HasValue == false)
            {
                result.Add(new ValidationDTO
                {
                    Message = "This Project has not been scanned in any station. Please scan in Set Station.",
                    Output = false
                });
                result.Add(new ValidationDTO
                {
                    Message = "This Project has not been scanned in Completion Station.",
                    Output = false
                });
                //return Tuple.Create(false, result);
            }
            else if (projectSheet.CurrentStation.ProcessingStage.Name.ToLower().Equals(ProcessingStageConstants.COMPLETION_STATION.ToLower()) == false)
            {
                result.Add(new ValidationDTO
                {
                    Message = "This Project has not been scanned in Completion Station.",
                    Output = false
                });
            }
            //}

            if (result.Count == 0)
            {
                // return its valid
                return Tuple.Create(true, result);
            }

            // return invalid response
            return Tuple.Create(false, result);


        }

        public Tuple<bool, List<ValidationDTO>> CanProjectBeScanned_InspectionScan_ForCompletionStation(string barcode, string barcodeNumber)
        {
            // QA completion (Completion) scan will not take if no QA station scans

            var projectSheet = this._projectSheetRepository.TableAsNoTracking.Where(q => q.BarcodeNumber == barcodeNumber && q.PlannedSetDate.HasValue && q.PlannedOfflineDate.HasValue).FirstOrDefault();

            var result = new List<ValidationDTO>();

            if (projectSheet == null)
            {
                result.Add(new ValidationDTO
                {
                    Message = "ProjectSheet not found.",
                    Output = false
                });

                // return invalid response
                return Tuple.Create(false, result);
            }

            var projectSheetStationScanLog_QAStation = this._projectSheetStationScanLogRepository.TableAsNoTracking.Where(x => x.ProjectSheetId.Equals(projectSheet.Id) && x.Station.ProcessingStage.Name.ToLower().Equals(ProcessingStageConstants.QA_STATION.ToLower())).FirstOrDefault();


            if (projectSheetStationScanLog_QAStation == null)
            {
                result.Add(new ValidationDTO
                {
                    //Message = "Scan Unsuccessful! This Project has not been scanned in QA Station.",
                    Message = "The Project has not been scanned in QA Station.",
                    Output = false
                });

            }

            if (result.Count == 0)
            {
                // return its valid
                return Tuple.Create(true, result);
            }

            // return invalid response
            return Tuple.Create(false, result);
        }

        //Previous Logic
        public Tuple<bool, List<ValidationDTO>> CanProjectBeScanned_InspectionApproveScan(string barcode, string barcodeNumber)
        {

            var result = new List<ValidationDTO>();

            var projectSheet = this._projectSheetRepository.TableAsNoTracking.Where(q => q.BarcodeNumber == barcodeNumber && q.PlannedSetDate.HasValue && q.PlannedOfflineDate.HasValue).FirstOrDefault();

            var projectSheetQualityModules = this._projectSheetQualityModuleRepository.TableAsNoTracking
                .Where(x => x.ProjectSheetId.Equals(projectSheet.Id)).ToList();

            var anyQualityInspectionNotApproved = projectSheetQualityModules.Any(x => x.FinalApprovalDoneBy.HasValue == false);

            if (projectSheetQualityModules.Count == 0 || anyQualityInspectionNotApproved)
            {
                result.Add(new ValidationDTO
                {
                    Message = "Quality Modules Inspection has not been approved.",
                    Output = false
                });
            }

            if (result.Count == 0)
            {
                // return its valid
                return Tuple.Create(true, result);
            }

            // return invalid response
            return Tuple.Create(false, result);
        }



        public ValidationDTO PreparedDataForBroadCastingDailyProductionStatus(Guid projectSheetId)
        {
            //signalR
            var result = new ValidationDTO();
            try
            {
                var lastStage = _processStageRepo.TableAsNoTracking.OrderByDescending(x => x.SequenceNumber).FirstOrDefault();
                var model = _projectSheetRepository.GetAllQueryable().Where(q => q.Id == projectSheetId).FirstOrDefault();
                var station = this._stationRepository.TableAsNoTracking.FirstOrDefault(x => x.Id == model.CurrentStationId && x.IsActive);
                var processingStage = station.ProcessingStage.Name;

                var isLastStage = false;//use for broadcast
                                        //var _previousAndCurrentStages = _processStageRepo.TableAsNoTracking.Where(x => x.SequenceNumber <= _currentStageSequenceNumber).OrderByDescending(x => x.SequenceNumber).ToList();//Order by descendding so that first item is current station
                if (processingStage == lastStage.Name)//when scan station is at completion station the there are no issues in previous stations so all station status is resolved/Green
                {
                    isLastStage = true;
                }
                var c = (from x in _processStageRepo.TableAsNoTracking.Where(x => x.Id != lastStage.Id)
                         select new StationDTO()
                         {
                             name = x.Name,
                             status = "NoAction",
                             color = "",
                             orderNumber = x.SequenceNumber
                         });

                var _plannedSetGoals = new List<ProjectGoals>();
                var _plannedOfflineGoals = new List<ProjectGoals>();
                //var _plannedGoals = new List<ProjectGoals>();

                var returnToAdjustCountSum = ReturnToAdjustCountSum(projectSheetId);

                int sum = 0;
                if (returnToAdjustCountSum.Count == 0)
                {
                    sum = 0;
                }
                else
                {
                    sum = returnToAdjustCountSum.FirstOrDefault(x => x.ProjectSheetId == projectSheetId).ReturnToAdjustCount;
                }

                var isZeroDefectTruck = ZeroDefectProject(projectSheetId);

                var showX = ShowX(projectSheetId);

                var hasCheckAtFinal = (from projectSheetQualityModuleItem in _projectSheetQualityModuleRepository.TableAsNoTracking
                                           join projectSheetQualityModuleDetailItem in _projectSheetQualityModuleDetailRepository.TableAsNoTracking
                                           on projectSheetQualityModuleItem.Id equals projectSheetQualityModuleDetailItem.ProjectSheetQualityModuleId
                                           where projectSheetQualityModuleItem.QualityModule.Name.Equals("Quality Module1") &&
                                           projectSheetQualityModuleItem.ProjectSheetId == projectSheetId
                                           &&
                                           (
                                            (projectSheetQualityModuleDetailItem.IsVerified == null || projectSheetQualityModuleDetailItem.IsVerified.Value == false) &&
                                            projectSheetQualityModuleDetailItem.HadIssue.HasValue && projectSheetQualityModuleDetailItem.HadIssue.Value == true &&
                                           projectSheetQualityModuleDetailItem.MovedToCheckInAtFinal.HasValue && projectSheetQualityModuleDetailItem.MovedToCheckInAtFinal.Value == true)
                                           //&&
                                           //projectSheetQualityModuleItem.FinalApprovalDoneDateTime.HasValue
                                           select
                                           projectSheetQualityModuleItem.ProjectSheetId).Any();
                var objProjectSheetStationScanLog = this._projectSheetStationScanLogRepository.TableAsNoTracking.OrderByDescending(x => x.ScannedDate).FirstOrDefault(x => x.ProjectSheetId == projectSheetId);
                if (this.IsThisProjectScheduled(projectSheetId, isLastStage))
                {
                    var _obj = _projectSheetStationScanSnapShotRepo.TableAsNoTracking.Where(x => x.ProjectSheetStationScanLogId == objProjectSheetStationScanLog.Id).Select(st => new StationDTO()
                    {
                        name = st.ProcessingStage.Name,
                        status = st.ScanStatus.Name,
                        color = st.ScanStatus.ColorCode,
                        orderNumber = st.ProcessingStage.SequenceNumber
                    }).Concat(
                                       (from a in c
                                        where !(_projectSheetStationScanSnapShotRepo.TableAsNoTracking.Where(x => x.ProjectSheetStationScanLogId == objProjectSheetStationScanLog.Id).Select(st => st.ProcessingStage.Name))
                                         .Contains(a.name)
                                        select a)
                                   ).Where(y => y.name != "Closed Station").OrderBy(x => x.orderNumber);
                    var _goalsSet = new ProjectGoals()
                    {
                        name = objProjectSheetStationScanLog.ProjectSheet.TruckModel.TruckModelCategory.Name.ToLower(),
                        classLine = objProjectSheetStationScanLog.ProjectSheet.TruckModel.TruckModelCategory.Name.ToLower(),
                        model = objProjectSheetStationScanLog.ProjectSheet.TruckModel.Caption,
                        sequenceNumber = objProjectSheetStationScanLog.ProjectSheet.SequenceNumber,
                        plannedDate = (DateTime?)objProjectSheetStationScanLog.ProjectSheet.PlannedSetDate ?? null,
                        currentStation = objProjectSheetStationScanLog.Station.ProcessingStage.Name,
                        projectNumber = objProjectSheetStationScanLog.ProjectSheet.ProjectNumber,
                        isDisplayed = true,
                        actualSetDate = (DateTime?)model.ActualSetDate ?? null,
                        actualOfflineDate = (DateTime?)model.ActualOfflineDate ?? null,
                        zeroDefectTruck = isZeroDefectTruck,
                        showX = showX,
                        hasCheckAtFinal = hasCheckAtFinal,
                        //pss.ProjectSheetId,
                        returnToAdjustCount = sum,
                        stations = _obj
                    };

                    var _goalsOffline = new ProjectGoals()
                    {
                        name = objProjectSheetStationScanLog.ProjectSheet.TruckModel.TruckModelCategory.Name.ToLower(),
                        classLine = objProjectSheetStationScanLog.ProjectSheet.TruckModel.TruckModelCategory.Name.ToLower(),
                        model = objProjectSheetStationScanLog.ProjectSheet.TruckModel.Caption,
                        sequenceNumber = objProjectSheetStationScanLog.ProjectSheet.SequenceNumber,
                        plannedDate = (DateTime?)objProjectSheetStationScanLog.ProjectSheet.PlannedOfflineDate ?? null,
                        currentStation = objProjectSheetStationScanLog.Station.ProcessingStage.Name,
                        projectNumber = objProjectSheetStationScanLog.ProjectSheet.ProjectNumber,
                        isDisplayed = true,
                        actualSetDate = (DateTime?)model.ActualSetDate ?? null,
                        actualOfflineDate = (DateTime?)model.ActualOfflineDate ?? null,
                        zeroDefectTruck = isZeroDefectTruck,
                        showX = showX,
                        hasCheckAtFinal = hasCheckAtFinal,
                        returnToAdjustCount = sum,
                        //pss.ProjectSheetId,
                        stations = _obj
                    };


                    //if (this.IsThisProjectScheduled(objProjectSheetStationScanLog.ProjectSheetId))
                    //{
                    _plannedSetGoals.Add(_goalsSet);
                    //}
                    //if (this.IsThisProjectScheduled(objProjectSheetStationScanLog.ProjectSheetId))
                    //{
                    _plannedOfflineGoals.Add(_goalsOffline);
                    //_plannedGoals.Add(_goals);

                    //}
                }
                ProjectGoalsDTO _dto = new ProjectGoalsDTO()
                {
                    plannedSetGoals = _plannedSetGoals,
                    plannedOfflineGoals = _plannedOfflineGoals,
                    //plannedGoals=_plannedGoals
                };

                result.Message = "Station Successfully Updated";
                result.Data = JsonConvert.SerializeObject(_dto);

                return result;
            }
            catch (Exception ex)
            {
                result.Output = false;
                result.Message = ex.Message;
                return result;
            }
        }

        public void BroadCastDailyProductionStatus(string processingStage, ValidationDTO result, ProjectSheet projectSheet)
        {
            var goals = JsonConvert.DeserializeObject<ProjectGoalsDTO>(result.Data);
            var plannedSetGoals = goals.plannedSetGoals;
            var plannedOfflineGoals = goals.plannedOfflineGoals;
            //var monthlySetGoals = _projectSheetService.GetMonthlySetGoals();
            var monthlyOfflineGoals = _projectSheetService.GetMonthlyOfflineGoals();
            _iMessageNotification.BroadcastStationChangeEvent(plannedSetGoals, plannedOfflineGoals, monthlyOfflineGoals);

            if (processingStage == "Set Station")
            {
                // Broadcast remove from subschedule
                string[] pNum = projectSheet.ProjectNumber.Split('-');
                if (pNum.Length == 2)
                {
                    _iMessageNotification.BroadcastRemoveSubScheduleEvent(pNum[1].Trim());
                }

                // Broadcast CTWT SET Stage change event
                var ctwtScheduleList = _processSheetCTWTScheduleService.GetCTWTSchedules();
                _iMessageNotification.BroadcastCTWTSchedulePicklistChangeEvent(ctwtScheduleList);

                // Broadcast Materials SET Stage change event
                var materialsList = _processSheetMaterialsService.GetMaterials();
                _iMessageNotification.BroadcastMaterialsChangeEvent(materialsList);
            }
            else if (processingStage == "Offline Station")
            {
                // Broadcast remove from CTWT Schedule
                string[] pNum = projectSheet.ProjectNumber.Split('-');
                if (pNum.Length == 2)
                {
                    _iMessageNotification.BroadcastRemoveCTWTScheduleEvent(pNum[1].Trim());
                }
            }
            else if(processingStage == "Completion Station")
            {
                string[] pNum = projectSheet.ProjectNumber.Split('-');
                if (pNum.Length == 2)
                {
                    _iMessageNotification.BroadcastRemoveCTWTScheduleEvent(pNum[1].Trim());
                }
            }
            else if (processingStage == "Closed Station")
            {
                // Broadcast remove from Materials Status
                string[] pNum = projectSheet.ProjectNumber.Split('-');
                if (pNum.Length == 2)
                {
                    _iMessageNotification.BroadcastRemoveMaterialsEvent(pNum[1].Trim());
                }
            }
        }

        #endregion
    }
}
