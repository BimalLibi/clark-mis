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
using Service.Pattern.Utilities;

namespace Service.Pattern.Service
{
    public class TruckFamilyQuestionManagementService : ITruckFamilyQuestionManagementService
    {
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;

        private readonly IQualityModuleRepository _qualityModuleRepository;
        private readonly ITruckFamilyQuestionManagementRepository _truckFamilyQuestionManagementRepository;
        private readonly ITruckFamilyQuestionSetManagementRepository _truckFamilyQuestionSetManagementRepository;
        private readonly IProjectSheetRepository _projectSheetRepository;
        private readonly IApplicationUserRepository _applicationUserRepository;
        private readonly IProjectSheetStationScanLogRepository _projectSheetStationScanLogRepository;
        private readonly IProjectSheetStationScanSnapShotRepository _projectSheetStationScanSnapShotRepo;
        private readonly IScanStatusRepository _scanStatusRepo;
        private readonly IProcessingStageRepository _processStageRepo;
        private readonly IProjectSheetScheduleRepository _projectSheetScheduleRepo;
        private readonly IQAQuestionCategoryRepository _qaQuestionCategoryRepository;
        private readonly IQAQuestionSeverityRepository _qaQuestionSeverityRepository;
        private readonly IQuestionTypeRepository _questionTypeRepository;
        private readonly ITruckFamilyQualityModuleQuestionRangeRepository _truckFamilyQualityModuleQuestionRangeRepository;
        private readonly IProjectSheetQualityModuleDetailRepository _projectSheetQualityModuleDetailRepository;
        private readonly IProjectSheetQualityModuleRepository _projectSheetQualityModuleRepository;
        private readonly IProjectSheetQualityModuleDetailPickListRepository _projectSheetQualityModuleDetailPickListRepository;
        private readonly IQAIssueImagesRepository _qaIssueImagesRepository;


        public TruckFamilyQuestionManagementService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IQualityModuleRepository qualityModuleRepository,
            ITruckFamilyQuestionManagementRepository truckFamilyQuestionManagementRepository,
            ITruckFamilyQuestionSetManagementRepository truckFamilyQuestionSetManagementRepository,
            IProjectSheetRepository projectSheetRepository,
            IApplicationUserRepository applicationUserRepository,
            IProjectSheetStationScanLogRepository projectSheetStationScanLogRepository,
            IProjectSheetStationScanSnapShotRepository projectSheetStationScanSnapShotRepo,
            IScanStatusRepository scanStatusRepo,
            IProcessingStageRepository processStageRepo,
            IProjectSheetScheduleRepository projectSheetScheduleRepo,
            IQAQuestionCategoryRepository qaQuestionCategoryRepository,
            IQAQuestionSeverityRepository qaQuestionSeverityRepository,
            IQuestionTypeRepository questionTypeRepository,
            ITruckFamilyQualityModuleQuestionRangeRepository truckFamilyQualityModuleQuestionRangeRepository,
            IProjectSheetQualityModuleDetailRepository projectSheetQualityModuleDetailRepository,
            IProjectSheetQualityModuleRepository projectSheetQualityModuleRepository,
            IProjectSheetQualityModuleDetailPickListRepository projectSheetQualityModuleDetailPickListRepository,
            IQAIssueImagesRepository qaIssueImagesRepository
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;

            _qualityModuleRepository = qualityModuleRepository;
            _truckFamilyQuestionManagementRepository = truckFamilyQuestionManagementRepository;
            _truckFamilyQuestionSetManagementRepository = truckFamilyQuestionSetManagementRepository;
            _projectSheetRepository = projectSheetRepository;
            _applicationUserRepository = applicationUserRepository;
            _projectSheetStationScanLogRepository = projectSheetStationScanLogRepository;
            this._projectSheetStationScanSnapShotRepo = projectSheetStationScanSnapShotRepo;
            this._scanStatusRepo = scanStatusRepo;
            this._processStageRepo = processStageRepo;
            this._projectSheetScheduleRepo = projectSheetScheduleRepo;
            this._qaQuestionCategoryRepository = qaQuestionCategoryRepository;
            this._qaQuestionSeverityRepository = qaQuestionSeverityRepository;
            this._questionTypeRepository = questionTypeRepository;
            _truckFamilyQualityModuleQuestionRangeRepository = truckFamilyQualityModuleQuestionRangeRepository;
            this._projectSheetQualityModuleDetailRepository = projectSheetQualityModuleDetailRepository;
            this._projectSheetQualityModuleRepository = projectSheetQualityModuleRepository;
            this._projectSheetQualityModuleDetailPickListRepository = projectSheetQualityModuleDetailPickListRepository;
            this._qaIssueImagesRepository = qaIssueImagesRepository;
        }

        #endregion

        #region 

        public IQueryable<QAQuestionCategory> GetAllQAQuestionCategory()
        {
            return _qaQuestionCategoryRepository.TableAsNoTracking;
        }

        public IQueryable<QuestionType> GetAllQuestionType()
        {
            return _questionTypeRepository.TableAsNoTracking;
        }

        public IQueryable<QAQuestionSeverity> GetAllQAQuestionSeverity()
        {
            return _qaQuestionSeverityRepository.TableAsNoTracking;
        }
        public IQueryable<TruckFamilyQualityModuleQuestion> GetAllQuestion()
        {
            return _truckFamilyQuestionManagementRepository.TableAsNoTracking;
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
                }
                else if (processingStage == "Offline Station")
                {
                    model.ActualOfflineDate = DateTime.Now;
                }
                else if (processingStage == "Completion Station")
                {
                    model.ProductionCompleteDate = DateTime.Now;
                }
                else if (processingStage == "Closed Station")
                {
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
                if (!result.Output)
                {
                    result.Message = "The process cannot be continued because of error.";
                    return result;
                }

                //signalR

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

                if (this.IsThisProjectScheduled(objProjectSheetStationScanLog.ProjectSheetId, isLastStage))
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
                        //pss.ProjectSheetId,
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

        public ValidationDTO EditReorder(QAQuestionListDTO entity, Guid questionSetId, bool continueWithAnotherOperation = false)
        {
            var result = new ValidationDTO();
            try
            {
                var questions = entity.Items.Select(x => x.QuestionId).ToList();
                int count = 1;
                foreach (var question in questions)
                {
                    var model = _truckFamilyQuestionManagementRepository.GetAllQueryable().Where(q => q.Id == question).FirstOrDefault();
                    model.SequenceNumber = count;
                    _truckFamilyQuestionManagementRepository.Update(model);
                    count++;
                }

                if (!continueWithAnotherOperation)
                {
                    _unitOfWork.Commit();
                }

                result.Output = true;
                result.Message = "Reordering of Question Successfully Updated";
                return result;

            }
            catch (Exception ex)
            {
                result.Output = false;
                result.Message = ex.Message;
                return result;
            }
        }

        public List<QAModuleDTO> GetFamilyModule(Guid Id)
        {
            var familyModule = (from questionSet in _truckFamilyQuestionSetManagementRepository.GetAllQueryable()
                                join qualityModule in _qualityModuleRepository.GetAllQueryable()
                                on questionSet.QualityModuleId equals qualityModule.Id
                                where questionSet.Id == Id
                                select new QAModuleDTO
                                {
                                    TruckFamily = questionSet.TruckFamily,
                                    ModuleName = qualityModule.Caption
                                }).ToList();

            return familyModule;
        }

        public TruckFamilyQualityModuleQuestion GetById(Guid id)
        {
            return _truckFamilyQuestionManagementRepository.TableAsNoTracking.Where(x => x.Id == id).FirstOrDefault();
        }

        public ValidationDTO Create(QuestionDTO entity, bool continueWithAnotherOperation = false)
        {
            var result = new ValidationDTO();
            var truckModelRanges = new List<TruckModelQuestionRangeDTO>();

            try
            {

                result = ValidateQualityModuleQuestion(entity);
                TruckFamilyQualityModuleQuestion tfQuestion = new TruckFamilyQualityModuleQuestion();

                if (result.Output)
                {

                    var allData = _truckFamilyQuestionManagementRepository.GetAllQueryable().
                        Where(c => c.TruckFamilyQualityModuleQuestionSetId == entity.TruckFamilyQualityModuleQuestionSetId)
                        .Select(s => s.SequenceNumber);
                    var maxSequenceNo = allData.Any() ? allData.Max() : 0;
                    var loggedInUser = _authenticationHelper.LoggedInUserID;

                    tfQuestion.Id = Guid.NewGuid();
                    tfQuestion.SequenceNumber = maxSequenceNo + 1;
                    tfQuestion.CreatedBy = loggedInUser;
                    tfQuestion.CreatedDate = DateTime.Now;
                    tfQuestion.ModifiedDate = DateTime.Now;
                    tfQuestion.ModifiedBy = loggedInUser;
                    tfQuestion.TruckFamilyQualityModuleQuestionSetId = entity.TruckFamilyQualityModuleQuestionSetId;
                    tfQuestion.Question = entity.Question;
                    tfQuestion.QuestionTypeId = entity.QuestionTypeId;
                    tfQuestion.CategoryId = entity.CategoryId;
                    tfQuestion.SeverityId = entity.SeverityId;
                    tfQuestion.AllowCheckInAtFinal = entity.AllowCheckInAtFinal;
                    if (entity.PicklistTypeId != new Guid("00000000-0000-0000-0000-000000000000"))
                    {
                        tfQuestion.PicklistTypeId = entity.PicklistTypeId;
                    }
                    else
                    {
                        tfQuestion.PicklistTypeId = null;
                    }

                    tfQuestion.IsActive = entity.QuestionIsActive;
                    tfQuestion.IsRangePerModel = entity.IsRangePerModel;

                    if (tfQuestion.IsRangePerModel.HasValue)
                    {
                        if (entity.QuestionRanges == null)
                        {
                            TruckFamilyQualityModuleQuestionRange tfQuestionRange = new TruckFamilyQualityModuleQuestionRange();
                            tfQuestionRange.Id = Guid.NewGuid();
                            tfQuestionRange.TruckFamilyQualityModuleQuestionId = tfQuestion.Id;
                            tfQuestionRange.LowerLimit = entity.LowerLimit;
                            tfQuestionRange.UpperLimit = entity.UpperLimit;
                            tfQuestionRange.IsActive = true;
                            tfQuestionRange.CreatedBy = loggedInUser;
                            tfQuestionRange.CreatedDate = DateTime.Now;
                            tfQuestionRange.ModifiedDate = DateTime.Now;
                            tfQuestionRange.ModifiedBy = loggedInUser;

                            truckModelRanges.Add(new TruckModelQuestionRangeDTO
                            {
                                TruckFamilyQualiytModuleQuestionRangeId = tfQuestionRange.Id,
                                TruckModelId = Guid.Empty
                            });
                            _truckFamilyQualityModuleQuestionRangeRepository.Insert(tfQuestionRange);
                        }
                        else
                        {
                            foreach (var item in entity.QuestionRanges)
                            {
                                TruckFamilyQualityModuleQuestionRange tfQuestionRange = new TruckFamilyQualityModuleQuestionRange();
                                tfQuestionRange.Id = Guid.NewGuid();
                                tfQuestionRange.TruckFamilyQualityModuleQuestionId = tfQuestion.Id;
                                tfQuestionRange.LowerLimit = item.LowerLimit;
                                tfQuestionRange.UpperLimit = item.UpperLimit;
                                tfQuestionRange.IsActive = true;
                                tfQuestionRange.CreatedBy = loggedInUser;
                                tfQuestionRange.CreatedDate = DateTime.Now;
                                tfQuestionRange.ModifiedDate = DateTime.Now;
                                tfQuestionRange.ModifiedBy = loggedInUser;
                                tfQuestionRange.TruckModelId = item.TruckModelId;

                                truckModelRanges.Add(new TruckModelQuestionRangeDTO
                                {
                                    TruckFamilyQualiytModuleQuestionRangeId = tfQuestionRange.Id,
                                    TruckModelId = tfQuestionRange.TruckModelId.Value
                                });

                                _truckFamilyQualityModuleQuestionRangeRepository.Insert(tfQuestionRange);
                            }
                        }
                    }

                    tfQuestion.InspectionProcess = entity.InspectionProcess;

                    _truckFamilyQuestionManagementRepository.Insert(tfQuestion);

                    //result.Output = _unitOfWork.Commit();

                    if (!continueWithAnotherOperation)
                    {
                        this._unitOfWork.Commit();
                    }

                    result.Output = true;
                    result.DataId = tfQuestion.Id;
                    result.AdditionalMessage = "Create Mode";
                    result.TruckModelQuestionRanges = truckModelRanges;
                    result.SequenceNumber = tfQuestion.SequenceNumber;
                    result.Message = "Truck Family Quality Module Question Successfully Created.";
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


        public ValidationDTO CreateRangeForAllModel(QuestionDTO entity, bool continueWithAnotherOperation = false)
        {
            var result = new ValidationDTO();

            try
            {

                result = ValidateQualityModuleQuestion(entity, true);
                TruckFamilyQualityModuleQuestionRange tfQuestion = new TruckFamilyQualityModuleQuestionRange();

                if (result.Output)
                {
                    var allData = _truckFamilyQualityModuleQuestionRangeRepository.GetAllQueryable().
                        Where(c => c.TruckFamilyQualityModuleQuestionId == entity.Id);
                    foreach (var item in allData)
                    {
                        item.IsActive = false;
                        _truckFamilyQualityModuleQuestionRangeRepository.Update(item);
                    }

                    var loggedInUser = _authenticationHelper.LoggedInUserID;
                    tfQuestion.Id = Guid.NewGuid();
                    tfQuestion.CreatedBy = loggedInUser;
                    tfQuestion.CreatedDate = DateTime.Now;
                    tfQuestion.ModifiedDate = DateTime.Now;
                    tfQuestion.ModifiedBy = loggedInUser;

                    tfQuestion.TruckFamilyQualityModuleQuestionId = entity.Id;
                    tfQuestion.UpperLimit = entity.UpperLimit;
                    tfQuestion.LowerLimit = entity.LowerLimit;
                    tfQuestion.IsActive = true;


                    _truckFamilyQualityModuleQuestionRangeRepository.Insert(tfQuestion);

                    if (!continueWithAnotherOperation)
                    {
                        _unitOfWork.Commit();
                    }

                    result.Output = true;

                    result.TruckModelQuestionRanges = new List<TruckModelQuestionRangeDTO>();
                    var truckModelQuestionRange = new TruckModelQuestionRangeDTO();
                    truckModelQuestionRange.TruckFamilyQualiytModuleQuestionRangeId = tfQuestion.Id;
                    truckModelQuestionRange.TruckModelId = (Guid?)null;


                    result.TruckModelQuestionRanges.Add(truckModelQuestionRange);

                    //result.TruckModelQuestionRanges.Add(new TruckModelQuestionRangeDTO {
                    //    TruckFamilyQualiytModuleQuestionRangeId = tfQuestion.Id,
                    //    TruckModelId = (Guid?) null
                    //});
                    result.Message = "Question Range Successfully Added.";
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

        public ValidationDTO CreateRangePerModel(QuestionDTO entity, bool continueWithAnotherOperation = false)
        {
            var result = new ValidationDTO();

            try
            {
                result = ValidateQualityModuleQuestion(entity, true);
                TruckFamilyQualityModuleQuestionRange tfQuestion = new TruckFamilyQualityModuleQuestionRange();

                var truckModelRanges = new List<TruckModelQuestionRangeDTO>();

                if (result.Output)
                {
                    var allData = _truckFamilyQualityModuleQuestionRangeRepository.GetAllQueryable().
                        Where(c => c.TruckFamilyQualityModuleQuestionId == entity.Id && c.TruckModelId == entity.TruckModelId);
                    foreach (var item in allData)
                    {
                        item.IsActive = false;
                        _truckFamilyQualityModuleQuestionRangeRepository.Update(item);
                    }

                    var loggedInUser = _authenticationHelper.LoggedInUserID;
                    tfQuestion.Id = Guid.NewGuid();
                    tfQuestion.CreatedBy = loggedInUser;
                    tfQuestion.CreatedDate = DateTime.Now;
                    tfQuestion.ModifiedDate = DateTime.Now;
                    tfQuestion.ModifiedBy = loggedInUser;

                    tfQuestion.TruckFamilyQualityModuleQuestionId = entity.Id;
                    tfQuestion.TruckModelId = entity.TruckModelId;
                    tfQuestion.UpperLimit = entity.UpperLimit;
                    tfQuestion.LowerLimit = entity.LowerLimit;
                    tfQuestion.IsActive = true;


                    _truckFamilyQualityModuleQuestionRangeRepository.Insert(tfQuestion);

                    if (!continueWithAnotherOperation)
                    {
                        _unitOfWork.Commit();
                    }

                    //result.Output = _unitOfWork.Commit();
                    result.Output = true;
                    truckModelRanges.Add(new TruckModelQuestionRangeDTO
                    {
                        TruckFamilyQualiytModuleQuestionRangeId = tfQuestion.Id,
                        TruckModelId = tfQuestion.TruckModelId.Value
                    });
                    result.TruckModelQuestionRanges = truckModelRanges;
                    result.Message = "Question Range Successfully Added.";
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


        public ValidationDTO Edit(QuestionDTO entity)
        {
            var result = new ValidationDTO();
            try
            {
                result = ValidateQualityModuleQuestion(entity);
                if (result.Output)
                {
                    var model = _truckFamilyQuestionManagementRepository.GetAllQueryable().Where(q => q.Id == entity.Id).FirstOrDefault();
                    model.ModifiedDate = DateTime.Now;
                    model.ModifiedBy = _authenticationHelper.LoggedInUserID;
                    model.Question = entity.Question;
                    model.PicklistTypeId = (entity.PicklistTypeId == Guid.Empty || entity.PicklistTypeId == null) ? model.PicklistTypeId : entity.PicklistTypeId;
                    model.CategoryId = entity.CategoryId == Guid.Empty ? model.CategoryId : entity.CategoryId;
                    model.SeverityId = entity.SeverityId == Guid.Empty ? model.SeverityId : entity.SeverityId; ;
                    model.InspectionProcess = entity.InspectionProcess;                   

                    _truckFamilyQuestionManagementRepository.Update(model);
                    result.Output = _unitOfWork.Commit();
                    result.DataId = entity.Id;
                    result.Message = "QA Question Successfully Updated";
                    result.AdditionalMessage = "Edit Mode";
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


        private ValidationDTO ValidateQualityModuleQuestion(QuestionDTO entity, bool validateRangeOnly = false)
        {
            var res = new ValidationDTO();
            if (!validateRangeOnly && string.IsNullOrEmpty(entity.Question))
            {
                res.Output = false;
                res.Message = "Question field is required";
                return res;
            }

            //Check the duplicate condition..
            if (!validateRangeOnly && _truckFamilyQuestionManagementRepository.TableAsNoTracking.Where(q => q.Id != entity.Id
                && q.Question == entity.Question
                && q.TruckFamilyQualityModuleQuestionSetId == entity.TruckFamilyQualityModuleQuestionSetId).Any())
            {
                res.Output = false;
                res.Message = "Name cannot be duplicate";
                return res;
            }

            if (entity.LowerLimit > entity.UpperLimit)
            {
                res.Output = false;
                res.Message = "Lower limit should always be less than Upper limit.";
                return res;
            }

            isRangeObjectNull rangeObj = new isRangeObjectNull();
            if (entity.QuestionRanges == null)
            {
                rangeObj.isObjNull = true;
            }
            else
            {
                rangeObj.isObjNull = false;
            }
            if (rangeObj.isObjNull == false)
            {
                foreach (var item in entity.QuestionRanges)
                {
                    if (Convert.ToInt32(item.LowerLimit) > Convert.ToInt32(item.UpperLimit))
                    {
                        res.Message = "Lower limit should always be less than Upper limit.";
                        return res;
                    }
                }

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

                var truckFamilyQualityModuleQuestionRanges = this._truckFamilyQualityModuleQuestionRangeRepository.GetAllQueryable().Where(c => c.TruckFamilyQualityModuleQuestionId == id).ToList();

                foreach (var truckFamilyQualityModuleQuestionRange in truckFamilyQualityModuleQuestionRanges)
                {
                    this._truckFamilyQualityModuleQuestionRangeRepository.Delete(truckFamilyQualityModuleQuestionRange);
                }

                this._truckFamilyQuestionManagementRepository.Delete(id);
                ok.Output = _unitOfWork.Commit();
                ok.Message = "Question deleted successfully.";
                return ok;
            }
            catch (DbUpdateException ex)
            {
                ok.Output = false;
                ok.Message = "Cannot delete this question because of dependencies.";
                return ok;
            }
            catch (Exception ex)
            {
                ok.Output = false;
                ok.Message = ex.Message;
                return ok;
            }
        }

        public ValidationDTO ChangeQuestionStatus(Guid truckFamilyQualityModuleQuestionId, bool continueWithAnotherOperation = false)
        {
            var ok = new ValidationDTO();
            try
            {
                var truckFamilyQuestionManagement = this._truckFamilyQuestionManagementRepository.GetAllQueryable().Where(c => c.Id == truckFamilyQualityModuleQuestionId).First();
                truckFamilyQuestionManagement.IsActive = !truckFamilyQuestionManagement.IsActive;
                truckFamilyQuestionManagement.ModifiedDate = DateTime.Now;
                truckFamilyQuestionManagement.ModifiedBy = this._authenticationHelper.LoggedInUserID;

                this._truckFamilyQuestionManagementRepository.Update(truckFamilyQuestionManagement);
                if (!continueWithAnotherOperation)
                {
                    this._unitOfWork.Commit();
                }
                ok.Output = true;
                ok.SequenceNumber = truckFamilyQuestionManagement.SequenceNumber;
                ok.Message = "Question status changed successfully.";
                return ok;
            }
            catch (DbUpdateException ex)
            {
                Log.Error(ex.Message, ex);
                ok.Output = false;
                ok.Message = "Cannot modify this question because of error.";
                return ok;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                ok.Output = false;
                ok.Message = ex.Message;
                return ok;
            }

        }

        public ValidationDTO ChangeQuestionValidationTypeStatus(Guid truckFamilyQualityModuleQuestionId, bool continueWithAnotherOperation = false)
        {
            var ok = new ValidationDTO();
            try
            {
                var truckFamilyQuestionManagement = this._truckFamilyQuestionManagementRepository.GetAllQueryable().Where(c => c.Id == truckFamilyQualityModuleQuestionId).First();
                //truckFamilyQuestionManagement.IsActive = !truckFamilyQuestionManagement.IsActive;
                truckFamilyQuestionManagement.AllowCheckInAtFinal = !truckFamilyQuestionManagement.AllowCheckInAtFinal;
                truckFamilyQuestionManagement.ModifiedDate = DateTime.Now;
                truckFamilyQuestionManagement.ModifiedBy = this._authenticationHelper.LoggedInUserID;

                this._truckFamilyQuestionManagementRepository.Update(truckFamilyQuestionManagement);
                if (!continueWithAnotherOperation)
                {
                    this._unitOfWork.Commit();
                }
                ok.Output = true;
                ok.SequenceNumber = truckFamilyQuestionManagement.SequenceNumber;
                ok.Message = "Question status changed for validation type successfully.";
                return ok;
            }
            catch (DbUpdateException ex)
            {
                Log.Error(ex.Message, ex);
                ok.Output = false;
                ok.Message = "Cannot modify this question because of error.";
                return ok;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                ok.Output = false;
                ok.Message = ex.Message;
                return ok;
            }

        }

        public ValidationDTO ApplyCurrentQuestionSetToProjects(
            List<Guid> truckFamilyQualityModuleQuestionIds,
            List<Guid> projectIds,
            string operation,
            List<TruckModelQuestionRangeDTO> truckModelQuestionRanges,
            Guid? truckFamilyQualityModuleQuestionSetId,
            int sequenceNumber = 0
        )
        {
            var ok = new ValidationDTO();
            //ProjectSheetQualityModuleDetail projectSheetQualityModuleDetail = new ProjectSheetQualityModuleDetail();
            try
            {
                // Delete or Reorder the Items in ProjectSheetQualityModuleDetail
                switch (operation)
                {
                    case "CHANGE_VALIDATION_STATUS":
                        this.UpdateQuestionvalidationTypeStatus(truckFamilyQualityModuleQuestionIds, projectIds);
                        break;

                    case "CHANGE_STATUS":
                        this.UpdateQuestionStatus(truckFamilyQualityModuleQuestionIds, projectIds);

                        break;

                    case "CHANGE_SEQUENCE":
                        this.UpdateProjectSheetQualityModuleDetailSequence(truckFamilyQualityModuleQuestionIds, projectIds);
                        break;

                    case "CHANGE_RANGE_FOR_ALL_MODEL":
                        this.UpdateProjectDetailQualityModuleQuestionRange(truckFamilyQualityModuleQuestionIds, projectIds, truckModelQuestionRanges);
                        break;

                    case "CHANGE_RANGE_PER_MODEL":
                        this.UpdateProjectDetailQualityModuleQuestionRange(truckFamilyQualityModuleQuestionIds, projectIds, truckModelQuestionRanges);
                        break;

                    case "ADD_NEW_QUESTION":
                        this.SaveNewProjectSheetQualityModuleDetail(truckFamilyQualityModuleQuestionIds, projectIds, truckFamilyQualityModuleQuestionSetId, sequenceNumber, truckModelQuestionRanges);
                        break;

                }

                this._unitOfWork.Commit();

                ok.Output = true;
                ok.Message = "Current question set applied successfully.";
                return ok;
            }
            catch (DbUpdateException ex)
            {
                Log.Error(ex.Message, ex);
                ok.Output = false;
                ok.Message = "Cannot apply question set because of error.";
                return ok;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                ok.Output = false;
                ok.Message = ex.Message;
                return ok;
            }
        }

        private void SaveNewProjectSheetQualityModuleDetail(
            List<Guid> truckFamilyQualityModuleQuestionIds,
            List<Guid> projectIds,
            Guid? truckFamilyQualityModuleQuestionSetId,
            int sequenceNumber = 0,
            List<TruckModelQuestionRangeDTO> truckModelQuestionRanges = null
        )
        {
            // One TruckFamilyQualityModuleQuesion is added at a time
            var truckFamilyQualityModuleQuestionId = truckFamilyQualityModuleQuestionIds[0];
            var question = this._truckFamilyQuestionManagementRepository.Find(truckFamilyQualityModuleQuestionId);
            foreach (var projectSheetId in projectIds)
            {
                var truckModelId = this._projectSheetRepository.TableAsNoTracking.Where(x => x.Id.Equals(projectSheetId)).FirstOrDefault().TruckModelId;

                //var qualityModuleId = this._truckFamilyQuestionSetManagementRepository.GetAllQueryable()
                //    .Where(x => x.Id.Equals(truckFamilyQualityModuleQuestionSetId.Value))
                //    .FirstOrDefault()
                //    .QualityModuleId;

                var qualityModuleId = this._truckFamilyQuestionSetManagementRepository.GetAllQueryable()
                    .Where(x => x.Id.Equals(question.TruckFamilyQualityModuleQuestionSetId))
                    .FirstOrDefault()
                    .QualityModuleId;

                var projectSheetQualityModule = this._projectSheetQualityModuleRepository.GetAllQueryable()
                    .Where(x => x.ProjectSheetId.Equals(projectSheetId) && x.QualityModuleId.Equals(qualityModuleId))
                    .FirstOrDefault();

                var truckFamilyQualityModuleQuestionRangeId = Guid.Empty;

                // Check if the question is of type range
                if (question.IsRangePerModel.HasValue)
                {
                    truckModelQuestionRanges = this._truckFamilyQualityModuleQuestionRangeRepository.GetAllQueryable()
                        .Where(x => x.TruckFamilyQualityModuleQuestionId.Equals(truckFamilyQualityModuleQuestionId) && x.IsActive)
                        .Select(x => new TruckModelQuestionRangeDTO
                        {
                            TruckFamilyQualiytModuleQuestionRangeId = x.Id,
                            TruckModelId = x.TruckModelId
                        }).ToList();

                    if (truckModelQuestionRanges.Count != 0)
                    {
                        // Check if Range is Per Model of For All Model
                        if (question.IsRangePerModel.Value)
                        {
                            truckFamilyQualityModuleQuestionRangeId = truckModelQuestionRanges.Where(x => x.TruckModelId.Value.Equals(truckModelId)).FirstOrDefault().TruckFamilyQualiytModuleQuestionRangeId;
                        }
                        else
                        {
                            // Only one Record is active for Range of type All Model
                            truckFamilyQualityModuleQuestionRangeId = truckModelQuestionRanges[0].TruckFamilyQualiytModuleQuestionRangeId;
                        }

                    }
                }

                ProjectSheetQualityModuleDetail model = new ProjectSheetQualityModuleDetail()
                {
                    CreatedBy = this._authenticationHelper.LoggedInUserID,
                    CreatedDate = DateTime.Now,
                    Id = Guid.NewGuid(),
                    ProjectSheetQualityModuleId = projectSheetQualityModule.Id,
                    SequenceNumber = question.SequenceNumber,
                    TruckFamilyQualityModuleQuestionId = truckFamilyQualityModuleQuestionId,
                    TruckFamilyQualityModuleQuestionRangeId = truckFamilyQualityModuleQuestionRangeId != Guid.Empty ? truckFamilyQualityModuleQuestionRangeId : (Guid?)null
                };
                this._projectSheetQualityModuleDetailRepository.Insert(model);
            }
        }

        private void UpdateProjectDetailQualityModuleQuestionRange(
            List<Guid> truckFamilyQualityModuleQuestionIds,
            List<Guid> projectIds,
            List<TruckModelQuestionRangeDTO> truckFamilyQualityModuleQuestionRangeIds)
        {
            foreach (var projectSheetId in projectIds)
            {
                // Range of one TruckFamilyQualityModuleQuesion is updated at a time
                var truckFamilyQualityModuleQuestionId = truckFamilyQualityModuleQuestionIds[0];

                var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.GetAllQueryable()
                    .Where(x =>
                        x.TruckFamilyQualityModuleQuestionId.Equals(truckFamilyQualityModuleQuestionId) &&
                        x.ProjectSheetQualityModule.ProjectSheetId.Equals(projectSheetId)
                    ).FirstOrDefault();

                if (projectSheetQualityModuleDetail != null)
                {
                    // Will Get only one for range update
                    projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestionRangeId = truckFamilyQualityModuleQuestionRangeIds[0].TruckFamilyQualiytModuleQuestionRangeId;
                    projectSheetQualityModuleDetail.ModifiedBy = this._authenticationHelper.LoggedInUserID;
                    projectSheetQualityModuleDetail.ModifiedDate = DateTime.Now;

                    //Reset question answer
                    projectSheetQualityModuleDetail.InspectedDateTime = null;
                    projectSheetQualityModuleDetail.QualityInspectorId = null;

                    projectSheetQualityModuleDetail.HadIssue = null;
                    projectSheetQualityModuleDetail.FailedValue = null;
                    projectSheetQualityModuleDetail.InputValue = null;
                    projectSheetQualityModuleDetail.Comment = null;

                    projectSheetQualityModuleDetail.IsSkipped = null;

                    projectSheetQualityModuleDetail.QualityCheckResultId = null;

                    projectSheetQualityModuleDetail.AdjustmentRootCauseId = null;

                    projectSheetQualityModuleDetail.IsFixed = null;
                    projectSheetQualityModuleDetail.FixedDateTime = null;
                    projectSheetQualityModuleDetail.QualityRepairPersonId = null;
                    projectSheetQualityModuleDetail.RepairPersonAssignedDateTime = null;

                    projectSheetQualityModuleDetail.IsVerified = null;
                    projectSheetQualityModuleDetail.VerifiedById = null;
                    projectSheetQualityModuleDetail.VerifiedDateTime = null;

                    projectSheetQualityModuleDetail.ModifiedBy = this._authenticationHelper.LoggedInUserID;
                    projectSheetQualityModuleDetail.ModifiedDate = DateTime.Now;
                    projectSheetQualityModuleDetail.Comment = null;

                    this._projectSheetQualityModuleDetailRepository.Update(projectSheetQualityModuleDetail);

                    // CHECK AND IF PRESENT DELETE THE RECORDS IN CHILD TABLES 
                    if (this.AnyProjectSheetQualityModuleDetailPickListByProjectSheetQualityModuleDetailId(projectSheetQualityModuleDetail.Id))
                    {
                        this.DeleteProjectSheetQualityModuleDetailPickListByProjectSheetQualityModuleDetailId(projectSheetQualityModuleDetail.Id);
                    }

                    if (this.AnyQAIssueImagesByProjectSheetQualityModuleDetailId(projectSheetQualityModuleDetail.Id))
                    {
                        this.DeleteQAIssueImagesByProjectSheetQualityModuleDetailId(projectSheetQualityModuleDetail.Id);
                    }

                    this._projectSheetQualityModuleDetailRepository.Update(projectSheetQualityModuleDetail);
                }
            }
        }

        private void DeleteProjectSheetQualityModuleDetailPickListByProjectSheetQualityModuleDetailId(Guid projectSheetQualityModuleDetailId)
        {
            var picklists = this._projectSheetQualityModuleDetailPickListRepository.GetAllQueryable()
               .Where(x => x.ProjectSheetQualityModuleDetailId.Equals(projectSheetQualityModuleDetailId))
               .ToList();

            foreach (var item in picklists)
            {
                var picklist = this._projectSheetQualityModuleDetailPickListRepository.Find(item.Id);
                if (picklist != null)
                {
                    this._projectSheetQualityModuleDetailPickListRepository.Delete(picklist.Id);
                }

            }
        }

        private void DeleteIssueImage(string filename)
        {
            if (System.IO.File.Exists(filename))
            {
                System.IO.File.Delete(filename);
            }
        }

        private void DeleteQAIssueImagesByProjectSheetQualityModuleDetailId(Guid projectSheetQualityModuleDetailId)
        {
            var issueImages = this._qaIssueImagesRepository.GetAllQueryable()
                 .Where(x => x.ProjectSheetQualityModuleDetailId.Equals(projectSheetQualityModuleDetailId))
                 .ToList();
            foreach (var item in issueImages)
            {
                var issueImage = this._qaIssueImagesRepository.Find(item.Id);
                if (issueImage != null)
                {
                    var filePath = Path.Combine(item.ImageUrl);
                    this.DeleteIssueImage(filePath);
                    this._qaIssueImagesRepository.Delete(issueImage.Id);
                }
            }
        }

        private bool AnyProjectSheetQualityModuleDetailPickListByProjectSheetQualityModuleDetailId(Guid projectSheetQualityModuleDetailId)
        {
            return this._projectSheetQualityModuleDetailPickListRepository.TableAsNoTracking.Where(x => x.ProjectSheetQualityModuleDetailId.Equals(projectSheetQualityModuleDetailId)).Any();
        }

        private bool AnyQAIssueImagesByProjectSheetQualityModuleDetailId(Guid projectSheetQualityModuleDetailId)
        {
            return this._qaIssueImagesRepository.TableAsNoTracking.Where(x => x.ProjectSheetQualityModuleDetailId.Equals(projectSheetQualityModuleDetailId)).Any();
        }

        private void UpdateQuestionStatus(List<Guid> truckFamilyQualityModuleQuestionIds, List<Guid> projectIds)
        {
            // In case of CHANGE_STATUS, only one object is passed so the list contains only one item
            // Status of one TruckFamilyQualityModuleQuesion is updated at a time
            var truckFamilyQualityModuleQuestionId = truckFamilyQualityModuleQuestionIds[0];
            var truckFamilyQualityModuleQuestion = this._truckFamilyQuestionManagementRepository.Find(truckFamilyQualityModuleQuestionId);

            foreach (var projectSheetId in projectIds)
            {
                var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.GetAllQueryable()
                    .Where(x =>
                        x.TruckFamilyQualityModuleQuestionId.Equals(truckFamilyQualityModuleQuestionId) &&
                        x.ProjectSheetQualityModule.ProjectSheetId.Equals(projectSheetId)
                    ).FirstOrDefault();

                if (projectSheetQualityModuleDetail == null && truckFamilyQualityModuleQuestion.IsActive)
                {
                    // Status Changed From Inactive to Active 
                    // Need to add a Record in ProjectSheetQualityModuleDetail
                    bool requiresRange = false;
                    Guid truckFamilyQualityModuleQuestionRangeId = Guid.Empty;

                    var truckModelId = this._projectSheetRepository.TableAsNoTracking.Where(x => x.Id.Equals(projectSheetId)).FirstOrDefault().TruckModelId;

                    var ranges = this._truckFamilyQualityModuleQuestionRangeRepository
                        .TableAsNoTracking
                        .Where(x => x.TruckFamilyQualityModuleQuestionId.Equals(truckFamilyQualityModuleQuestionId) && x.IsActive).ToList();

                    // Checks if RangeId is required
                    if (truckFamilyQualityModuleQuestion.QuestionType.Name.Contains("Range"))
                    {
                        requiresRange = true;
                        if (truckFamilyQualityModuleQuestion.IsRangePerModel.Value)
                        {
                            truckFamilyQualityModuleQuestionRangeId = ranges.Where(x =>
                                x.TruckFamilyQualityModuleQuestionId.Equals(truckFamilyQualityModuleQuestionId) &&
                                x.TruckModelId.Equals(truckModelId)).First().Id;
                        }
                        else
                        {
                            truckFamilyQualityModuleQuestionRangeId = ranges.First().Id;
                        }
                    }

                    var projectSheetQualityModuleId = this._projectSheetQualityModuleRepository.TableAsNoTracking
                        .Where(x =>
                            x.ProjectSheetId.Equals(projectSheetId) &&
                            x.QualityModuleId.Equals(truckFamilyQualityModuleQuestion.TruckFamilyQualityModuleQuestionSet.QualityModuleId)
                        ).FirstOrDefault().Id;

                    ProjectSheetQualityModuleDetail model = new ProjectSheetQualityModuleDetail()
                    {
                        CreatedBy = this._authenticationHelper.LoggedInUserID,
                        CreatedDate = DateTime.Now,
                        Id = Guid.NewGuid(),
                        ProjectSheetQualityModuleId = projectSheetQualityModuleId,
                        SequenceNumber = truckFamilyQualityModuleQuestion.SequenceNumber,
                        TruckFamilyQualityModuleQuestionId = truckFamilyQualityModuleQuestionId,
                        TruckFamilyQualityModuleQuestionRangeId = requiresRange ? truckFamilyQualityModuleQuestionRangeId : (Guid?)null
                    };
                    this._projectSheetQualityModuleDetailRepository.Insert(model);
                }
                else if (projectSheetQualityModuleDetail != null && !truckFamilyQualityModuleQuestion.IsActive)
                {
                    // CHECK AND IF PRESENT DELETE THE RECORDS IN CHILD TABLES 
                    if (this.AnyProjectSheetQualityModuleDetailPickListByProjectSheetQualityModuleDetailId(projectSheetQualityModuleDetail.Id))
                    {
                        this.DeleteProjectSheetQualityModuleDetailPickListByProjectSheetQualityModuleDetailId(projectSheetQualityModuleDetail.Id);
                    }

                    if (this.AnyQAIssueImagesByProjectSheetQualityModuleDetailId(projectSheetQualityModuleDetail.Id))
                    {
                        this.DeleteQAIssueImagesByProjectSheetQualityModuleDetailId(projectSheetQualityModuleDetail.Id);
                    }

                    // Status Changed From Inactive to Active 
                    // Remove the ProjectSheetQualityModuleDetail Record 
                    this._projectSheetQualityModuleDetailRepository.Delete(projectSheetQualityModuleDetail.Id);
                }
            }
        }

        private void UpdateQuestionvalidationTypeStatus(List<Guid> truckFamilyQualityModuleQuestionIds, List<Guid> projectIds)
        {
            // In case of CHANGE_STATUS, only one object is passed so the list contains only one item
            // Status of one TruckFamilyQualityModuleQuesion is updated at a time
            var truckFamilyQualityModuleQuestionId = truckFamilyQualityModuleQuestionIds[0];
            var truckFamilyQualityModuleQuestion = this._truckFamilyQuestionManagementRepository.Find(truckFamilyQualityModuleQuestionId);

            foreach (var projectSheetId in projectIds)
            {
                var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.GetAllQueryable()
                    .Where(x =>
                        x.TruckFamilyQualityModuleQuestionId.Equals(truckFamilyQualityModuleQuestionId) &&
                        x.ProjectSheetQualityModule.ProjectSheetId.Equals(projectSheetId)
                    ).FirstOrDefault();

                if (projectSheetQualityModuleDetail == null && truckFamilyQualityModuleQuestion.AllowCheckInAtFinal)
                {
                    // Status Changed From Inactive to Active 
                    // Need to add a Record in ProjectSheetQualityModuleDetail
                    bool requiresRange = false;
                    Guid truckFamilyQualityModuleQuestionRangeId = Guid.Empty;

                    var truckModelId = this._projectSheetRepository.TableAsNoTracking.Where(x => x.Id.Equals(projectSheetId)).FirstOrDefault().TruckModelId;

                    var ranges = this._truckFamilyQualityModuleQuestionRangeRepository
                        .TableAsNoTracking
                        .Where(x => x.TruckFamilyQualityModuleQuestionId.Equals(truckFamilyQualityModuleQuestionId) && x.IsActive).ToList();

                    // Checks if RangeId is required
                    if (truckFamilyQualityModuleQuestion.QuestionType.Name.Contains("Range"))
                    {
                        requiresRange = true;
                        if (truckFamilyQualityModuleQuestion.IsRangePerModel.Value)
                        {
                            truckFamilyQualityModuleQuestionRangeId = ranges.Where(x =>
                                x.TruckFamilyQualityModuleQuestionId.Equals(truckFamilyQualityModuleQuestionId) &&
                                x.TruckModelId.Equals(truckModelId)).First().Id;
                        }
                        else
                        {
                            truckFamilyQualityModuleQuestionRangeId = ranges.First().Id;
                        }
                    }

                    var projectSheetQualityModuleId = this._projectSheetQualityModuleRepository.TableAsNoTracking
                        .Where(x =>
                            x.ProjectSheetId.Equals(projectSheetId) &&
                            x.QualityModuleId.Equals(truckFamilyQualityModuleQuestion.TruckFamilyQualityModuleQuestionSet.QualityModuleId)
                        ).FirstOrDefault().Id;

                    ProjectSheetQualityModuleDetail model = new ProjectSheetQualityModuleDetail()
                    {
                        CreatedBy = this._authenticationHelper.LoggedInUserID,
                        CreatedDate = DateTime.Now,
                        Id = Guid.NewGuid(),
                        ProjectSheetQualityModuleId = projectSheetQualityModuleId,
                        SequenceNumber = truckFamilyQualityModuleQuestion.SequenceNumber,
                        TruckFamilyQualityModuleQuestionId = truckFamilyQualityModuleQuestionId,
                        TruckFamilyQualityModuleQuestionRangeId = requiresRange ? truckFamilyQualityModuleQuestionRangeId : (Guid?)null
                    };
                    this._projectSheetQualityModuleDetailRepository.Insert(model);
                }
                else if (projectSheetQualityModuleDetail != null && !truckFamilyQualityModuleQuestion.AllowCheckInAtFinal)
                {
                    // CHECK AND IF PRESENT DELETE THE RECORDS IN CHILD TABLES 
                    if (this.AnyProjectSheetQualityModuleDetailPickListByProjectSheetQualityModuleDetailId(projectSheetQualityModuleDetail.Id))
                    {
                        this.DeleteProjectSheetQualityModuleDetailPickListByProjectSheetQualityModuleDetailId(projectSheetQualityModuleDetail.Id);
                    }

                    if (this.AnyQAIssueImagesByProjectSheetQualityModuleDetailId(projectSheetQualityModuleDetail.Id))
                    {
                        this.DeleteQAIssueImagesByProjectSheetQualityModuleDetailId(projectSheetQualityModuleDetail.Id);
                    }

                    // Status Changed From Inactive to Active 
                    // Remove the ProjectSheetQualityModuleDetail Record 
                    this._projectSheetQualityModuleDetailRepository.Delete(projectSheetQualityModuleDetail.Id);
                }
            }
        }

        private void UpdateProjectSheetQualityModuleDetailSequence(List<Guid> truckFamilyQualityModuleQuestionIds, List<Guid> projectIds)
        {
            foreach (var projectSheetId in projectIds)
            {
                int index = 1;
                foreach (var id in truckFamilyQualityModuleQuestionIds)
                {

                    var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.GetAllQueryable()
                        .Where(x => x.TruckFamilyQualityModuleQuestionId.Equals(id) && x.ProjectSheetQualityModule.ProjectSheetId.Equals(projectSheetId)).FirstOrDefault();
                    // Only Update the sequence if present
                    if (projectSheetQualityModuleDetail != null)
                    {
                        // Update SequenceNumber if index and SequenceNumber are different
                        if (index != projectSheetQualityModuleDetail.SequenceNumber)
                        {
                            projectSheetQualityModuleDetail.SequenceNumber = index;
                            this._projectSheetQualityModuleDetailRepository.Update(projectSheetQualityModuleDetail);
                        }

                    }
                    index++;
                }
            }
        }


        public List<ProjectSheet> GetProjectSheetsOnProduction(List<Guid> truckFamilyQualityModuleQuestionIds)
        {
            var result = this._projectSheetQualityModuleDetailRepository
                .GetAllQueryable()
                .Where(c =>
                    truckFamilyQualityModuleQuestionIds.Contains(c.TruckFamilyQualityModuleQuestionId)
                    //&&
                    //c.ProjectSheetQualityModule.FinalApprovalDoneBy == ""
                    )
                .Select(c => new
                {
                    ProjectNumber = c.ProjectSheetQualityModule.ProjectSheet.ProjectNumber,
                    Id = c.ProjectSheetQualityModule.ProjectSheet.Id
                }).OrderBy(q => q.ProjectNumber).ToList();
            var projectSheets = new List<ProjectSheet>();
            foreach (var item in result)
            {
                if (!projectSheets.Where(c => c.Id == item.Id).Any())
                {
                    projectSheets.Add(new ProjectSheet()
                    {
                        ProjectNumber = item.ProjectNumber,
                        Id = item.Id
                    });
                }
            }

            return projectSheets;
        }



        public List<ProjectsInProductionDTO> GetProjectSheetsInProductionByTruckFamily(List<Guid> truckFamilyQualityModuleQuestionIds, string truckFamilyName)
        {

            var truckFamilyQuestion = this._truckFamilyQuestionManagementRepository.Find(truckFamilyQualityModuleQuestionIds[0]);
            var truckFamilyQuestionSet = this._truckFamilyQuestionSetManagementRepository.Find(truckFamilyQuestion.TruckFamilyQualityModuleQuestionSetId);


            //var result = this._projectSheetQualityModuleRepository.GetAllQueryable()
            //    .Where(x =>
            //        x.ProjectSheet.TruckModel.TruckFamilyName.Equals(truckFamilyName) &&
            //        x.QualityModuleId.Equals(truckFamilyQuestionSet.QualityModuleId) &&
            //        x.FinalApprovalDoneDateTime == null
            //    )
            //    .Select(x => new ProjectsInProductionDTO()
            //    {
            //        Id = x.ProjectSheet.Id,
            //        ProjectNumber = x.ProjectSheet.ProjectNumber,
            //    }).Distinct().OrderBy(q => q.ProjectNumber).ToList();

            var result = this._projectSheetQualityModuleRepository.GetAllQueryable()
               .Where(x => x.ProjectSheet.TruckModel.TruckFamilyName.Equals(truckFamilyName)
                   && x.QualityModuleId.Equals(truckFamilyQuestionSet.QualityModuleId))
               .GroupBy(x => x.ProjectSheetId).ToList()
               .Where(x => x.All(y => y.FinalApprovalDoneDateTime == null)).SelectMany(x => x.ToList())
               .Select(x => new ProjectsInProductionDTO()
               {
                   Id = x.ProjectSheet.Id,
                   ProjectNumber = x.ProjectSheet.ProjectNumber,
               }).OrderBy(q => q.ProjectNumber).ToList();


            return result;
        }

        public List<ProjectSheet> GetProjectSheetsInProductionByTruckFamily(List<Guid> truckFamilyQualityModuleQuestionIds)
        {
            var truckFamilyQuestion = this._truckFamilyQuestionManagementRepository.Find(truckFamilyQualityModuleQuestionIds[0]);
            var truckFamilyQuestionSet = this._truckFamilyQuestionSetManagementRepository.Find(truckFamilyQuestion.TruckFamilyQualityModuleQuestionSetId);


            var result = this._projectSheetQualityModuleRepository.GetAllQueryable()
               .Where(x => x.ProjectSheet.TruckModel.TruckFamilyName.Equals(truckFamilyQuestionSet.TruckFamily)
                   && x.QualityModuleId.Equals(truckFamilyQuestionSet.QualityModuleId))
               .GroupBy(x => x.ProjectSheetId).ToList()
               .Where(x => x.All(y => y.FinalApprovalDoneDateTime == null)).SelectMany(x => x.ToList())
               .Select(x => new ProjectSheet()
               {
                   Id = x.ProjectSheet.Id,
                   ProjectNumber = x.ProjectSheet.ProjectNumber,
               }).OrderBy(q => q.ProjectNumber).ToList();

            return result;
        }
        #endregion

        public List<TruckFamilyQualityModuleQuestion> GetQuestionsByQualityModuleAndModelFamily(string qualityModule, string modelFamily)
        {
            var qualityModuleIdList = qualityModule.Split(',').Select(x => new Guid(x));
            var modelFamilyList = modelFamily.Split(',').ToList();

            var questions = (from question in _truckFamilyQuestionManagementRepository.GetAllQueryable()
                             join questionSet in _truckFamilyQuestionSetManagementRepository.GetAllQueryable()
                             on question.TruckFamilyQualityModuleQuestionSetId equals questionSet.Id
                             where qualityModuleIdList.Contains(questionSet.QualityModuleId) && modelFamilyList.Contains(questionSet.TruckFamily)
                                    && question.QuestionTypeId == new Guid("697EAE3C-EFDE-4B9E-8CEA-391F177A1E9B")
                             select
                             new
                             {
                                 Id = question.Id,
                                 Question = question.Question
                             }).ToList();

            var result = questions.Select(x => new TruckFamilyQualityModuleQuestion
            {
                Id = x.Id,
                Question = x.Question
            }).OrderBy(x => x.Question).ToList();


            return result;
        }

        public List<TruckFamilyQualityModuleQuestion> GetQuestionsByQualityModuleAndModelFamilyAndSeverities(string qualityModule, string modelFamily, string severities)
        {
            if (string.IsNullOrWhiteSpace(modelFamily))
            {
                return new List<TruckFamilyQualityModuleQuestion>();
            }

            var hasSeverityList = !string.IsNullOrWhiteSpace(severities);
            var hasQualityModules = !string.IsNullOrWhiteSpace(qualityModule);

            var qualityModuleIdList = hasQualityModules ? qualityModule.Split(',').ToList().Select(c => Guid.Parse(c)) : new List<Guid>();
            var modelFamilyList = modelFamily.Split(',').ToList();
            var severityList = hasSeverityList ? severities.Split(',').ToList().Select(c => Guid.Parse(c)) : new List<Guid>();


            var questions = (from question in _truckFamilyQuestionManagementRepository.GetAllQueryable()
                             join questionSet in _truckFamilyQuestionSetManagementRepository.GetAllQueryable()
                             on question.TruckFamilyQualityModuleQuestionSetId equals questionSet.Id
                             where
                                (!hasQualityModules || qualityModuleIdList.Contains(questionSet.QualityModuleId)) && modelFamilyList.Contains(questionSet.TruckFamily)
                                && (!hasSeverityList || severityList.Contains(question.SeverityId))
                             select
                             new
                             {
                                 Id = question.Id,
                                 Question = question.Question
                             }).ToList();

            var result = questions.Select(x => new TruckFamilyQualityModuleQuestion
            {
                Id = x.Id,
                Question = x.Question
            }).OrderBy(x => x.Question).ToList();


            return result;
        }
    }
}
