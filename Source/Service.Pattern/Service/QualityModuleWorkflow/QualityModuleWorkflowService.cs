using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManufacturingInformationSystem.Entities.Constants;
using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Pattern.Infrastructure.Core;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;

namespace Service.Pattern.Service
{
    public class QualityModuleWorkflowService : IQualityModuleWorkflowService
    {
        #region Initialization       
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IApplicationUserRepository _applicationUserRepository;
        private readonly IApplicationUserRoleRepository _applicationUserRoleRepository;
        private readonly IApplicationRoleModuleRepository _applicationRoleModuleRepository;
        private readonly IApplicationModuleRepository _applicationModuleRepository;
        private readonly IProjectSheetQualityModuleRepository _projectSheetQualityModuleRepository;
        private readonly IProjectSheetQualityModuleDetailRepository _projectSheetQualityModuleDetailRepository;
        private readonly IProjectSheetQualityModuleDetailPickListRepository _projectSheetQualityModuleDetailPickListRepository;
        private readonly ITruckFamilyQuestionManagementRepository _truckFamilyQuestionManagementRepository;
        private readonly ITruckFamilyQualityModuleQuestionRangeRepository _truckFamilyQualityModuleQuestionRangeRepository;
        private readonly ITruckFamilyQuestionSetManagementRepository _truckFamilyQuestionSetManagementRepository;
        private readonly IProjectSheetRepository _projectSheetRepository;
        private readonly ITruckModelRepository _truckModelRepository;
        private readonly IQAPicklistRepository _qAPicklistRepository;
        private readonly IAdjustmentRootCauseRepository _adjustmentRootCauseRepository;
        private readonly IQualityCheckResultRepository _qualityCheckResultRepository;
        private readonly IProcessingStageRepository _processingStageRepository;
        private readonly IQAIssueImagesRepository _qaIssueImagesRepository;
        private readonly IProjectSheetQualityModuleReturnToAdjustRepository _projectSheetQualityModuleReturnToAdjustRepository;
        private readonly IProjectSheetQualityModuleReturnToAdjustCountRepository _projectSheetQualityModuleReturnToAdjustCountRepository;
        private readonly IQualityModuleService _qualityModuleService;

        private readonly IProjectSheetStationScanLogRepository _projectSheetStationScanLogRepository;
        private readonly IStationService _stationService;
        private readonly IScanStatusRepository _scanStationrepository;
        private readonly IProjectSheetStationScanSnapShotRepository _projectSheetStationScanSnapShotRepository;
        private readonly IProjectSheetService _projectSheetService;
        private readonly ITruckModelService _truckModelService;
        private readonly ITruckModelCategoryService _truckMCService;


        public QualityModuleWorkflowService(
                        IProjectSheetQualityModuleRepository projectSheetQualityModuleRepository,
                        IProjectSheetQualityModuleDetailRepository projectSheetQualityModuleDetailRepository,
                        IProjectSheetQualityModuleDetailPickListRepository projectSheetQualityModuleDetailPickListRepository,
                        ITruckFamilyQuestionManagementRepository truckFamilyQuestionManagementRepository,
                        ITruckFamilyQualityModuleQuestionRangeRepository truckFamilyQualityModuleQuestionRangeRepository,
                        ITruckFamilyQuestionSetManagementRepository truckFamilyQuestionSetManagementRepository,
                        IProjectSheetRepository projectSheetRepository,
                        ITruckModelRepository truckModelRepository,
                        IAuthenticationHelper authenticationHelper,
                        IQAPicklistRepository qAPicklistRepository,
                        IAdjustmentRootCauseRepository adjustmentRootCauseRepository,
                        IQualityCheckResultRepository qualityCheckResultRepository,
                        IProcessingStageRepository processingStageRepository,
                        IQAIssueImagesRepository qaIssueImagesRepository,

                        IApplicationUserRepository applicationUserRepository,
                        IApplicationUserRoleRepository applicationUserRoleRepository,
                        IApplicationRoleModuleRepository applicationRoleModuleRepository,
                        IApplicationModuleRepository applicationModuleRepository,
                        IUnitOfWorkAsync unitOfWork,

                        IStationService stationService,
                        IProjectSheetService projectSheetService,
                        ITruckModelService truckModelService,
                        ITruckModelCategoryService truckMCService,
                        IScanStatusRepository scanStationrepository,
                        IProjectSheetStationScanSnapShotRepository projectSheetStationScanSnapShotRepository,
                        IProjectSheetStationScanLogRepository projectSheetStationScanLogRepository,
                        IProjectSheetQualityModuleReturnToAdjustRepository projectSheetQualityModuleReturnToAdjustRepository,
                        IQualityModuleService qualityModuleService,
                        IProjectSheetQualityModuleReturnToAdjustCountRepository projectSheetQualityModuleReturnToAdjustCountRepository)
        {
            this._projectSheetQualityModuleDetailPickListRepository = projectSheetQualityModuleDetailPickListRepository;
            this._projectSheetQualityModuleDetailRepository = projectSheetQualityModuleDetailRepository;
            this._projectSheetQualityModuleRepository = projectSheetQualityModuleRepository;
            this._truckFamilyQualityModuleQuestionRangeRepository = truckFamilyQualityModuleQuestionRangeRepository;
            this._truckFamilyQuestionManagementRepository = truckFamilyQuestionManagementRepository;
            this._truckFamilyQuestionSetManagementRepository = truckFamilyQuestionSetManagementRepository;
            this._qAPicklistRepository = qAPicklistRepository;
            this._projectSheetRepository = projectSheetRepository;
            this._truckModelRepository = truckModelRepository;
            this._adjustmentRootCauseRepository = adjustmentRootCauseRepository;
            this._authenticationHelper = authenticationHelper;
            this._qualityCheckResultRepository = qualityCheckResultRepository;
            this._processingStageRepository = processingStageRepository;
            this._qaIssueImagesRepository = qaIssueImagesRepository;
            this._unitOfWork = unitOfWork;

            this._applicationUserRepository = applicationUserRepository;
            this._applicationUserRoleRepository = applicationUserRoleRepository;
            this._applicationRoleModuleRepository = applicationRoleModuleRepository;
            this._applicationModuleRepository = applicationModuleRepository;

            _stationService = stationService;
            _projectSheetService = projectSheetService;
            _truckModelService = truckModelService;
            _truckMCService = truckMCService;
            _scanStationrepository = scanStationrepository;
            _projectSheetStationScanSnapShotRepository = projectSheetStationScanSnapShotRepository;
            _projectSheetStationScanLogRepository = projectSheetStationScanLogRepository;
            _projectSheetQualityModuleReturnToAdjustRepository = projectSheetQualityModuleReturnToAdjustRepository;
            _qualityModuleService = qualityModuleService;
            _projectSheetQualityModuleReturnToAdjustCountRepository = projectSheetQualityModuleReturnToAdjustCountRepository;
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// 
        /// </summary>
        /// <param name="projectSheetQualityModuleId"></param>
        /// <param name="projectSheetQualityModuleDetailId"></param>
        /// <returns></returns>
        private IQueryable<ProjectSheetQualityModuleQuestionDTO> GetProjectSheetQualityModuleDetailByProjectSheetQualityModuleId(
            Guid projectSheetQualityModuleId
            )
        {
            return this._projectSheetQualityModuleDetailRepository
                                .TableAsNoTracking
                                .Where(c => c.ProjectSheetQualityModuleId == projectSheetQualityModuleId)
                                .Select(c => new ProjectSheetQualityModuleQuestionDTO()
                                {
                                    AdjustmentRootCauseId = c.AdjustmentRootCauseId,
                                    Comment = c.Comment,
                                    FailedValue = c.FailedValue,
                                    FixedDateTime = c.FixedDateTime,
                                    HadIssue = c.HadIssue,
                                    AllowCheckInAtFinal = c.AllowCheckInAtFinal,
                                    MovedToCheckInAtFinal = c.MovedToCheckInAtFinal,
                                    MovedToCheckInAtFinalById = c.MovedToCheckInAtFinalById,
                                    MovedToCheckInAtFinalDateTime = c.MovedToCheckInAtFinalDateTime,
                                    Id = c.Id,
                                    InputValue = c.InputValue,
                                    InspectedDateTime = c.InspectedDateTime,
                                    IsFixed = c.IsFixed,
                                    IsSkipped = c.IsSkipped,
                                    IsVerified = c.IsVerified,
                                    LowerLimit = c.TruckFamilyQualityModuleQuestionRange != null ? c.TruckFamilyQualityModuleQuestionRange.LowerLimit : (decimal?)null,
                                    PickListTypeId = c.TruckFamilyQualityModuleQuestion.PicklistTypeId,
                                    ProjectSheetQualityModuleId = c.ProjectSheetQualityModuleId,
                                    //ProjectSheetQualityModuleQuestionPickListDTOs =
                                    QualityCheckResultId = c.QualityCheckResultId,
                                    QualityCheckResultName = c.QualityCheckResult != null ? c.QualityCheckResult.Name : "",
                                    QualityInspectorId = c.QualityInspectorId,
                                    QualityInspectorName = c.QualityInspector != null ? c.QualityInspector.UserName : "",
                                    QualityRepairPersonId = c.QualityRepairPersonId,
                                    QualityRepairPersonName = c.QualityRepairPerson != null ? c.QualityRepairPerson.UserName : "",
                                    Question = c.TruckFamilyQualityModuleQuestion.Question,
                                    RepairPersonAssignedDateTime = c.RepairPersonAssignedDateTime,
                                    SequenceNumber = c.SequenceNumber,
                                    TruckFamilyQualityModuleQuestionId = c.TruckFamilyQualityModuleQuestionId,
                                    TruckFamilyQualityModuleQuestionRangeId = c.TruckFamilyQualityModuleQuestionRangeId,
                                    UpperLimit = c.TruckFamilyQualityModuleQuestionRange != null ? c.TruckFamilyQualityModuleQuestionRange.UpperLimit : (decimal?)null,
                                    VerifiedById = c.VerifiedById,
                                    VerifiedByName = c.VerifiedBy != null ? c.VerifiedBy.UserName : "",
                                    VerifiedDateTime = c.VerifiedDateTime,
                                    QuestionType = c.TruckFamilyQualityModuleQuestion.QuestionType.Name,
                                    QuestionTypeId = c.TruckFamilyQualityModuleQuestion.QuestionTypeId,
                                    InspectionProcess = c.TruckFamilyQualityModuleQuestion.InspectionProcess,
                                    QuestionFiles = c.TruckFamilyQualityModuleQuestion.TruckFamilyQualityModuleQuestionFiles.Where(f => f.IsActive).Select(f => new QuestionFilesViewDTO
                                    {
                                        Id = f.Id,
                                        FileURL = f.FileURL,
                                        FileSelectionName = f.FileSelectionName,
                                        DisplayFileName = f.DisplayFileName,
                                        QualityModuleQuestionId = f.TruckFamilyQualityModuleQuestionId,
                                        IsActive = f.IsActive,


                                    }).ToList(),
                                });

        }

        private void PopulatePicklistOptionsForQuestions(Guid projectSheetQualityModuleId, List<ProjectSheetQualityModuleQuestionDTO> projectSheetQualityModuleDetails)
        {
            var projectSheetQualityModuleDetailPickLists = this._projectSheetQualityModuleDetailPickListRepository
                            .TableAsNoTracking
                            .Where(c =>
                                c.ProjectSheetQualityModuleDetail.ProjectSheetQualityModule.Id == projectSheetQualityModuleId
                            );

            foreach (var item in projectSheetQualityModuleDetails)
            {
                item.ProjectSheetQualityModuleQuestionPickListDTOs = projectSheetQualityModuleDetailPickLists
                    .Where(x => x.ProjectSheetQualityModuleDetailId.Equals(item.Id))
                    .Select(q => new ProjectSheetQualityModuleQuestionPickListDTO
                    {
                        PickListId = q.PickListId,
                        PicklistName = q.PickList.Name
                    }).ToList();
            }
        }

        private void PopulateIssueImagesUrlForQuestions(Guid projectSheetQualityModuleId, List<ProjectSheetQualityModuleQuestionDTO> projectSheetQualityModuleDetails)
        {
            var projectSheetQualityModuleDetailIssueImages = this._qaIssueImagesRepository
                .TableAsNoTracking
                .Where(x => x.ProjectSheetQualityModuleDetail.ProjectSheetQualityModule.Id.Equals(projectSheetQualityModuleId));

            foreach (var item in projectSheetQualityModuleDetails)
            {
                item.ProjectSheetQualityModuleQuestionIssueImagesDTOs = projectSheetQualityModuleDetailIssueImages
                    .Where(x => x.ProjectSheetQualityModuleDetailId.Equals(item.Id))
                    .Select(q => new ProjectSheetQualityModuleQuestionIssueImagesDTO
                    {
                        Id = q.Id,
                        ImageUrl = q.ImageUrl
                    }).ToList();
            }
        }


        private bool HasQualityInspectionAnyIssue(List<ProjectSheetQualityModuleQuestionDTO> items)
        {
            return items.Any(x => x.HadIssue.HasValue && x.HadIssue.Value);
        }

        private bool AnyIssueFixingNotStarted(List<ProjectSheetQualityModuleQuestionDTO> items)
        {
            return items.Any(x => x.HadIssue.HasValue && x.HadIssue.Value && x.QualityRepairPersonId == null);
        }


        public bool CanTriggerScanCondition1(Guid projectSheetQualityModuleId)
        {
            var projectSheetQualityModuleDetail = _projectSheetQualityModuleDetailRepository.TableAsNoTracking.Where(x => x.ProjectSheetQualityModuleId == projectSheetQualityModuleId).ToList();

            bool canTrigger = false;
            //int totalQuestion = projectSheetQualityModuleDetail.Select(x => x.TruckFamilyQualityModuleQuestionId).Count();
            //int skippedQuestion = projectSheetQualityModuleDetail.Where(x => !x.QualityInspectorId.HasValue).Select(x => x.TruckFamilyQualityModuleQuestionId).Count();
            //int issueRemaining = projectSheetQualityModuleDetail.Where(x => (bool)x.HadIssue.HasValue && x.HadIssue.Value && (bool)x.IsVerified.HasValue && (bool)!x.IsVerified.Value && ((bool)x.MovedToCheckInAtFinal.HasValue || (bool)!x.MovedToCheckInAtFinal.HasValue || (bool)!x.MovedToCheckInAtFinal.Value)).Select(x => x.TruckFamilyQualityModuleQuestionId).Count();
            //int recheckAtFinal = projectSheetQualityModuleDetail.Where(x => ((bool)x.HadIssue.HasValue && x.HadIssue.Value) && ((bool)x.IsVerified.HasValue && (bool)!x.IsVerified.Value) && ((bool)x.MovedToCheckInAtFinal.HasValue  || (bool)!x.MovedToCheckInAtFinal.HasValue || x.MovedToCheckInAtFinal.Value) && x.QualityInspectorId.ToString() != null).Select(x => x.TruckFamilyQualityModuleQuestionId).Count();

            int totalQuestion = projectSheetQualityModuleDetail.Select(x => x.TruckFamilyQualityModuleQuestionId).Count();
            int skippedQuestion = projectSheetQualityModuleDetail.Where(x => !x.QualityInspectorId.HasValue).Select(x => x.TruckFamilyQualityModuleQuestionId).Count();
            int issueRemaining = projectSheetQualityModuleDetail.Where(x => (bool)x.HadIssue.HasValue && x.HadIssue.Value && (x.MovedToCheckInAtFinal == null || !x.MovedToCheckInAtFinal.Value) && (x.IsVerified == null || !x.IsVerified.Value)).Select(x => x.TruckFamilyQualityModuleQuestionId).Count();
            int recheckAtFinal = projectSheetQualityModuleDetail.Where(x => ((bool)x.MovedToCheckInAtFinal.HasValue && x.MovedToCheckInAtFinal.Value) && (x.IsVerified == null || !x.IsVerified.Value) && x.QualityInspectorId.ToString() != null).Select(x => x.TruckFamilyQualityModuleQuestionId).Count();
            if (skippedQuestion == 0 && issueRemaining == 0 && recheckAtFinal > 0)
            {
                canTrigger = true;
            }
            else
            {
                canTrigger = false;
            }

            return canTrigger;
        }

        public bool CanTriggerScanCondition2(Guid projectSheetQualityModuleId)
        {
            var projectSheetQualityModuleDetail = _projectSheetQualityModuleDetailRepository.TableAsNoTracking.Where(x => x.ProjectSheetQualityModuleId == projectSheetQualityModuleId).ToList();
            bool canTrigger = false;

            int totalQuestion = projectSheetQualityModuleDetail.Select(x => x.TruckFamilyQualityModuleQuestionId).Count();
            int skippedQuestion = projectSheetQualityModuleDetail.Where(x => !x.QualityInspectorId.HasValue).Select(x => x.TruckFamilyQualityModuleQuestionId).Count();
            int issueRemaining = projectSheetQualityModuleDetail.Where(x => (bool)x.HadIssue.HasValue && x.HadIssue.Value && (x.MovedToCheckInAtFinal == null || !x.MovedToCheckInAtFinal.Value) && (x.IsVerified == null || !x.IsVerified.Value)).Select(x => x.TruckFamilyQualityModuleQuestionId).Count();
            int recheckAtFinal = projectSheetQualityModuleDetail.Where(x => ((bool)x.MovedToCheckInAtFinal.HasValue && x.MovedToCheckInAtFinal.Value) && (x.IsVerified == null || !x.IsVerified.Value) && x.QualityInspectorId.ToString() != null).Select(x => x.TruckFamilyQualityModuleQuestionId).Count();
            if (skippedQuestion == 0 && issueRemaining == 0 && recheckAtFinal == 0)
            {
                canTrigger = true;
            }
            else
            {
                canTrigger = false;
            }

            return canTrigger;
        }

        public bool CanTriggerScanCondition2ForFinalApproval(Guid projectSheetQualityModuleId)
        {
            var projectSheetQualityModuleDetail = _projectSheetQualityModuleDetailRepository.TableAsNoTracking.Where(x => x.ProjectSheetQualityModuleId == projectSheetQualityModuleId).ToList();
            bool canTrigger = false;

            int totalQuestion = projectSheetQualityModuleDetail.Select(x => x.TruckFamilyQualityModuleQuestionId).Count();
            int skippedQuestion = projectSheetQualityModuleDetail.Where(x => !x.QualityInspectorId.HasValue).Select(x => x.TruckFamilyQualityModuleQuestionId).Count();
            int issueRemaining = projectSheetQualityModuleDetail.Where(x => (bool)x.HadIssue.HasValue && x.HadIssue.Value && (x.MovedToCheckInAtFinal == null || !x.MovedToCheckInAtFinal.Value) && (x.IsVerified == null || !x.IsVerified.Value)).Select(x => x.TruckFamilyQualityModuleQuestionId).Count();
            int recheckAtFinal = projectSheetQualityModuleDetail.Where(x => ((bool)x.MovedToCheckInAtFinal.HasValue && x.MovedToCheckInAtFinal.Value) && (x.IsVerified == null || !x.IsVerified.Value) && x.QualityInspectorId.ToString() != null).Select(x => x.TruckFamilyQualityModuleQuestionId).Count();
            int resolvedQuestion = projectSheetQualityModuleDetail.Where(x => (bool)x.HadIssue.HasValue && x.HadIssue.Value && (x.IsVerified != null || x.IsVerified.Value) && x.QualityInspectorId.ToString() != null).Select(x => x.TruckFamilyQualityModuleQuestionId).Count();
            if (skippedQuestion == 0 && issueRemaining == 0 && recheckAtFinal == 0 && resolvedQuestion == 0)
            {
                canTrigger = true;
            }
            else
            {
                canTrigger = false;
            }

            return canTrigger;
        }

        private IQueryable<string> GetUserModules()
        {
            var userId = this._authenticationHelper.LoggedInUserID;

            var users = this._applicationUserRepository.TableAsNoTracking;
            var userRoles = this._applicationUserRoleRepository.TableAsNoTracking;
            var roleModules = this._applicationRoleModuleRepository.TableAsNoTracking;
            var modules = this._applicationModuleRepository.TableAsNoTracking;

            var query = from m in modules
                        join rm in roleModules
                             on m.Id equals rm.ApplicationModuleId
                        join ur in userRoles
                            on rm.ApplicationRoleId equals ur.RoleId
                        join u in users
                            on ur.UserId equals u.Id
                        where u.Id == userId
                        select m.Name;
            return query;
        }
        #endregion

        #region Implementation
        public ProjectSheetQualityModuleDTO GetProjectSheetQualityModuleQuestions(string projectNumber, Guid qualityModuleId)
        {
            var projectSheetQualityModule = this._projectSheetQualityModuleRepository.TableAsNoTracking
                .Where(c => c.ProjectSheet.ProjectNumber == projectNumber && c.QualityModuleId == qualityModuleId).FirstOrDefault();
            if (projectSheetQualityModule == null)
            {
                return null;
            }
            else
            {
                var projectSheetQualityModuleDTO = new ProjectSheetQualityModuleDTO()
                {
                    Id = projectSheetQualityModule.Id,
                    ProjectNumber = projectSheetQualityModule.ProjectSheet.ProjectNumber,
                    ProjectSheetId = projectSheetQualityModule.ProjectSheetId,
                    QualityModuleId = projectSheetQualityModule.QualityModuleId,
                    QualityModuleName = projectSheetQualityModule.QualityModule.Caption,
                    FinalApprovalDoneBy = projectSheetQualityModule.FinalApprovalDoneByUser != null ? projectSheetQualityModule.FinalApprovalDoneByUser.UserName : "",
                    FinalApprovalDoneDateTime = projectSheetQualityModule.FinalApprovalDoneDateTime,


                };
                List<ProjectSheetQualityModuleQuestionDTO> projectSheetQualityModuleDetails = GetProjectSheetQualityModuleDetailByProjectSheetQualityModuleId(projectSheetQualityModule.Id).ToList();

                PopulatePicklistOptionsForQuestions(projectSheetQualityModule.Id, projectSheetQualityModuleDetails);

                this.PopulateIssueImagesUrlForQuestions(projectSheetQualityModule.Id, projectSheetQualityModuleDetails);
                projectSheetQualityModuleDTO.ProjectSheetQualityModuleDetailDTOs = projectSheetQualityModuleDetails;

                return projectSheetQualityModuleDTO;
            }
        }

        public List<ProjectSheetQualityModuleQuestionDTO> GetProjectSheetQualityModuleQuestionsForSearch(string projectNumber, Guid qualityModuleId)
        {
            var projectSheetQualityModule = this._projectSheetQualityModuleRepository.TableAsNoTracking
                .Where(c => c.ProjectSheet.ProjectNumber == projectNumber && c.QualityModuleId == qualityModuleId).FirstOrDefault();
            if (projectSheetQualityModule == null)
            {
                return null;
            }
            else
            {

                List<ProjectSheetQualityModuleQuestionDTO> projectSheetQualityModuleDetails = this._projectSheetQualityModuleDetailRepository.GetAllQueryable()
                    .Where(x => x.ProjectSheetQualityModuleId.Equals(projectSheetQualityModule.Id))
                    .OrderBy(x => x.SequenceNumber)
                    .Select(x => new ProjectSheetQualityModuleQuestionDTO
                    {
                        Id = x.Id,
                        Question = x.TruckFamilyQualityModuleQuestion.Question,

                    }).ToList();

                return projectSheetQualityModuleDetails;
            }
        }

        public ProjectSheetQualityModuleQuestionDTO SkipQuestion(Guid projectSheetQualityModuleDetailId, string comment)
        {
            var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.GetAllQueryable().Where(c => c.Id == projectSheetQualityModuleDetailId).First();
            projectSheetQualityModuleDetail.IsSkipped = true;
            projectSheetQualityModuleDetail.QualityInspectorId = this._authenticationHelper.LoggedInUserID;
            projectSheetQualityModuleDetail.ModifiedBy = this._authenticationHelper.LoggedInUserID;
            projectSheetQualityModuleDetail.ModifiedDate = DateTime.Now;
            projectSheetQualityModuleDetail.Comment = comment;

            this._projectSheetQualityModuleDetailRepository.Update(projectSheetQualityModuleDetail);
            this._unitOfWork.Commit();

            var projectSheetQualityModuleDetails = this.GetProjectSheetQualityModuleDetailByProjectSheetQualityModuleId(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId).Where(c => c.Id == projectSheetQualityModuleDetailId).ToList();
            PopulatePicklistOptionsForQuestions(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId, projectSheetQualityModuleDetails);
            this.PopulateIssueImagesUrlForQuestions(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId, projectSheetQualityModuleDetails);
            return projectSheetQualityModuleDetails.First();
        }

        public ProcessSheetQualityModuleValidationDTO CanQualityProcessBeStarted(string projectNumber, Guid qualityModuleId)
        {
            var projectSheetQualityModule = this._projectSheetQualityModuleRepository.TableAsNoTracking.Where(c => c.ProjectSheet.ProjectNumber == projectNumber && c.QualityModuleId == qualityModuleId).FirstOrDefault();
            // check if quality process has already been started.
            if (projectSheetQualityModule != null)
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Quality process cannot be started because the process has already been started."
                };
            }

            // TODO: check if quality process can be started or not (ie if the project number has already gone past set station but has not gone past completed station)
            var projectSheet = this._projectSheetRepository.TableAsNoTracking.Where(c => c.ProjectNumber == projectNumber && c.CurrentStationId.HasValue).FirstOrDefault();
            if (projectSheet == null)
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Quality process cannot be started because the project has not been scanned in INSPECTION STATION"
                };
            }

            var processingStageQuery = this._processingStageRepository.TableAsNoTracking;
            var stationFromSequenceNumber = processingStageQuery.Where(c => c.Name == ProcessingStageConstants.OFFLINE_STATION).First().SequenceNumber;
            var stationToSequenceNumber = processingStageQuery.Where(c => c.Name == ProcessingStageConstants.PAINT_STATION).First().SequenceNumber;
            var currentStationSequenceNumber = projectSheet.CurrentStation.ProcessingStage.SequenceNumber;

            // CHeck if the Project lies in either of the QA Stations viz "Offline Station", "QA Station", "Adjustment Station" and "Paint Inspection Station"
            if (currentStationSequenceNumber < stationFromSequenceNumber || currentStationSequenceNumber > stationToSequenceNumber)
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Quality process cannot be started because current station of the project is not any of Stations [OFFLINE, INSP, ADJ, PI]."
                };
            }

            //if (this._processingStageRepository.TableAsNoTracking.Where(c => c.Name == ProcessingStageConstants.QA_PROCESSING_STAGE).First().SequenceNumber
            //    < projectSheet.CurrentStation.ProcessingStage.SequenceNumber
            //    )
            //{
            //    return new ProcessSheetQualityModuleValidationDTO()
            //    {
            //        IsValid = false,
            //        //ValidationMessage = "Quality process cannot be started because the project has gone past quality station."
            //        ValidationMessage = "Quality process cannot be started because the project has gone past quality station."
            //    };
            //}


            return new ProcessSheetQualityModuleValidationDTO()
            {
                IsValid = true
            };
        }
        public ProjectSheetQualityModuleDTO StartQualityProcess(string projectNumber, Guid qualityModuleId)
        {
            var truckFamilyQuestionSets = (from truckFamilyQuestionSetManagementItem in this._truckFamilyQuestionSetManagementRepository.TableAsNoTracking
                                           join truckFamilyQuestionManagementItem in this._truckFamilyQuestionManagementRepository.TableAsNoTracking
                                               on truckFamilyQuestionSetManagementItem.Id equals truckFamilyQuestionManagementItem.TruckFamilyQualityModuleQuestionSetId
                                           join truckModelItem in this._truckModelRepository.TableAsNoTracking
                                               on truckFamilyQuestionSetManagementItem.TruckFamily equals truckModelItem.TruckFamilyName
                                           join projectSheetItem in this._projectSheetRepository.TableAsNoTracking
                                               on truckModelItem.Id equals projectSheetItem.TruckModelId
                                           where
                                               projectSheetItem.ProjectNumber == projectNumber
                                               &&
                                               truckFamilyQuestionSetManagementItem.QualityModuleId == qualityModuleId
                                               &&
                                               truckFamilyQuestionManagementItem.IsActive
                                           orderby truckFamilyQuestionManagementItem.SequenceNumber
                                           select new
                                           {
                                               truckFamilyQuestionManagementItem = truckFamilyQuestionManagementItem,
                                               projectSheetItem = projectSheetItem
                                           }).ToList();

            if (truckFamilyQuestionSets.Count() == 0)
            {
                throw new Exception("Questions has not been setup for this truck family and quality module.");
            }

            // Ensure the above query returns result
            var truckFamilyQualityModuleQuestionSetId = truckFamilyQuestionSets.First().truckFamilyQuestionManagementItem.TruckFamilyQualityModuleQuestionSetId;
            var truckFamilyQuestionSetRanges = this._truckFamilyQualityModuleQuestionRangeRepository
                .TableAsNoTracking
                .Where(c =>
                    c.TruckFamilyQualityModuleQuestion.TruckFamilyQualityModuleQuestionSet.Id == truckFamilyQualityModuleQuestionSetId
                    &&
                    c.IsActive
                    ).ToList();

            ProjectSheetQualityModule projectSheetQualityModule = new ProjectSheetQualityModule()
            {
                CreatedBy = this._authenticationHelper.LoggedInUserID,
                CreatedDate = DateTime.Now,
                Id = Guid.NewGuid(),
                ProjectSheetId = truckFamilyQuestionSets.First().projectSheetItem.Id,
                QualityModuleId = qualityModuleId
            };

            this._projectSheetQualityModuleRepository.Insert(projectSheetQualityModule);

            var currentSequenceNumber = 0;
            foreach (var truckFamilyQuestionSetItem in truckFamilyQuestionSets)
            {
                var requiresRange = false;
                var truckFamilyQualityModuleQuestionRangeId = Guid.Empty;
                if (truckFamilyQuestionSetItem.truckFamilyQuestionManagementItem.QuestionType.Name.Contains("Range"))
                {
                    requiresRange = true;
                    if (truckFamilyQuestionSetItem.truckFamilyQuestionManagementItem.IsRangePerModel.Value)
                    {
                        truckFamilyQualityModuleQuestionRangeId = truckFamilyQuestionSetRanges.Where(c => c.IsActive
                        && c.TruckFamilyQualityModuleQuestionId == truckFamilyQuestionSetItem.truckFamilyQuestionManagementItem.Id
                        && c.TruckModelId == truckFamilyQuestionSetItem.projectSheetItem.TruckModelId
                        ).First().Id;
                    }
                    else
                    {
                        truckFamilyQualityModuleQuestionRangeId = truckFamilyQuestionSetRanges.Where(c => c.IsActive
                        && c.TruckFamilyQualityModuleQuestionId == truckFamilyQuestionSetItem.truckFamilyQuestionManagementItem.Id).First().Id;
                    }
                }

                ProjectSheetQualityModuleDetail projectSheetQualityModuleDetail = new ProjectSheetQualityModuleDetail()
                {
                    CreatedBy = this._authenticationHelper.LoggedInUserID,
                    CreatedDate = DateTime.Now,
                    Id = Guid.NewGuid(),
                    ProjectSheetQualityModuleId = projectSheetQualityModule.Id,
                    SequenceNumber = ++currentSequenceNumber,
                    TruckFamilyQualityModuleQuestionId = truckFamilyQuestionSetItem.truckFamilyQuestionManagementItem.Id,
                    TruckFamilyQualityModuleQuestionRangeId = requiresRange ? truckFamilyQualityModuleQuestionRangeId :
                        (Guid?)null
                };

                this._projectSheetQualityModuleDetailRepository.Insert(projectSheetQualityModuleDetail);
            }

            this._unitOfWork.Commit();

            return this.GetProjectSheetQualityModuleQuestions(projectNumber, qualityModuleId);
        }

        public ProcessSheetQualityModuleValidationDTO CanQuestionBeSkipped(Guid projectSheetQualityModuleDetailId)
        {
            var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.TableAsNoTracking.Where(c => c.Id == projectSheetQualityModuleDetailId).First();
            // Question can be skipped if the question has not been answered
            if (projectSheetQualityModuleDetail.QualityCheckResultId.HasValue)
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Question cannot be skipped because its already been answered."
                };
            }

            // Question cannot be skipped if the question has already been skipped
            if (projectSheetQualityModuleDetail.IsSkipped.HasValue && projectSheetQualityModuleDetail.IsSkipped.Value)
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Question cannot be skipped because its already skipped."
                };
            }

            return new ProcessSheetQualityModuleValidationDTO()
            {
                IsValid = true
            };
        }

        public ProjectSheetQualityModuleQuestionDTO GetQuestion(Guid projectSheetQualityModuleDetailId)
        {
            var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.TableAsNoTracking.Where(c => c.Id == projectSheetQualityModuleDetailId).Select(c => new
            {
                c.Id,
                c.ProjectSheetQualityModuleId
            }).First();

            var projectSheetQualityModuleDetails = this.GetProjectSheetQualityModuleDetailByProjectSheetQualityModuleId(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId).Where(c => c.Id == projectSheetQualityModuleDetailId).ToList();
            PopulatePicklistOptionsForQuestions(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId, projectSheetQualityModuleDetails);
            this.PopulateIssueImagesUrlForQuestions(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId, projectSheetQualityModuleDetails);
            return projectSheetQualityModuleDetails.First();
        }
        public ProjectSheetQualityModuleQuestionDTO MarkQuestionAsInRepair(Guid projectSheetQualityModuleDetailId, string comment)
        {
            var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.GetAllQueryable().Where(c => c.Id == projectSheetQualityModuleDetailId).First();
            projectSheetQualityModuleDetail.QualityRepairPersonId = this._authenticationHelper.LoggedInUserID;
            projectSheetQualityModuleDetail.RepairPersonAssignedDateTime = DateTime.Now;
            projectSheetQualityModuleDetail.ModifiedBy = this._authenticationHelper.LoggedInUserID;
            projectSheetQualityModuleDetail.ModifiedDate = DateTime.Now;
            projectSheetQualityModuleDetail.Comment = comment;

            this._projectSheetQualityModuleDetailRepository.Update(projectSheetQualityModuleDetail);
            this._unitOfWork.Commit();

            var projectSheetQualityModuleDetails = this.GetProjectSheetQualityModuleDetailByProjectSheetQualityModuleId(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId).Where(c => c.Id == projectSheetQualityModuleDetailId).ToList();
            PopulatePicklistOptionsForQuestions(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId, projectSheetQualityModuleDetails);
            this.PopulateIssueImagesUrlForQuestions(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId, projectSheetQualityModuleDetails);
            return projectSheetQualityModuleDetails.First();
        }

        public ProcessSheetQualityModuleValidationDTO CanQuestionBeMarkedAsInRepair(Guid projectSheetQualityModuleDetailId)
        {
            var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.TableAsNoTracking.Where(c => c.Id == projectSheetQualityModuleDetailId).First();
            // Question can be marked as in repair if the question has been answered as failed
            if (!projectSheetQualityModuleDetail.HadIssue.HasValue)
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Question cannot be marked as in repair because the question does not have any issue."
                };
            }

            // Question cannot be marked as in repair if the question has been fixed
            //if (projectSheetQualityModuleDetail.IsFixed.HasValue && projectSheetQualityModuleDetail.IsSkipped.HasValue && projectSheetQualityModuleDetail.IsSkipped.Value)
            if (projectSheetQualityModuleDetail.IsFixed.HasValue && projectSheetQualityModuleDetail.IsFixed.Value)
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Question cannot be marked as in repair because the question is already fixed."
                };
            }

            // Question cannot be marked as in repair if the question has been verified
            if (projectSheetQualityModuleDetail.IsVerified.HasValue && projectSheetQualityModuleDetail.IsVerified.Value)
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Question cannot be marked as in repair because the question is already verified."
                };
            }

            return new ProcessSheetQualityModuleValidationDTO()
            {
                IsValid = true
            };
        }
        public ProjectSheetQualityModuleQuestionDTO MarkQuestionAsFixed(Guid projectSheetQualityModuleDetailId, Guid adjustmentRootCauseId, string comment)
        {
            var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.GetAllQueryable().Where(c => c.Id == projectSheetQualityModuleDetailId).First();
            projectSheetQualityModuleDetail.QualityRepairPersonId = this._authenticationHelper.LoggedInUserID;
            projectSheetQualityModuleDetail.IsFixed = true;
            projectSheetQualityModuleDetail.FixedDateTime = DateTime.Now;
            projectSheetQualityModuleDetail.AdjustmentRootCauseId = adjustmentRootCauseId;
            projectSheetQualityModuleDetail.ModifiedBy = this._authenticationHelper.LoggedInUserID;
            projectSheetQualityModuleDetail.ModifiedDate = DateTime.Now;
            projectSheetQualityModuleDetail.Comment = comment;

            this._projectSheetQualityModuleDetailRepository.Update(projectSheetQualityModuleDetail);
            this._unitOfWork.Commit();

            var projectSheetQualityModuleDetails = this.GetProjectSheetQualityModuleDetailByProjectSheetQualityModuleId(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId).Where(c => c.Id == projectSheetQualityModuleDetailId).ToList();
            PopulatePicklistOptionsForQuestions(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId, projectSheetQualityModuleDetails);
            this.PopulateIssueImagesUrlForQuestions(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId, projectSheetQualityModuleDetails);
            return projectSheetQualityModuleDetails.First();
        }

        public ProcessSheetQualityModuleValidationDTO CanQuestionBeMarkedAsFixed(Guid projectSheetQualityModuleDetailId)
        {
            var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.TableAsNoTracking.Where(c => c.Id == projectSheetQualityModuleDetailId).First();
            // Question can be marked as fixed if the question is marked as in repair
            if (!projectSheetQualityModuleDetail.QualityRepairPersonId.HasValue)
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Question cannot be marked as fixed because its not in repair."
                };
            }

            // Question cannot be marked as fixed if the question is already marked as fixed
            if (projectSheetQualityModuleDetail.IsFixed.HasValue && projectSheetQualityModuleDetail.IsFixed.Value)
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Question cannot be marked as fixed because its already marked as fixed."
                };
            }
            return new ProcessSheetQualityModuleValidationDTO()
            {
                IsValid = true
            };
        }
        public ProcessSheetQualityModuleValidationDTO CanQuestionBeMarkedAsNotFixed(Guid projectSheetQualityModuleDetailId)
        {
            var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.TableAsNoTracking.Where(c => c.Id == projectSheetQualityModuleDetailId).First();

            // Question can be marked as not fixed if the question is marked as fixed
            if (!projectSheetQualityModuleDetail.IsFixed.HasValue
                || !projectSheetQualityModuleDetail.IsFixed.Value
                )
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Question cannot be marked as not fixed because its not marked as fixed."
                };
            }

            // Question cannot be marked as not fixed if the question is verified
            if (projectSheetQualityModuleDetail.IsVerified.HasValue && projectSheetQualityModuleDetail.IsVerified.Value)
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Question cannot be marked as not fixed because its already been verified."
                };
            }

            return new ProcessSheetQualityModuleValidationDTO()
            {
                IsValid = true
            };
        }

        public ProjectSheetQualityModuleQuestionDTO MarkQuestionAsNotFixed(Guid projectSheetQualityModuleDetailId, string comment)
        {
            var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.GetAllQueryable().Where(c => c.Id == projectSheetQualityModuleDetailId).First();
            projectSheetQualityModuleDetail.IsFixed = false;
            projectSheetQualityModuleDetail.FixedDateTime = null;
            projectSheetQualityModuleDetail.AdjustmentRootCauseId = null;
            projectSheetQualityModuleDetail.ModifiedBy = this._authenticationHelper.LoggedInUserID;
            projectSheetQualityModuleDetail.ModifiedDate = DateTime.Now;
            //projectSheetQualityModuleDetail.Comment = comment;

            projectSheetQualityModuleDetail.Comment = projectSheetQualityModuleDetail.Comment + System.Environment.NewLine + "------ Repair Not Fixed -------" + System.Environment.NewLine + comment;

            // Change CheckIn Status
            //projectSheetQualityModuleDetail.QualityRepairPersonId = null;
            //projectSheetQualityModuleDetail.RepairPersonAssignedDateTime = null;

            this._projectSheetQualityModuleDetailRepository.Update(projectSheetQualityModuleDetail);
            this._unitOfWork.Commit();

            var projectSheetQualityModuleDetails = this.GetProjectSheetQualityModuleDetailByProjectSheetQualityModuleId(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId).Where(c => c.Id == projectSheetQualityModuleDetailId).ToList();
            var projectSheetQualityModule = this._projectSheetQualityModuleRepository.GetAllQueryable().FirstOrDefault(x => x.Id == projectSheetQualityModuleDetail.ProjectSheetQualityModuleId);
            var projectSheet = this._projectSheetRepository.GetAllQueryable().FirstOrDefault(x => x.Id == projectSheetQualityModule.ProjectSheetId);

            var station = this._stationService.GetById((Guid)projectSheet.CurrentStationId);
            var processingStage = station.ProcessingStage.Name;

            PopulatePicklistOptionsForQuestions(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId, projectSheetQualityModuleDetails);
            this.PopulateIssueImagesUrlForQuestions(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId, projectSheetQualityModuleDetails);
            var broadCastingData = this._stationService.PreparedDataForBroadCastingDailyProductionStatus(projectSheetQualityModule.ProjectSheetId);
            this._stationService.BroadCastDailyProductionStatus(processingStage, broadCastingData, projectSheet);
            return projectSheetQualityModuleDetails.First();
        }


        public ProcessSheetQualityModuleValidationDTO CanQuestionBeMarkedAsVerified(Guid projectSheetQualityModuleDetailId)
        {
            var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.TableAsNoTracking.Where(c => c.Id == projectSheetQualityModuleDetailId).First();
            // Question can be marked as verified if the question is marked as fixed
            if (!(projectSheetQualityModuleDetail.IsFixed.HasValue
                && projectSheetQualityModuleDetail.IsFixed.Value
                ))
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Question cannot be marked as verified because its not marked as fixed."
                };
            }

            // Question cannot be marked as verified if the question is already marked as verified
            if (projectSheetQualityModuleDetail.IsVerified.HasValue && projectSheetQualityModuleDetail.IsVerified.Value)
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Question cannot be marked as verified because its already marked as verified."
                };
            }

            return new ProcessSheetQualityModuleValidationDTO()
            {
                IsValid = true
            };
        }

        public ProcessSheetQualityModuleValidationDTO CanQuestionBeMovedToCheckAtFinal(Guid projectSheetQualityModuleDetailId)
        {
            var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.TableAsNoTracking.Where(c => c.Id == projectSheetQualityModuleDetailId).First();

            if (projectSheetQualityModuleDetail.MovedToCheckInAtFinal.HasValue && projectSheetQualityModuleDetail.MovedToCheckInAtFinal == true)
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Question cannot be moved to check at final because it is already moved as check at final."
                };
            }

            if (!projectSheetQualityModuleDetail.AllowCheckInAtFinal)
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Question cannot be moved to check at final because its not allowed to be marked as check at final."
                };
            }

            return new ProcessSheetQualityModuleValidationDTO()
            {
                IsValid = true
            };
        }
        public string GetCurrentStation(Guid projectSheetId)
        {
            var projectSheet = _projectSheetService.GetById(projectSheetId);
            var currentStationId = projectSheet.CurrentStationId;
            var stationService = _stationService.GetById((Guid)currentStationId);
            var processingStage = stationService.ProcessingStage.Name;
            return processingStage;
        }

        public ProcessSheetQualityModuleReturnToAdjustValidationDTO CanUpdateReturnToAdjust(Guid projectSheetQualityModuleId)
        {
            var projectSheetQualityModule = this._projectSheetQualityModuleRepository.TableAsNoTracking.Where(c => c.Id == projectSheetQualityModuleId).First();

            var qualityModule = _qualityModuleService.GetById(projectSheetQualityModule.QualityModuleId);

            var projectSheetQualityModuleReturnToAdjust = _projectSheetQualityModuleReturnToAdjustRepository.TableAsNoTracking.FirstOrDefault(c => c.ProjectSheetQualityModuleId == projectSheetQualityModule.Id);

            //var currentStation = GetCurrentStation(projectSheetQualityModule.ProjectSheetId);

            //if (currentStation != "Adjustment Station")
            //{
            //    return new ProcessSheetQualityModuleReturnToAdjustValidationDTO()
            //    {
            //        IsValid = false,
            //        ValidationMessage = "Question cannot be return to adjust becase current station is not adjustment station"
            //    };
            //}

            if (projectSheetQualityModuleReturnToAdjust != null)
            {
                if (projectSheetQualityModuleReturnToAdjust.IsReturnedToAdjust && !projectSheetQualityModuleReturnToAdjust.IsSentBackToRecheck)
                {
                    return new ProcessSheetQualityModuleReturnToAdjustValidationDTO()
                    {
                        IsValid = false,
                        ValidationMessage = "Cannot return to adjust"
                    };
                }
            }


            if (qualityModule.Name != "Quality Module1")
            {
                return new ProcessSheetQualityModuleReturnToAdjustValidationDTO()
                {
                    IsValid = true,
                    ValidationMessage = "Return to adjust only allow for QA Offline Module"
                };
            }
            return new ProcessSheetQualityModuleReturnToAdjustValidationDTO()
            {
                IsValid = true
            };
        }
        public ProcessSheetQualityModuleReturnToAdjustValidationDTO CanReturnToAdjust(Guid projectSheetQualityModuleId)
        {
            var projectSheetQualityModule = this._projectSheetQualityModuleRepository.TableAsNoTracking.Where(c => c.Id == projectSheetQualityModuleId).First();

            var qualityModule = _qualityModuleService.GetById(projectSheetQualityModule.QualityModuleId);

            var projectSheetQualityModuleReturnToAdjust = _projectSheetQualityModuleReturnToAdjustRepository.TableAsNoTracking.FirstOrDefault(c => c.ProjectSheetQualityModuleId == projectSheetQualityModule.Id);
                                   
            if(projectSheetQualityModule.FinalApprovalDoneBy.HasValue)
            {
                return new ProcessSheetQualityModuleReturnToAdjustValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Cannot return to adjust as QA Offline is approved."
                };
            }

            if (projectSheetQualityModuleReturnToAdjust != null)
            {
                if (projectSheetQualityModuleReturnToAdjust.IsReturnedToAdjust && !projectSheetQualityModuleReturnToAdjust.IsSentBackToRecheck)
                {
                    return new ProcessSheetQualityModuleReturnToAdjustValidationDTO()
                    {
                        IsValid = false,
                        ValidationMessage = "Cannot return to adjust as its already returned to adjust."
                    };
                }
            }


            if (qualityModule.Name != "Quality Module1")
            {

                return new ProcessSheetQualityModuleReturnToAdjustValidationDTO()
                {
                    IsValid = true,
                    ValidationMessage = "return to adjust only allow for QA Offline Module"
                };
            }
            return new ProcessSheetQualityModuleReturnToAdjustValidationDTO()
            {
                IsValid = true
            };
        }


        public ProcessSheetQualityModuleReturnToAdjustValidationDTO CanSendBackToRecheck(Guid projectSheetQualityModuleId)
        {
            var projectSheetQualityModule = this._projectSheetQualityModuleRepository.TableAsNoTracking.Where(c => c.Id == projectSheetQualityModuleId).First();

            var qualityModule = _qualityModuleService.GetById(projectSheetQualityModule.QualityModuleId);

            var projectSheetQualityModuleReturnToAdjust = _projectSheetQualityModuleReturnToAdjustRepository.TableAsNoTracking.FirstOrDefault(c => c.ProjectSheetQualityModuleId == projectSheetQualityModule.Id);

            //var currentStation = GetCurrentStation(projectSheetQualityModule.ProjectSheetId);

            //if (currentStation != "AdjStation")
            //{
            //    return new ProcessSheetQualityModuleReturnToAdjustValidationDTO()
            //    {
            //        IsValid = false,
            //        ValidationMessage = "Question cannot be return to adjust becase current station is not adjustment station"
            //    };
            //}

            if(projectSheetQualityModuleReturnToAdjust == null)
            {
                return new ProcessSheetQualityModuleReturnToAdjustValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Return to adjust has not been requested."
                };
            }

            if (projectSheetQualityModuleReturnToAdjust.IsReturnedToAdjust && projectSheetQualityModuleReturnToAdjust.IsSentBackToRecheck)
            {
                return new ProcessSheetQualityModuleReturnToAdjustValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Cannot send back to recheck"
                };
            }

            if (qualityModule.Name != "Quality Module1")
            {

                return new ProcessSheetQualityModuleReturnToAdjustValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Send back to recheck is only allow for QA Offline Module"
                };
            }
            return new ProcessSheetQualityModuleReturnToAdjustValidationDTO()
            {
                IsValid = true
            };
        }

        public void ReturnToAdjust(Guid projectSheetQualityModuleId)
        {
            var projectSheetQualityModuleReturnToAdjust = _projectSheetQualityModuleReturnToAdjustRepository.GetAllQueryable().FirstOrDefault(c => c.ProjectSheetQualityModuleId == projectSheetQualityModuleId);
            var projectSheetQualityModuleReturnToAdjustCount = _projectSheetQualityModuleReturnToAdjustCountRepository.GetAllQueryable().FirstOrDefault(x => x.ProjectSheetQualityModuleId == projectSheetQualityModuleId);
            if (projectSheetQualityModuleReturnToAdjust == null)
            {
                projectSheetQualityModuleReturnToAdjust = new ProjectSheetQualityModuleReturnToAdjust();
                projectSheetQualityModuleReturnToAdjust.Id = Guid.NewGuid();
                projectSheetQualityModuleReturnToAdjust.IsReturnedToAdjust = true;
                projectSheetQualityModuleReturnToAdjust.ProjectSheetQualityModuleId = projectSheetQualityModuleId;
                projectSheetQualityModuleReturnToAdjust.ReturnedToAdjustSentById = this._authenticationHelper.LoggedInUserID;
                projectSheetQualityModuleReturnToAdjust.ReturnedToAdjustSentDateTime = DateTime.Now;

                projectSheetQualityModuleReturnToAdjust.IsSentBackToRecheck = false;
                projectSheetQualityModuleReturnToAdjust.SentBackToRecheckById = null;
                projectSheetQualityModuleReturnToAdjust.SentBackToRecheckDateTime = null;
                projectSheetQualityModuleReturnToAdjust.CreatedDate = DateTime.Now;
                projectSheetQualityModuleReturnToAdjust.CreatedBy = this._authenticationHelper.LoggedInUserID;
                projectSheetQualityModuleReturnToAdjust.ModifiedBy = this._authenticationHelper.LoggedInUserID;
                projectSheetQualityModuleReturnToAdjust.ModifiedDate = DateTime.Now;

                _projectSheetQualityModuleReturnToAdjustRepository.Insert(projectSheetQualityModuleReturnToAdjust);


                projectSheetQualityModuleReturnToAdjustCount = new ProjectSheetQualityModuleReturnToAdjustCount();
                projectSheetQualityModuleReturnToAdjustCount.Id = Guid.NewGuid();
                projectSheetQualityModuleReturnToAdjustCount.ProjectSheetQualityModuleId = projectSheetQualityModuleId;
                projectSheetQualityModuleReturnToAdjustCount.Count = 1;
                projectSheetQualityModuleReturnToAdjustCount.CreatedDate = DateTime.Now;
                projectSheetQualityModuleReturnToAdjustCount.CreatedBy = this._authenticationHelper.LoggedInUserID;
                projectSheetQualityModuleReturnToAdjustCount.ModifiedBy = this._authenticationHelper.LoggedInUserID;
                projectSheetQualityModuleReturnToAdjustCount.ModifiedDate = DateTime.Now;

                _projectSheetQualityModuleReturnToAdjustCountRepository.Insert(projectSheetQualityModuleReturnToAdjustCount);
            }
            else
            {
                projectSheetQualityModuleReturnToAdjust.IsReturnedToAdjust = true;
                projectSheetQualityModuleReturnToAdjust.ProjectSheetQualityModuleId = projectSheetQualityModuleId;
                projectSheetQualityModuleReturnToAdjust.ReturnedToAdjustSentById = this._authenticationHelper.LoggedInUserID;
                projectSheetQualityModuleReturnToAdjust.ReturnedToAdjustSentDateTime = DateTime.Now;
                projectSheetQualityModuleReturnToAdjust.IsSentBackToRecheck = false;
                projectSheetQualityModuleReturnToAdjust.SentBackToRecheckById = null;
                projectSheetQualityModuleReturnToAdjust.SentBackToRecheckDateTime = null;
                projectSheetQualityModuleReturnToAdjust.ModifiedBy = this._authenticationHelper.LoggedInUserID;
                projectSheetQualityModuleReturnToAdjust.ModifiedDate = DateTime.Now;

                _projectSheetQualityModuleReturnToAdjustRepository.Update(projectSheetQualityModuleReturnToAdjust);


                projectSheetQualityModuleReturnToAdjustCount.Count = projectSheetQualityModuleReturnToAdjustCount.Count + 1;
                projectSheetQualityModuleReturnToAdjustCount.ModifiedBy = this._authenticationHelper.LoggedInUserID;
                projectSheetQualityModuleReturnToAdjustCount.ModifiedDate = DateTime.Now;

                _projectSheetQualityModuleReturnToAdjustCountRepository.Update(projectSheetQualityModuleReturnToAdjustCount);

            }

            this._unitOfWork.Commit();
        }


        public void SendBackToRecheck(Guid projectSheetQualityModuleId)
        {
            var projectSheetQualityModuleReturnToAdjust = _projectSheetQualityModuleReturnToAdjustRepository.GetAllQueryable().FirstOrDefault(c => c.ProjectSheetQualityModuleId == projectSheetQualityModuleId);
           // var projectSheetQualityModuleReturnToAdjustCount = _projectSheetQualityModuleReturnToAdjustCountRepository.TableAsNoTracking.FirstOrDefault(x => x.ProjectSheetQualityModuleId == projectSheetQualityModuleId);
            if (projectSheetQualityModuleReturnToAdjust != null)
            {
                projectSheetQualityModuleReturnToAdjust.IsSentBackToRecheck = true;
                projectSheetQualityModuleReturnToAdjust.SentBackToRecheckById = this._authenticationHelper.LoggedInUserID; ;
                projectSheetQualityModuleReturnToAdjust.SentBackToRecheckDateTime = DateTime.Now;
                projectSheetQualityModuleReturnToAdjust.CreatedDate = DateTime.Now;
                projectSheetQualityModuleReturnToAdjust.CreatedBy = this._authenticationHelper.LoggedInUserID;
                projectSheetQualityModuleReturnToAdjust.ModifiedBy = this._authenticationHelper.LoggedInUserID;
                projectSheetQualityModuleReturnToAdjust.ModifiedDate = DateTime.Now;

                _projectSheetQualityModuleReturnToAdjustRepository.Update(projectSheetQualityModuleReturnToAdjust);
                this._unitOfWork.Commit();
            }

        }

        public QualityModuleReturnToAdjustStatusDTO GetReturnToAdjustStatus(string projectNumber, Guid qualityModuleId)
        {
            var qualityModuleReturnToAdjustStatusDTO = new QualityModuleReturnToAdjustStatusDTO()
            {
                IsReturnedToAdjust = false,
                IsSentBackToRecheck = false
            };

            var _projectSheetQualityModuleReturnToAdjust = (from projectSheetQualityModule in this._projectSheetQualityModuleRepository.TableAsNoTracking
                                                           join projectSheetQualityModuleReturnToAdjust in
                                                           this._projectSheetQualityModuleReturnToAdjustRepository.TableAsNoTracking on projectSheetQualityModule.Id equals projectSheetQualityModuleReturnToAdjust.ProjectSheetQualityModuleId
                                                           where
                                                           projectSheetQualityModule.QualityModuleId == qualityModuleId
                                                           &&
                                                           projectSheetQualityModule.ProjectSheet.ProjectNumber == projectNumber
                                                           select new
                                                           {
                                                               projectSheetQualityModuleReturnToAdjust.IsReturnedToAdjust,
                                                               projectSheetQualityModuleReturnToAdjust.IsSentBackToRecheck

                                                           }).FirstOrDefault();


            if (_projectSheetQualityModuleReturnToAdjust != null)
            {
                qualityModuleReturnToAdjustStatusDTO.IsReturnedToAdjust = _projectSheetQualityModuleReturnToAdjust.IsReturnedToAdjust;
                qualityModuleReturnToAdjustStatusDTO.IsSentBackToRecheck = _projectSheetQualityModuleReturnToAdjust.IsSentBackToRecheck;
            }

            return qualityModuleReturnToAdjustStatusDTO;
        }


        public void SendBackToRecheckOnApprove(Guid projectSheetQualityModuleId)
        {
            var projectSheetQualityModuleReturnToAdjust = _projectSheetQualityModuleReturnToAdjustRepository.TableAsNoTracking.FirstOrDefault(c => c.ProjectSheetQualityModuleId == projectSheetQualityModuleId);
            if (projectSheetQualityModuleReturnToAdjust != null)
            {
                projectSheetQualityModuleReturnToAdjust.IsSentBackToRecheck = true;
                projectSheetQualityModuleReturnToAdjust.SentBackToRecheckById = this._authenticationHelper.LoggedInUserID; ;
                projectSheetQualityModuleReturnToAdjust.SentBackToRecheckDateTime = DateTime.Now;
                projectSheetQualityModuleReturnToAdjust.CreatedDate = DateTime.Now;
                projectSheetQualityModuleReturnToAdjust.CreatedBy = this._authenticationHelper.LoggedInUserID;
                projectSheetQualityModuleReturnToAdjust.ModifiedBy = this._authenticationHelper.LoggedInUserID;
                projectSheetQualityModuleReturnToAdjust.ModifiedDate = DateTime.Now;

                _projectSheetQualityModuleReturnToAdjustRepository.Update(projectSheetQualityModuleReturnToAdjust);
                this._unitOfWork.Commit();
            }
        }

        public ProjectSheetQualityModuleQuestionDTO MarkQuestionAsVerified(Guid projectSheetQualityModuleDetailId, string comment, decimal? enteredValue, List<Guid> picklistIds)
        {
            var qualityCheckResults = this._qualityCheckResultRepository.TableAsNoTracking.ToList();

            var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.GetAllQueryable().Where(c => c.Id == projectSheetQualityModuleDetailId).First();
            projectSheetQualityModuleDetail.IsVerified = true;
            projectSheetQualityModuleDetail.VerifiedDateTime = DateTime.Now;
            projectSheetQualityModuleDetail.VerifiedById = this._authenticationHelper.LoggedInUserID;
            projectSheetQualityModuleDetail.QualityCheckResultId = qualityCheckResults.Where(c => c.Name == QualityCheckResultConstants.PASSED).First().Id;
            projectSheetQualityModuleDetail.Comment = comment;

            projectSheetQualityModuleDetail.ModifiedBy = this._authenticationHelper.LoggedInUserID;
            projectSheetQualityModuleDetail.ModifiedDate = DateTime.Now;

            // set value by question type
            if (projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestion.QuestionType.Name == ManufacturingInformationSystem.Entities.Constants.QuestionTypeConstants.PASSFAIL)
            {

            }

            if (projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestion.QuestionType.Name == ManufacturingInformationSystem.Entities.Constants.QuestionTypeConstants.PASSFAIL_WITH_PICKLIST)
            {
                var projectSheetQualityModuleDetailPickLists = this._projectSheetQualityModuleDetailPickListRepository.GetAllQueryable().Where(c => c.ProjectSheetQualityModuleDetailId == projectSheetQualityModuleDetail.Id).ToList();
                foreach (var projectSheetQualityModuleDetailPickList in projectSheetQualityModuleDetailPickLists)
                {
                    this._projectSheetQualityModuleDetailPickListRepository.Delete(projectSheetQualityModuleDetailPickList.Id);
                }

                if (picklistIds != null)
                {
                    foreach (var pickListId in picklistIds)
                    {
                        var projectSheetQualityModuleDetailPickList = new ProjectSheetQualityModuleDetailPickList();
                        projectSheetQualityModuleDetailPickList.CreatedBy = this._authenticationHelper.LoggedInUserID;
                        projectSheetQualityModuleDetailPickList.CreatedDate = DateTime.Now;
                        projectSheetQualityModuleDetailPickList.Id = Guid.NewGuid();
                        projectSheetQualityModuleDetailPickList.PickListId = pickListId;
                        projectSheetQualityModuleDetailPickList.ProjectSheetQualityModuleDetailId = projectSheetQualityModuleDetail.Id;
                        this._projectSheetQualityModuleDetailPickListRepository.Insert(projectSheetQualityModuleDetailPickList);
                    }
                }
            }

            if (projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestion.QuestionType.Name == ManufacturingInformationSystem.Entities.Constants.QuestionTypeConstants.PASSFAIL_WITH_INPUT_BOX)
            {
                projectSheetQualityModuleDetail.InputValue = enteredValue;
            }

            if (projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestion.QuestionType.Name == ManufacturingInformationSystem.Entities.Constants.QuestionTypeConstants.INPUT_VALUE_WITH_RANGE)
            {
                var upperLimit = projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestionRange.UpperLimit;
                var lowerLimit = projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestionRange.LowerLimit;

                if (enteredValue.Value >= lowerLimit && enteredValue.Value <= upperLimit)
                {
                    projectSheetQualityModuleDetail.InputValue = enteredValue;
                }
                else
                {
                    throw new Exception("New values do not fall between lower and upper limit.");
                }
            }

            this._projectSheetQualityModuleDetailRepository.Update(projectSheetQualityModuleDetail);
            this._unitOfWork.Commit();

            var projectSheetQualityModuleDetails = this.GetProjectSheetQualityModuleDetailByProjectSheetQualityModuleId(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId).Where(c => c.Id == projectSheetQualityModuleDetailId).ToList();
            PopulatePicklistOptionsForQuestions(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId, projectSheetQualityModuleDetails);
            this.PopulateIssueImagesUrlForQuestions(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId, projectSheetQualityModuleDetails);
            return projectSheetQualityModuleDetails.First();
        }

        public ProjectSheetQualityModuleQuestionDTO MarkAsCheckAtFinalQuestion(Guid projectSheetQualityModuleDetailId, string comment, decimal? enteredValue, List<Guid> picklistIds)
        {
            var qualityCheckResults = this._qualityCheckResultRepository.TableAsNoTracking.ToList();

            var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.GetAllQueryable().Where(c => c.Id == projectSheetQualityModuleDetailId).First();
            //projectSheetQualityModuleDetail.AllowCheckInAtFinal = true;
            projectSheetQualityModuleDetail.MovedToCheckInAtFinal = true;
            projectSheetQualityModuleDetail.MovedToCheckInAtFinalById = this._authenticationHelper.LoggedInUserID;
            projectSheetQualityModuleDetail.MovedToCheckInAtFinalDateTime = DateTime.Now;
            projectSheetQualityModuleDetail.VerifiedById = this._authenticationHelper.LoggedInUserID;
            projectSheetQualityModuleDetail.QualityCheckResultId = qualityCheckResults.Where(c => c.Name == QualityCheckResultConstants.PASSED).First().Id;
            projectSheetQualityModuleDetail.Comment = comment;

            projectSheetQualityModuleDetail.ModifiedBy = this._authenticationHelper.LoggedInUserID;
            projectSheetQualityModuleDetail.ModifiedDate = DateTime.Now;

            // set value by question type
            if (projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestion.QuestionType.Name == ManufacturingInformationSystem.Entities.Constants.QuestionTypeConstants.PASSFAIL)
            {

            }

            if (projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestion.QuestionType.Name == ManufacturingInformationSystem.Entities.Constants.QuestionTypeConstants.PASSFAIL_WITH_PICKLIST)
            {
                var projectSheetQualityModuleDetailPickLists = this._projectSheetQualityModuleDetailPickListRepository.GetAllQueryable().Where(c => c.ProjectSheetQualityModuleDetailId == projectSheetQualityModuleDetail.Id).ToList();
                foreach (var projectSheetQualityModuleDetailPickList in projectSheetQualityModuleDetailPickLists)
                {
                    this._projectSheetQualityModuleDetailPickListRepository.Delete(projectSheetQualityModuleDetailPickList.Id);
                }

                if (picklistIds != null)
                {
                    foreach (var pickListId in picklistIds)
                    {
                        var projectSheetQualityModuleDetailPickList = new ProjectSheetQualityModuleDetailPickList();
                        projectSheetQualityModuleDetailPickList.CreatedBy = this._authenticationHelper.LoggedInUserID;
                        projectSheetQualityModuleDetailPickList.CreatedDate = DateTime.Now;
                        projectSheetQualityModuleDetailPickList.Id = Guid.NewGuid();
                        projectSheetQualityModuleDetailPickList.PickListId = pickListId;
                        projectSheetQualityModuleDetailPickList.ProjectSheetQualityModuleDetailId = projectSheetQualityModuleDetail.Id;
                        this._projectSheetQualityModuleDetailPickListRepository.Insert(projectSheetQualityModuleDetailPickList);
                    }
                }
            }

            if (projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestion.QuestionType.Name == ManufacturingInformationSystem.Entities.Constants.QuestionTypeConstants.PASSFAIL_WITH_INPUT_BOX)
            {
                projectSheetQualityModuleDetail.InputValue = enteredValue;
            }

            if (projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestion.QuestionType.Name == ManufacturingInformationSystem.Entities.Constants.QuestionTypeConstants.INPUT_VALUE_WITH_RANGE)
            {
                var upperLimit = projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestionRange.UpperLimit;
                var lowerLimit = projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestionRange.LowerLimit;

                if (enteredValue.Value >= lowerLimit && enteredValue.Value <= upperLimit)
                {
                    projectSheetQualityModuleDetail.InputValue = enteredValue;
                }
                else
                {
                    throw new Exception("New values do not fall between lower and upper limit.");
                }
            }

            this._projectSheetQualityModuleDetailRepository.Update(projectSheetQualityModuleDetail);
            this._unitOfWork.Commit();

            var projectSheetQualityModuleDetails = this.GetProjectSheetQualityModuleDetailByProjectSheetQualityModuleId(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId).Where(c => c.Id == projectSheetQualityModuleDetailId).ToList();
            PopulatePicklistOptionsForQuestions(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId, projectSheetQualityModuleDetails);
            this.PopulateIssueImagesUrlForQuestions(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId, projectSheetQualityModuleDetails);
            return projectSheetQualityModuleDetails.First();
        }

        public ProcessSheetQualityModuleValidationDTO CanQuestionBeMarkedAsNotVerified(Guid projectSheetQualityModuleDetailId)
        {
            var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.TableAsNoTracking.Where(c => c.Id == projectSheetQualityModuleDetailId).First();

            //// Question can be marked as verified if the question is marked as fixed
            //if (!(projectSheetQualityModuleDetail.IsFixed.HasValue
            //    && projectSheetQualityModuleDetail.IsFixed.Value
            //    ))
            //{
            //    return new ProcessSheetQualityModuleValidationDTO()
            //    {
            //        IsValid = false,
            //        ValidationMessage = "Question cannot be marked as Not verified because its not marked as fixed."
            //    };
            //}

            if (projectSheetQualityModuleDetail.IsVerified.HasValue == false)
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Question cannot be marked as not verified because its not verified yet."
                };
            }
            // Question cannot be marked as verified if the question is already marked as not verified
            if (projectSheetQualityModuleDetail.IsVerified.Value == false)
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Question cannot be marked as not verified because its already marked as not verified."
                };
            }

            return new ProcessSheetQualityModuleValidationDTO()
            {
                IsValid = true
            };
        }

        public ProcessSheetQualityModuleValidationDTO CanQuestionBeMarkedAsNotCheckAtFinal(Guid projectSheetQualityModuleDetailId)
        {
            var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.TableAsNoTracking.Where(c => c.Id == projectSheetQualityModuleDetailId).First();


            if (!projectSheetQualityModuleDetail.MovedToCheckInAtFinal.HasValue || projectSheetQualityModuleDetail.MovedToCheckInAtFinal.Value == false)
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Question cannot be marked as removed from check at final because its not mark as check at final yet."
                };
            }

            return new ProcessSheetQualityModuleValidationDTO()
            {
                IsValid = true
            };
        }

        public ProjectSheetQualityModuleQuestionDTO MarkQuestionAsNotVerified(Guid projectSheetQualityModuleDetailId)
        {

            var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.GetAllQueryable().Where(c => c.Id == projectSheetQualityModuleDetailId).First();


            projectSheetQualityModuleDetail.IsVerified = false;
            projectSheetQualityModuleDetail.VerifiedDateTime = null;
            projectSheetQualityModuleDetail.InputValue = null;
            // projectSheetQualityModuleDetail.VerifiedById = this._authenticationHelper.LoggedInUserID;
            //projectSheetQualityModuleDetail.QualityCheckResultId = qualityCheckResults.Where(c => c.Name == QualityCheckResultConstants.PASSED).First().Id;

            //projectSheetQualityModuleDetail.IsFixed = false;
            //projectSheetQualityModuleDetail.FixedDateTime = null;

            projectSheetQualityModuleDetail.ModifiedBy = this._authenticationHelper.LoggedInUserID;
            projectSheetQualityModuleDetail.ModifiedDate = DateTime.Now;


            this._projectSheetQualityModuleDetailRepository.Update(projectSheetQualityModuleDetail);
            this._unitOfWork.Commit();

            var projectSheetQualityModuleDetails = this.GetProjectSheetQualityModuleDetailByProjectSheetQualityModuleId(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId).Where(c => c.Id == projectSheetQualityModuleDetailId).ToList();
            PopulateIssueImagesUrlForQuestions(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId, projectSheetQualityModuleDetails);
            PopulatePicklistOptionsForQuestions(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId, projectSheetQualityModuleDetails);
            return projectSheetQualityModuleDetails.First();
        }

        public ProjectSheetQualityModuleQuestionDTO MarkQuestionAsNotCheckAtFinal(Guid projectSheetQualityModuleDetailId)
        {

            var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.GetAllQueryable().Where(c => c.Id == projectSheetQualityModuleDetailId).First();


            projectSheetQualityModuleDetail.MovedToCheckInAtFinal = false;
            projectSheetQualityModuleDetail.MovedToCheckInAtFinalDateTime = DateTime.Now;
            projectSheetQualityModuleDetail.MovedToCheckInAtFinalById = this._authenticationHelper.LoggedInUserID;

            projectSheetQualityModuleDetail.ModifiedBy = this._authenticationHelper.LoggedInUserID;
            projectSheetQualityModuleDetail.ModifiedDate = DateTime.Now;

            this._projectSheetQualityModuleDetailRepository.Update(projectSheetQualityModuleDetail);
            this._unitOfWork.Commit();

            var projectSheetQualityModuleDetails = this.GetProjectSheetQualityModuleDetailByProjectSheetQualityModuleId(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId).Where(c => c.Id == projectSheetQualityModuleDetailId).ToList();
            PopulateIssueImagesUrlForQuestions(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId, projectSheetQualityModuleDetails);
            PopulatePicklistOptionsForQuestions(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId, projectSheetQualityModuleDetails);
            return projectSheetQualityModuleDetails.First();
        }

        public ProcessSheetQualityModuleValidationDTO CanQualityProcessBeApproved(Guid projectSheetQualityModuleId)
        {
            var qualityCheckResults = this._qualityCheckResultRepository.TableAsNoTracking.ToList();
            var passedQualityCheckResultId = qualityCheckResults.Where(c => c.Name == QualityCheckResultConstants.PASSED).First().Id;

            // Quality process can be approved if all the questions have passed
            if (this._projectSheetQualityModuleDetailRepository.TableAsNoTracking.Where(c => c.ProjectSheetQualityModuleId == projectSheetQualityModuleId
                 &&
                 (c.QualityCheckResultId != passedQualityCheckResultId)).Any())
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "There are still some questions which have not passed."
                };
            }

            // Quality process cannot be approved if it has already been approved
            if (this._projectSheetQualityModuleRepository.TableAsNoTracking.Where(c => c.Id == projectSheetQualityModuleId && c.FinalApprovalDoneBy.HasValue).Any())
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Cannot approve the quality module because it has already been approved."
                };
            }

            return new ProcessSheetQualityModuleValidationDTO()
            {
                IsValid = true
            };
        }

        public ProjectSheetQualityModuleDTO ApproveQualityProcess(Guid projectSheetQualityModuleId, Guid userId)
        {
            var projectSheetQualityModule = this._projectSheetQualityModuleRepository.GetAllQueryable().Where(c => c.Id == projectSheetQualityModuleId).First();
            projectSheetQualityModule.FinalApprovalDoneBy = this._authenticationHelper.LoggedInUserID; // need to modify after changing data type
            projectSheetQualityModule.FinalApprovalDoneDateTime = DateTime.Now;
            projectSheetQualityModule.ModifiedBy = this._authenticationHelper.LoggedInUserID;
            projectSheetQualityModule.ModifiedDate = DateTime.Now;

            this._projectSheetQualityModuleRepository.Update(projectSheetQualityModule);
            this._unitOfWork.Commit();


            return this.GetProjectSheetQualityModuleQuestions(projectSheetQualityModule.ProjectSheet.ProjectNumber, projectSheetQualityModule.QualityModuleId);
        }
        public ProjectSheetQualityModuleDTO FinalApproveQualityProcess(Guid projectSheetQualityModuleId, Guid userId)
        {
            var projectSheetQualityModule = this._projectSheetQualityModuleRepository.GetAllQueryable().Where(c => c.Id == projectSheetQualityModuleId).First();
            //projectSheetQualityModule.FinalApprovalDoneBy = this._authenticationHelper.LoggedInUserID; // need to modify after changing data type
            //projectSheetQualityModule.FinalApprovalDoneDateTime = DateTime.Now;
            //projectSheetQualityModule.ModifiedBy = this._authenticationHelper.LoggedInUserID;
            //projectSheetQualityModule.ModifiedDate = DateTime.Now;

            //this._projectSheetQualityModuleRepository.Update(projectSheetQualityModule);
            //this._unitOfWork.Commit();


            return this.GetProjectSheetQualityModuleQuestions(projectSheetQualityModule.ProjectSheet.ProjectNumber, projectSheetQualityModule.QualityModuleId);
        }
        public ProjectSheetQualityModuleDTO FinalApproveQualityProcessComplete(Guid projectSheetQualityModuleId, Guid userId)
        {
            var projectSheetQualityModule = this._projectSheetQualityModuleRepository.GetAllQueryable().Where(c => c.Id == projectSheetQualityModuleId).First();
            //var projectSheet = this._projectSheetRepository.GetAllQueryable().Where(x => x.Id == projectSheetQualityModule.ProjectSheetId).FirstOrDefault();
           // projectSheet.IsFinalApprove = true;
            //projectSheetQualityModule.FinalApprovalDoneBy = this._authenticationHelper.LoggedInUserID; // need to modify after changing data type
            //projectSheetQualityModule.FinalApprovalDoneDateTime = DateTime.Now;
            //projectSheetQualityModule.ModifiedBy = this._authenticationHelper.LoggedInUserID;
            //projectSheetQualityModule.ModifiedDate = DateTime.Now;
            ////this._projectSheetRepository.Update(projectSheet);
            ////this._unitOfWork.Commit();
            //this._projectSheetQualityModuleRepository.Update(projectSheetQualityModule);
            //this._unitOfWork.Commit();


            return this.GetProjectSheetQualityModuleQuestions(projectSheetQualityModule.ProjectSheet.ProjectNumber, projectSheetQualityModule.QualityModuleId);
        }
        public bool IsAlreadyInCompleteScan(Guid ProjectSheetId)
        {
            var scanLog = _projectSheetStationScanLogRepository.GetAllQueryable()
                .Where(x => x.ProjectSheetId == ProjectSheetId && x.Station.ProcessingStage.Name == ProcessingStageConstants.COMPLETION_STATION)
                .OrderByDescending(cs => cs.ScannedDate).FirstOrDefault();
            if(scanLog != null)
            {
                return true;
            }
            else
            {
                return false;
            }
            
            

        }

        public void ScanTrigger(Guid projectSheetId, Guid userId)
        {
            var projectSheet = _projectSheetService.GetById(projectSheetId);
            var currentStationId = projectSheet.CurrentStationId;
            var stationService = _stationService.GetById((Guid)currentStationId);
            var processingStage = stationService.ProcessingStage.Name;
            var recheckStationId = GetRecheckStationId(projectSheetId);

            var adjustmentStation = _processingStageRepository.TableAsNoTracking.Where(x => x.Name == ProcessingStageConstants.ADJUSTMENT_STATION).FirstOrDefault();

            if (processingStage == ProcessingStageConstants.OFFLINE_STATION)
            {
                var adjustmentStationId = GetAdjustmentStationId(projectSheetId);
                var qaStationId = GetQaStationId(projectSheetId);
                _stationService.TriggerScan(qaStationId, projectSheetId, userId);
                _stationService.TriggerScan(adjustmentStationId, projectSheetId, userId);
                _stationService.TriggerScan(recheckStationId, projectSheetId, userId);
            }
            if (processingStage == ProcessingStageConstants.ADJUSTMENT_STATION)
            {
                _stationService.TriggerScan(recheckStationId, projectSheetId, userId);
            }
            if (processingStage == ProcessingStageConstants.QA_STATION)
            {
                var adjustmentStationId = GetAdjustmentStationId(projectSheetId);
                _stationService.TriggerScan(adjustmentStationId, projectSheetId, userId);
                _stationService.TriggerScan(recheckStationId, projectSheetId, userId);
            }
            //if(processingStage == ProcessingStageConstants.PAINT_STATION)
            //{
            //    var completeStationId = GetCompleteStationId(projectSheetId);
            //    _stationService.TriggerScan(completeStationId, projectSheetId, userId);
            //}
            //if(processingStage == ProcessingStageConstants.RECHECK_STATION)
            //{
            //    var completeStationId = GetCompleteStationId(projectSheetId);
            //    _stationService.TriggerScan(completeStationId, projectSheetId, userId);

            //}

        }
        public void ScanCompleteTrigger(Guid projectSheetId, Guid userId)
        {
            var projectSheet = _projectSheetService.GetById(projectSheetId);
            var currentStationId = projectSheet.CurrentStationId;
            var stationService = _stationService.GetById((Guid)currentStationId);
            var processingStage = stationService.ProcessingStage.Name;
            var recheckStationId = GetRecheckStationId(projectSheetId);

            var adjustmentStation = _processingStageRepository.TableAsNoTracking.Where(x => x.Name == ProcessingStageConstants.ADJUSTMENT_STATION).FirstOrDefault();

            if (processingStage == ProcessingStageConstants.OFFLINE_STATION)
            {
                var adjustmentStationId = GetAdjustmentStationId(projectSheetId);
                var qaStationId = GetQaStationId(projectSheetId);
                _stationService.TriggerScan(qaStationId, projectSheetId, userId);
                _stationService.TriggerScan(adjustmentStationId, projectSheetId, userId);
                _stationService.TriggerScan(recheckStationId, projectSheetId, userId);
            }
            if (processingStage == ProcessingStageConstants.ADJUSTMENT_STATION)
            {
                _stationService.TriggerScan(recheckStationId, projectSheetId, userId);
            }
            if (processingStage == ProcessingStageConstants.QA_STATION)
            {
                var adjustmentStationId = GetAdjustmentStationId(projectSheetId);
                _stationService.TriggerScan(adjustmentStationId, projectSheetId, userId);
                _stationService.TriggerScan(recheckStationId, projectSheetId, userId);
            }
            if (processingStage == ProcessingStageConstants.PAINT_STATION)
            {
                var completeStationId = GetCompleteStationId(projectSheetId);
                _stationService.TriggerScan(completeStationId, projectSheetId, userId);
            }
            if (processingStage == ProcessingStageConstants.RECHECK_STATION)
            {
                var completeStationId = GetCompleteStationId(projectSheetId);
                _stationService.TriggerScan(completeStationId, projectSheetId, userId);

            }

        }

        public void UndoScanTrigger(Guid projectSheetId, Guid userId)
        {
            var projectSheet = _projectSheetService.GetById(projectSheetId);
            var currentStationId = projectSheet.CurrentStationId;
            var stationService = _stationService.GetById((Guid)currentStationId);
            var processingStage = stationService.ProcessingStage.Name;
            var recheckStationId = GetRecheckStationId(projectSheetId);
            var adjustmentStationId = GetAdjustmentStationId(projectSheetId);

            var colorStatus = GetColorStatus((Guid)currentStationId, projectSheetId, stationService.ProcessingStageId);

            if (processingStage == ProcessingStageConstants.RECHECK_STATION && colorStatus == "status-orange")
            {
                var qaStationId = GetQaStationId(projectSheetId);
                _stationService.TriggerScan(recheckStationId, projectSheetId, userId);

            }
            if (processingStage == ProcessingStageConstants.PAINT_STATION && colorStatus == "status-orange")
            {
                var paintStationId = GetPaintStationId(projectSheetId);
                _stationService.TriggerScan(paintStationId, projectSheetId, userId);

            }
        }

        private string GetColorStatus(Guid currentStationId, Guid projectSheetId, Guid ProcessingStageId)
        {
            var data = (from projectSheetStationScanLog in _projectSheetStationScanLogRepository.GetAllQueryable()
                        join projectSheetStationScanSnapShot in _projectSheetStationScanSnapShotRepository.GetAllQueryable() on projectSheetStationScanLog.Id equals projectSheetStationScanSnapShot.ProjectSheetStationScanLogId
                        where projectSheetStationScanLog.ProjectSheetId == projectSheetId && projectSheetStationScanLog.StationId == currentStationId && projectSheetStationScanSnapShot.ProcessingStageId == ProcessingStageId
                        select new
                        {
                            colorstatus = projectSheetStationScanSnapShot.ScanStatus.ColorCode,
                            ScanDate = projectSheetStationScanLog.ScannedDate,

                        }).OrderByDescending(x => x.ScanDate);

            return data.FirstOrDefault().colorstatus;
        }

        private Guid GetRecheckStationId(Guid ProjectSheetId)
        {
            var projectSheet = _projectSheetService.GetById(ProjectSheetId);
            var barCode = projectSheet.BarcodeNumber; //HV-208858

            var truckModel = _truckModelService.GetById(projectSheet.TruckModelId);
            var truckModelCategory = _truckMCService.GetAllCategory();
            var assemblyLine = truckModelCategory.Where(x => x.Id == truckModel.TruckModelCategoryId);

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

        private Guid GetPaintStationId(Guid ProjectSheetId)
        {
            var projectSheet = _projectSheetService.GetById(ProjectSheetId);
            var barCode = projectSheet.BarcodeNumber; //HV-208858

            var truckModel = _truckModelService.GetById(projectSheet.TruckModelId);
            var truckModelCategory = _truckMCService.GetAllCategory();
            var assemblyLine = truckModelCategory.Where(x => x.Id == truckModel.TruckModelCategoryId);

            var assemblyCode = barCode.Substring(0, barCode.IndexOf("-")); //HV

            var station = _stationService.GetAllStation();

            var paintStation = new Station();
            if (assemblyCode == "HV")
            {
                paintStation = station.Where(x => x.Name == "HV-PaintStation").FirstOrDefault();
            }
            else if (assemblyCode == "LV")
            {
                paintStation = station.Where(x => x.Name == "LV-PaintStation").FirstOrDefault();
            }
            else
            {
                paintStation = station.Where(x => x.Name == "CL3-PaintStation").FirstOrDefault();
            }

            return paintStation.Id;

        }
        public Guid GetCompleteStationId(Guid ProjectSheetId)
        {
            var projectSheet = _projectSheetService.GetById(ProjectSheetId);
            var barCode = projectSheet.BarcodeNumber; //HV-208858

            var truckModel = _truckModelService.GetById(projectSheet.TruckModelId);
            var truckModelCategory = _truckMCService.GetAllCategory();
            var assemblyLine = truckModelCategory.Where(x => x.Id == truckModel.TruckModelCategoryId);

            var assemblyCode = barCode.Substring(0, barCode.IndexOf("-")); //HV

            var station = _stationService.GetAllStation();

            var completeStation = new Station();
            if (assemblyCode == "HV")
            {
                completeStation = station.Where(x => x.Name == "HV-Completion").FirstOrDefault();
            }
            else if (assemblyCode == "LV")
            {
                completeStation = station.Where(x => x.Name == "LV-Completion").FirstOrDefault();
            }
            else
            {
                completeStation = station.Where(x => x.Name == "CL3-Completion").FirstOrDefault();
            }

            return completeStation.Id;
        }
        public Guid GetAdjustmentStationId(Guid ProjectSheetId)
        {
            var projectSheet = _projectSheetService.GetById(ProjectSheetId);
            var barCode = projectSheet.BarcodeNumber; //HV-208858

            var truckModel = _truckModelService.GetById(projectSheet.TruckModelId);
            var truckModelCategory = _truckMCService.GetAllCategory();
            var assemblyLine = truckModelCategory.Where(x => x.Id == truckModel.TruckModelCategoryId);

            var assemblyCode = barCode.Substring(0, barCode.IndexOf("-")); //HV

            var station = _stationService.GetAllStation();

            var adjustmentStation = new Station();
            if (assemblyCode == "HV")
            {
                adjustmentStation = station.Where(x => x.Name == "HV-AdjStation").FirstOrDefault();
            }
            else if (assemblyCode == "LV")
            {
                adjustmentStation = station.Where(x => x.Name == "LV-AdjStation").FirstOrDefault();
            }
            else
            {
                adjustmentStation = station.Where(x => x.Name == "CL3-AdjStation").FirstOrDefault();
            }

            return adjustmentStation.Id;

        }
      

        private Guid GetQaStationId(Guid ProjectSheetId)
        {
            var projectSheet = _projectSheetService.GetById(ProjectSheetId);
            var barCode = projectSheet.BarcodeNumber; //HV-208858

            var truckModel = _truckModelService.GetById(projectSheet.TruckModelId);
            var truckModelCategory = _truckMCService.GetAllCategory();
            var assemblyLine = truckModelCategory.Where(x => x.Id == truckModel.TruckModelCategoryId);

            var assemblyCode = barCode.Substring(0, barCode.IndexOf("-")); //HV

            var station = _stationService.GetAllStation();

            var qaStation = new Station();
            if (assemblyCode == "HV")
            {
                qaStation = station.Where(x => x.Name == "HV-QAStation").FirstOrDefault();
            }
            else if (assemblyCode == "LV")
            {
                qaStation = station.Where(x => x.Name == "LV-QAStation").FirstOrDefault();
            }
            else
            {
                qaStation = station.Where(x => x.Name == "CL3-QAStation").FirstOrDefault();
            }

            return qaStation.Id;

        }
        public List<QAPicklist> GetActivePickList()
        {
            return this._qAPicklistRepository.TableAsNoTracking.Where(c => c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .ToList();
        }

        public List<AdjustmentRootCause> GetActiveAdjustmentRootCauses()
        {
            return this._adjustmentRootCauseRepository.TableAsNoTracking.OrderBy(c => c.DisplayOrder).Where(c => c.IsActive).ToList();
        }

        public ProcessSheetQualityModuleValidationDTO CanAnswerBeRecorded(Guid projectSheetQualityModuleDetailId)
        {
            var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.TableAsNoTracking.Where(c => c.Id == projectSheetQualityModuleDetailId).First();
            // Answer can be recorded if the question has not been answered
            if (projectSheetQualityModuleDetail.QualityCheckResultId.HasValue)
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "This question cannot be answered as it has already been answered."
                };
            }

            return new ProcessSheetQualityModuleValidationDTO()
            {
                IsValid = true
            };
        }

        public ProjectSheetQualityModuleQuestionDTO RecordAnswer(RecordAnswerDTO recordAnswerDTO)
        {
            var qualityCheckResults = this._qualityCheckResultRepository.TableAsNoTracking.ToList();
            var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.GetAllQueryable().Where(c => c.Id == recordAnswerDTO.ProjectSheetQualityModuleDetailId).First();
            var truckFamilyQualityModuleQuestion = this._truckFamilyQuestionManagementRepository.TableAsNoTracking.Where(x => x.Id == projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestionId).First();
            projectSheetQualityModuleDetail.Comment = recordAnswerDTO.Comment;
            projectSheetQualityModuleDetail.QualityInspectorId = this._authenticationHelper.LoggedInUserID;
            projectSheetQualityModuleDetail.InspectedDateTime = DateTime.Now;
            projectSheetQualityModuleDetail.ModifiedBy = this._authenticationHelper.LoggedInUserID;
            projectSheetQualityModuleDetail.ModifiedDate = DateTime.Now;

            if (truckFamilyQualityModuleQuestion.AllowCheckInAtFinal == true)
            {
                projectSheetQualityModuleDetail.AllowCheckInAtFinal = true;
            }

            // mark question as not skipped if the question was skipped
            if (projectSheetQualityModuleDetail.IsSkipped.HasValue && projectSheetQualityModuleDetail.IsSkipped.Value)
            {
                projectSheetQualityModuleDetail.IsSkipped = false;
            }

            // set value by question type
            if (projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestion.QuestionType.Name == ManufacturingInformationSystem.Entities.Constants.QuestionTypeConstants.PASSFAIL)
            {
                projectSheetQualityModuleDetail.QualityCheckResultId = recordAnswerDTO.QualityCheckResultId;
                if (qualityCheckResults.Where(c => c.Id == recordAnswerDTO.QualityCheckResultId).First().Name == QualityCheckResultConstants.FAILED)
                {
                    projectSheetQualityModuleDetail.HadIssue = true;
                }
            }

            if (projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestion.QuestionType.Name == ManufacturingInformationSystem.Entities.Constants.QuestionTypeConstants.PASSFAIL_WITH_PICKLIST)
            {
                projectSheetQualityModuleDetail.QualityCheckResultId = recordAnswerDTO.QualityCheckResultId;
                if (qualityCheckResults.Where(c => c.Id == recordAnswerDTO.QualityCheckResultId).First().Name == QualityCheckResultConstants.FAILED)
                {
                    projectSheetQualityModuleDetail.HadIssue = true;
                    if (recordAnswerDTO.PicklistIds != null)
                    {
                        foreach (var pickListId in recordAnswerDTO.PicklistIds)
                        {
                            var projectSheetQualityModuleDetailPickList = new ProjectSheetQualityModuleDetailPickList();
                            projectSheetQualityModuleDetailPickList.CreatedBy = this._authenticationHelper.LoggedInUserID;
                            projectSheetQualityModuleDetailPickList.CreatedDate = DateTime.Now;
                            projectSheetQualityModuleDetailPickList.Id = Guid.NewGuid();
                            projectSheetQualityModuleDetailPickList.PickListId = pickListId;
                            projectSheetQualityModuleDetailPickList.ProjectSheetQualityModuleDetailId = projectSheetQualityModuleDetail.Id;
                            this._projectSheetQualityModuleDetailPickListRepository.Insert(projectSheetQualityModuleDetailPickList);
                        }
                    }
                }
            }

            if (projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestion.QuestionType.Name == ManufacturingInformationSystem.Entities.Constants.QuestionTypeConstants.PASSFAIL_WITH_INPUT_BOX)
            {
                projectSheetQualityModuleDetail.QualityCheckResultId = recordAnswerDTO.QualityCheckResultId;
                if (qualityCheckResults.Where(c => c.Id == recordAnswerDTO.QualityCheckResultId).First().Name == QualityCheckResultConstants.FAILED)
                {
                    projectSheetQualityModuleDetail.HadIssue = true;
                    projectSheetQualityModuleDetail.FailedValue = recordAnswerDTO.EnteredValue;
                }
                else
                {
                    projectSheetQualityModuleDetail.InputValue = recordAnswerDTO.EnteredValue;
                }
            }

            if (projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestion.QuestionType.Name == ManufacturingInformationSystem.Entities.Constants.QuestionTypeConstants.INPUT_VALUE_WITH_RANGE)
            {
                var upperLimit = projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestionRange.UpperLimit;
                var lowerLimit = projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestionRange.LowerLimit;

                if (recordAnswerDTO.EnteredValue.Value >= lowerLimit && recordAnswerDTO.EnteredValue.Value <= upperLimit)
                {
                    projectSheetQualityModuleDetail.InputValue = recordAnswerDTO.EnteredValue;
                    projectSheetQualityModuleDetail.QualityCheckResultId = qualityCheckResults.Where(c => c.Name == QualityCheckResultConstants.PASSED).First().Id;
                }
                else
                {
                    projectSheetQualityModuleDetail.FailedValue = recordAnswerDTO.EnteredValue;
                    projectSheetQualityModuleDetail.QualityCheckResultId = qualityCheckResults.Where(c => c.Name == QualityCheckResultConstants.FAILED).First().Id;
                    projectSheetQualityModuleDetail.HadIssue = true;
                }
            }

            this._projectSheetQualityModuleDetailRepository.Update(projectSheetQualityModuleDetail);
            this._unitOfWork.Commit();

            var projectSheetQualityModuleDetails = this.GetProjectSheetQualityModuleDetailByProjectSheetQualityModuleId(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId).Where(c => c.Id == recordAnswerDTO.ProjectSheetQualityModuleDetailId).ToList();
            PopulatePicklistOptionsForQuestions(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId, projectSheetQualityModuleDetails);
            this.PopulateIssueImagesUrlForQuestions(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId, projectSheetQualityModuleDetails);
            return projectSheetQualityModuleDetails.First();
        }

        public ProcessSheetQualityModuleValidationDTO ValidateAnswer(RecordAnswerDTO recordAnswerDTO)
        {
            var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.TableAsNoTracking.Where(c => c.Id == recordAnswerDTO.ProjectSheetQualityModuleDetailId).First();
            var failedQualityCheckResultId = this._qualityCheckResultRepository.TableAsNoTracking.Where(c => c.Name == QualityCheckResultConstants.FAILED).First().Id;

            if (projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestion.QuestionType.Name == ManufacturingInformationSystem.Entities.Constants.QuestionTypeConstants.PASSFAIL)
            {
                // no op
            }

            if (projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestion.QuestionType.Name == ManufacturingInformationSystem.Entities.Constants.QuestionTypeConstants.PASSFAIL_WITH_PICKLIST)
            {
                // check if the QualityCheckResult is Failed
                if (recordAnswerDTO.QualityCheckResultId == failedQualityCheckResultId)
                {
                    // check if picklist is provided or not
                    if (recordAnswerDTO.PicklistIds == null || recordAnswerDTO.PicklistIds.Count() == 0)
                    {
                        return new ProcessSheetQualityModuleValidationDTO()
                        {
                            IsValid = false,
                            ValidationMessage = "At least one picklist is required."
                        };
                    }
                }
            }

            if (projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestion.QuestionType.Name == ManufacturingInformationSystem.Entities.Constants.QuestionTypeConstants.PASSFAIL_WITH_INPUT_BOX)
            {
                // check if value is provided
                if (!recordAnswerDTO.EnteredValue.HasValue)
                {
                    return new ProcessSheetQualityModuleValidationDTO()
                    {
                        IsValid = false,
                        ValidationMessage = "Input value is required."
                    };
                }
            }

            if (projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestion.QuestionType.Name == ManufacturingInformationSystem.Entities.Constants.QuestionTypeConstants.INPUT_VALUE_WITH_RANGE)
            {
                // check if value is provided
                if (!recordAnswerDTO.EnteredValue.HasValue)
                {
                    return new ProcessSheetQualityModuleValidationDTO()
                    {
                        IsValid = false,
                        ValidationMessage = "Input value is required."
                    };
                }
            }

            return new ProcessSheetQualityModuleValidationDTO()
            {
                IsValid = true
            };
        }


        public ProcessSheetQualityModuleValidationDTO ValidateVerification(RecordAnswerDTO recordAnswerDTO)
        {
            var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.TableAsNoTracking.Where(c => c.Id == recordAnswerDTO.ProjectSheetQualityModuleDetailId).First();
            var failedQualityCheckResultId = this._qualityCheckResultRepository.TableAsNoTracking.Where(c => c.Name == QualityCheckResultConstants.FAILED).First().Id;

            if (projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestion.QuestionType.Name == ManufacturingInformationSystem.Entities.Constants.QuestionTypeConstants.PASSFAIL)
            {
                // no op
            }

            if (projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestion.QuestionType.Name == ManufacturingInformationSystem.Entities.Constants.QuestionTypeConstants.PASSFAIL_WITH_PICKLIST)
            {
                // check if the QualityCheckResult is Failed
                if (recordAnswerDTO.QualityCheckResultId == failedQualityCheckResultId)
                {
                    // check if picklist is provided or not
                    if (recordAnswerDTO.PicklistIds == null || recordAnswerDTO.PicklistIds.Count() == 0)
                    {
                        return new ProcessSheetQualityModuleValidationDTO()
                        {
                            IsValid = false,
                            ValidationMessage = "At least one picklist is required."
                        };
                    }
                }

            }

            if (projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestion.QuestionType.Name == ManufacturingInformationSystem.Entities.Constants.QuestionTypeConstants.PASSFAIL_WITH_INPUT_BOX)
            {
                // check if value is provided
                if (!recordAnswerDTO.EnteredValue.HasValue)
                {
                    return new ProcessSheetQualityModuleValidationDTO()
                    {
                        IsValid = false,
                        ValidationMessage = "Input value is required."
                    };
                }
            }

            if (projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestion.QuestionType.Name == ManufacturingInformationSystem.Entities.Constants.QuestionTypeConstants.INPUT_VALUE_WITH_RANGE)
            {
                // check if value is provided
                if (!recordAnswerDTO.EnteredValue.HasValue)
                {
                    return new ProcessSheetQualityModuleValidationDTO()
                    {
                        IsValid = false,
                        ValidationMessage = "Input value is required."
                    };
                }
                else
                {
                    var upperLimit = projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestionRange.UpperLimit;
                    var lowerLimit = projectSheetQualityModuleDetail.TruckFamilyQualityModuleQuestionRange.LowerLimit;

                    if (recordAnswerDTO.EnteredValue < lowerLimit || recordAnswerDTO.EnteredValue > upperLimit)
                    {
                        return new ProcessSheetQualityModuleValidationDTO()
                        {
                            IsValid = false,
                            ValidationMessage = "New values do not fall between lower and upper limit."
                        };
                    }
                }
            }

            return new ProcessSheetQualityModuleValidationDTO()
            {
                IsValid = true
            };
        }

        public QualityInspectionStatusDTO GetQualityStatus(string projectNumber, Guid qualityModuleId)
        {
            ProjectSheetQualityModuleDTO myVar = new ProjectSheetQualityModuleDTO();
            var projectSheetQualityModuleDTO = this.GetProjectSheetQualityModuleQuestions(projectNumber, qualityModuleId);
            if (projectSheetQualityModuleDTO == null)
            {
                return new QualityInspectionStatusDTO { Status = QualityStatusConstants.NOT_STARTED };
            }
            else
            {
                if (projectSheetQualityModuleDTO.FinalApprovalDoneDateTime.HasValue)
                {
                    return new QualityInspectionStatusDTO { Status = QualityStatusConstants.APPROVED };
                }
                else
                {
                    var anyIssue = this.HasQualityInspectionAnyIssue(projectSheetQualityModuleDTO.ProjectSheetQualityModuleDetailDTOs);
                    if (anyIssue)
                    {
                        var anyIssueFixingNotStarted = this.AnyIssueFixingNotStarted(projectSheetQualityModuleDTO.ProjectSheetQualityModuleDetailDTOs);
                        if (anyIssueFixingNotStarted)
                        {
                            return new QualityInspectionStatusDTO { Status = QualityStatusConstants.ISSUE_RAISED };
                        }
                        else
                        {
                            return new QualityInspectionStatusDTO { Status = QualityStatusConstants.STARTED };
                        }
                    }
                    else
                    {
                        return new QualityInspectionStatusDTO { Status = QualityStatusConstants.STARTED };
                    }
                }
            }
        }

        public ProjectSheetQualityModuleQuestionDTO UpdateIssueComment(Guid projectSheetQualityModuleDetailId, string comment)
        {
            var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.GetAllQueryable().Where(c => c.Id == projectSheetQualityModuleDetailId).First();
            projectSheetQualityModuleDetail.ModifiedBy = this._authenticationHelper.LoggedInUserID;
            projectSheetQualityModuleDetail.ModifiedDate = DateTime.Now;
            projectSheetQualityModuleDetail.Comment = comment;

            this._projectSheetQualityModuleDetailRepository.Update(projectSheetQualityModuleDetail);
            this._unitOfWork.Commit();

            var projectSheetQualityModuleDetails = this.GetProjectSheetQualityModuleDetailByProjectSheetQualityModuleId(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId).Where(c => c.Id == projectSheetQualityModuleDetailId).ToList();
            PopulatePicklistOptionsForQuestions(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId, projectSheetQualityModuleDetails);
            this.PopulateIssueImagesUrlForQuestions(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId, projectSheetQualityModuleDetails);
            return projectSheetQualityModuleDetails.First();
        }

        public bool RecordIssueImage(Guid projectSheetQualityModuleDetailId, string targetFolderPath)
        {
            var isDuplicateImage = this._qaIssueImagesRepository.GetAllQueryable().Where(x => x.ImageUrl.Equals(targetFolderPath)).Any();
            if (!isDuplicateImage)
            {
                var model = new QAIssueImages
                {
                    Id = Guid.NewGuid(),
                    ImageUrl = targetFolderPath,
                    ProjectSheetQualityModuleDetailId = projectSheetQualityModuleDetailId,
                    CreatedBy = this._authenticationHelper.LoggedInUserID,
                    CreatedDate = DateTime.Now,
                    ModifiedBy = this._authenticationHelper.LoggedInUserID,
                    ModifiedDate = DateTime.Now
                };

                this._qaIssueImagesRepository.Insert(model);
                return this._unitOfWork.Commit();
            }
            return true;

        }

        public ProcessSheetQualityModuleValidationDTO CanQuestionBeReset(Guid projectSheetQualityModuleDetailId)
        {
            var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository.TableAsNoTracking
                .Where(c => c.Id == projectSheetQualityModuleDetailId).First();

            // Check if the logged in user has access to QAAdmin Module
            var canUserResetQuestion = this.GetUserModules().Any(x => x.Equals(QAApplicationModuleDTO.QA_ADMIN));
            if (!canUserResetQuestion)
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "The User is not authorized to reset question."
                };
            }

            // Question can be reset if Final Approval has not been done
            if (projectSheetQualityModuleDetail.ProjectSheetQualityModule.FinalApprovalDoneBy.HasValue)
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Quesion can't be reset because it has been approved."
                };
            }

            return new ProcessSheetQualityModuleValidationDTO()
            {
                IsValid = true
            };
        }

        public ProjectSheetQualityModuleQuestionDTO ResetQuestion(Guid projectSheetQualityModuleDetailId)
        {
            var projectSheetQualityModuleDetail = this._projectSheetQualityModuleDetailRepository
                .GetAllQueryable().Where(c => c.Id == projectSheetQualityModuleDetailId).First();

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

            projectSheetQualityModuleDetail.MovedToCheckInAtFinal = null;
            projectSheetQualityModuleDetail.MovedToCheckInAtFinalById = null;
            projectSheetQualityModuleDetail.MovedToCheckInAtFinalDateTime = null;

            this._projectSheetQualityModuleDetailRepository.Update(projectSheetQualityModuleDetail);

            //var projectSheetQualityModuleDetailRepairCount = _projectSheetQualityModuleDetailRepairCountRepository.GetAllQueryable().FirstOrDefault(c => c.ProjectSheetQualityModuleDetailId == projectSheetQualityModuleDetailId);

            //if (projectSheetQualityModuleDetailRepairCount != null)
            //{
            //    this._projectSheetQualityModuleDetailRepairCountRepository.Delete(projectSheetQualityModuleDetailRepairCount);
            //}

            //var projectSheetQualityModuleDetailHistory = _projectSheetQualityModuleDetailRepairHistoryRepository.GetAllQueryable().Where(c => c.ProjectSheetQualityModuleDetailId == projectSheetQualityModuleDetailId).ToList();

            //if (projectSheetQualityModuleDetailHistory != null)
            //{
            //    foreach (var item in projectSheetQualityModuleDetailHistory)
            //    {
            //        _projectSheetQualityModuleDetailRepairHistoryRepository.Delete(item);
            //    }
            //}


            // CHECK AND IF PRESENT DELETE THE RECORDS IN CHILD TABLES 
            if (this.AnyProjectSheetQualityModuleDetailPickListByProjectSheetQualityModuleDetailId(projectSheetQualityModuleDetail.Id))
            {
                this.DeleteProjectSheetQualityModuleDetailPickListByProjectSheetQualityModuleDetailId(projectSheetQualityModuleDetail.Id);
            }

            if (this.AnyQAIssueImagesByProjectSheetQualityModuleDetailId(projectSheetQualityModuleDetail.Id))
            {
                this.DeleteQAIssueImagesByProjectSheetQualityModuleDetailId(projectSheetQualityModuleDetail.Id);
            }

            this._unitOfWork.Commit();

            var projectSheetQualityModuleDetails = this.GetProjectSheetQualityModuleDetailByProjectSheetQualityModuleId(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId).Where(c => c.Id == projectSheetQualityModuleDetailId).ToList();
            PopulatePicklistOptionsForQuestions(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId, projectSheetQualityModuleDetails);
            this.PopulateIssueImagesUrlForQuestions(projectSheetQualityModuleDetail.ProjectSheetQualityModuleId, projectSheetQualityModuleDetails);
            return projectSheetQualityModuleDetails.First();
        }

        public ProcessSheetQualityModuleValidationDTO CanQualityModuleBeMarkedAsUnApproved(Guid projectSheetQualityModuleId)
        {
            var projectSheetQualityModule = this._projectSheetQualityModuleRepository.Find(projectSheetQualityModuleId);

            // Check if quality module has been approved
            if (projectSheetQualityModule.FinalApprovalDoneDateTime == null)
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "Quality Module has not been approved yet."
                };
            }

            // Check if the logged in user has access to QAAdmin Module
            var canUserUnApproveQualityModule = this.GetUserModules().Any(x => x.Equals(QAApplicationModuleDTO.QA_ADMIN));
            if (!canUserUnApproveQualityModule)
            {
                return new ProcessSheetQualityModuleValidationDTO()
                {
                    IsValid = false,
                    ValidationMessage = "The User is not authorized to mark question as unapproved."
                };
            }

            return new ProcessSheetQualityModuleValidationDTO()
            {
                IsValid = true
            };
        }

        public ProjectSheetQualityModuleDTO MarkQualityModuleAsUnApproved(Guid projectSheetQualityModuleId)
        {
            var projectSheetQualityModule = this._projectSheetQualityModuleRepository.Find(projectSheetQualityModuleId);

            projectSheetQualityModule.FinalApprovalDoneBy = null;
            projectSheetQualityModule.FinalApprovalDoneDateTime = null;

            projectSheetQualityModule.ModifiedBy = this._authenticationHelper.LoggedInUserID;
            projectSheetQualityModule.ModifiedDate = DateTime.Now;

            this._projectSheetQualityModuleRepository.Update(projectSheetQualityModule);

            this._unitOfWork.Commit();

            return this.GetProjectSheetQualityModuleQuestionsByProjectSheetQualityModule(projectSheetQualityModuleId);
        }


        public ProjectSheetQualityModuleDTO GetProjectSheetQualityModuleQuestionsByProjectSheetQualityModule(Guid projectSheetQualityModuleId)
        {
            var projectSheetQualityModule = this._projectSheetQualityModuleRepository.Find(projectSheetQualityModuleId);
            if (projectSheetQualityModule == null)
            {
                return null;
            }
            else
            {
                var projectSheetQualityModuleDTO = new ProjectSheetQualityModuleDTO()
                {
                    Id = projectSheetQualityModule.Id,
                    ProjectNumber = projectSheetQualityModule.ProjectSheet.ProjectNumber,
                    ProjectSheetId = projectSheetQualityModule.ProjectSheetId,
                    QualityModuleId = projectSheetQualityModule.QualityModuleId,
                    QualityModuleName = projectSheetQualityModule.QualityModule.Caption,
                    FinalApprovalDoneBy = projectSheetQualityModule.FinalApprovalDoneByUser != null ? projectSheetQualityModule.FinalApprovalDoneByUser.UserName : "",
                    FinalApprovalDoneDateTime = projectSheetQualityModule.FinalApprovalDoneDateTime
                };
                List<ProjectSheetQualityModuleQuestionDTO> projectSheetQualityModuleDetails = GetProjectSheetQualityModuleDetailByProjectSheetQualityModuleId(projectSheetQualityModule.Id).ToList();
                PopulatePicklistOptionsForQuestions(projectSheetQualityModule.Id, projectSheetQualityModuleDetails);
                this.PopulateIssueImagesUrlForQuestions(projectSheetQualityModule.Id, projectSheetQualityModuleDetails);
                projectSheetQualityModuleDTO.ProjectSheetQualityModuleDetailDTOs = projectSheetQualityModuleDetails;

                return projectSheetQualityModuleDTO;
            }
        }
        #endregion

        #region IssueRemaining 
        public QualityModuleWorkflowIssueRemaningPrintDTO GetIssueRemainingPDFForPrintModal(Guid projectSheetId)
        {
            var projectSheetQualityModule = _projectSheetQualityModuleDetailRepository.TableAsNoTracking.FirstOrDefault(x => x.ProjectSheetQualityModule.ProjectSheetId.Equals(projectSheetId) && x.HadIssue.HasValue).ProjectSheetQualityModule;

            var projectSheetQualityModuleDetails = _projectSheetQualityModuleDetailRepository.TableAsNoTracking.Where(x => x.ProjectSheetQualityModule.ProjectSheetId.Equals(projectSheetId) && x.HadIssue.HasValue)
                .ToList()
                .Select(x => new QualityIssueRemaningDTO
                {
                    QualityModuleDetailId = x.Id,
                    Questions = x.TruckFamilyQualityModuleQuestion.Question,
                    RepairedBy = x.QualityRepairPerson?.FirstName,
                    QAInspector = x.QualityInspector?.FirstName,
                    Comment = x?.Comment,

                    IssueImages = _qaIssueImagesRepository.GetAllQueryable()
                    .Where(y => y.ProjectSheetQualityModuleDetailId.Equals(x.Id))
                    .Select(y => y.ImageUrl).ToList(),

                    //QAIssueImages = x.QAIssueImages.ToList()
                }).ToList();





            var result = new QualityModuleWorkflowIssueRemaningPrintDTO
            {
                ProjectNumber = projectSheetQualityModule.ProjectSheet.ProjectNumber,
                SerialNumber = projectSheetQualityModule.ProjectSheet.SerialNumber,
                PrintedDate = DateTime.Now,
                NumberOfIssueRemaing = projectSheetQualityModuleDetails.Count,
                NumberOfSkippedQuestion = 1,
                QualityIssueRemaningList = projectSheetQualityModuleDetails,
            };

            return result;

        }

        public QualityModuleWorkflowIssueRemaningPrintDTO GetIssueRemainingPDFForPrintModalWithProjectNumber(string projectNumber, Guid qualityModuleId)
        {
            var questionsLists = _projectSheetQualityModuleDetailRepository.TableAsNoTracking
                .Where(x => x.ProjectSheetQualityModule.ProjectSheet.ProjectNumber.Equals(projectNumber) && x.ProjectSheetQualityModuleId.Equals(qualityModuleId) && x.HadIssue.HasValue && (x.IsVerified == null || x.IsVerified == false)).ToList();


            if (questionsLists.Count == 0)
            {
                return null;
            }

            var projectSheetQualityModule = questionsLists.First().ProjectSheetQualityModule;

            var skippedQuestions = _projectSheetQualityModuleDetailRepository.Queryable().Where(x => x.ProjectSheetQualityModule.ProjectSheet.ProjectNumber.Equals(projectNumber) && x.ProjectSheetQualityModuleId.Equals(qualityModuleId) && x.QualityInspectorId.Equals(null))?.Count() ?? 0;

            var projectSheetQualityModuleDetails = questionsLists.ToList()
                .Select(x => new QualityIssueRemaningDTO
                {
                    QualityModuleDetailId = x.Id,
                    Questions = x.TruckFamilyQualityModuleQuestion.Question,
                    RepairedBy = x.QualityRepairPerson?.FirstName,
                    QAInspector = x.QualityInspector?.FirstName,
                    MovedToCheckInAtFinal = x.MovedToCheckInAtFinal.HasValue ? x.MovedToCheckInAtFinal.Value : false,
                    Comment = x?.Comment,
                    IssueImages = _qaIssueImagesRepository.GetAllQueryable()
                    .Where(y => y.ProjectSheetQualityModuleDetailId.Equals(x.Id))
                    .Select(y => y.ImageUrl).ToList(),

                    QuestionTypeName = x.TruckFamilyQualityModuleQuestion.QuestionType.Name,

                    //QAIssueImages = x.QAIssueImages.ToList()
                    QuestionAnswer = GetQuestionTypeAnswerDTO(x)

                }).ToList();

            var result = new QualityModuleWorkflowIssueRemaningPrintDTO
            {
                ProjectNumber = projectSheetQualityModule.ProjectSheet.ProjectNumber,
                SerialNumber = projectSheetQualityModule.ProjectSheet.SerialNumber,
                PrintedDate = DateTime.Now,
                NumberOfIssueRemaing = projectSheetQualityModuleDetails.Count,
                NumberOfSkippedQuestion = skippedQuestions,
                QualityIssueRemaningList = projectSheetQualityModuleDetails,
                QualityModuleTypeName = projectSheetQualityModule.QualityModule.Caption,
            };

            return result;

        }

        private QualityIssueRemaningQuestionTypeAnswerDTO GetQuestionTypeAnswerDTO(ProjectSheetQualityModuleDetail x)
        {
            if (x.TruckFamilyQualityModuleQuestion.QuestionType.Name.Equals(QuestionTypeConstants.PASSFAIL))
            {
                return new QualityIssueRemaningQuestionTypeAnswerDTO
                {
                };
            }
            else if (x.TruckFamilyQualityModuleQuestion.QuestionType.Name.Equals(QuestionTypeConstants.PASSFAIL_WITH_INPUT_BOX))
            {

                return new QualityIssueRemaningQuestionTypeAnswerDTO
                {
                    PASSFAIL_WITH_INPUT_BOX_OldValue = x.FailedValue?.ToString("#.##"),
                    //PASSFAIL_WITH_INPUT_BOX_NewValue = x.InputValue?.ToString("#.##"),
                };
            }
            else if (x.TruckFamilyQualityModuleQuestion.QuestionType.Name.Equals(QuestionTypeConstants.PASSFAIL_WITH_PICKLIST))
            {
                var projectSheetQualityModuleDetailPickLists = this._projectSheetQualityModuleDetailPickListRepository.TableAsNoTracking
                           .Where(c => c.ProjectSheetQualityModuleDetail.ProjectSheetQualityModule.Id == x.ProjectSheetQualityModuleId)
                           .Where(p => p.ProjectSheetQualityModuleDetailId.Equals(x.Id))
                           .Select(q => q.PickList.Name)
                           .ToList();

                string pickListAnswer = null;
                if (projectSheetQualityModuleDetailPickLists.Count > 0)
                {
                    pickListAnswer = string.Join(",", projectSheetQualityModuleDetailPickLists);
                }



                return new QualityIssueRemaningQuestionTypeAnswerDTO
                {
                    PASSFAIL_WITH_PICKLIST_Answer = pickListAnswer,
                };
            }
            else if (x.TruckFamilyQualityModuleQuestion.QuestionType.Name.Equals(QuestionTypeConstants.INPUT_VALUE_WITH_RANGE))
            {
                return new QualityIssueRemaningQuestionTypeAnswerDTO
                {
                    INPUT_VALUE_WITH_RANGE_UpperLimit = x.TruckFamilyQualityModuleQuestionRange.UpperLimit.ToString("0.##"),
                    INPUT_VALUE_WITH_RANGE_LowerLimit = x.TruckFamilyQualityModuleQuestionRange.LowerLimit.ToString("0.##"),
                    //INPUT_VALUE_WITH_RANGE_InputValue = x.InputValue?.ToString("#.##"),
                    INPUT_VALUE_WITH_RANGE_FailedValue = x.FailedValue?.ToString("#.##"),
                };
            }
            else
            {
                return null;
            }
        }

        #endregion

        #region PrivateMethods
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

        public ProjectSheetQualityModuleDTO GetProjectSheetQualityModuleQuestionsByProjectSheetQualityModuleId(Guid projectSheetQualityModuleId)
        {
            return this.GetProjectSheetQualityModuleQuestionsByProjectSheetQualityModule(projectSheetQualityModuleId);
        }


        #endregion
    }
}
