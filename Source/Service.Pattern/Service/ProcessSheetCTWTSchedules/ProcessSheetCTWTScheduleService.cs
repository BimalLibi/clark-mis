using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Pattern.Infrastructure.Core;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;
using Service.Pattern.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service
{
    public class ProcessSheetCTWTScheduleService : IProcessSheetCTWTScheduleService
    {
        #region Initialization
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IProjectSheetRepository _projectSheetRepository;
        private readonly IStoredProcedureRepository _storeProcedureRepository;
        private readonly IProcessSheetCTWTSchedulesRepository _processSheetCTWTSchedulesRepo;
        private readonly ICTWTScheduleProcessingStageRepository _ctwtScheduleStageRepo;
        private readonly IProcessSheetCTWTScheduleProcessingStageStatusRepository _ctwtScheduleProcessingStageRepo;
        private readonly IProcessSheetCTWTSchedulePicklistRepository _ctwtSchedulePickListRepo;
        private readonly IProcessSheetCTWTSchedulePicklistProcessingStageRepository _ctwtSchedulePickListProcessingStageRepo;
        private readonly IProcessSheetCTWTSchedulePicklistProcessingStageLogRepository _ctwtSchedulePickListProcessingStageLogRepo;
        private readonly IUserManagementService _userManagementService;
        private readonly ICommonService _commonService;
        private readonly IProjectSheetScheduleService _projectSheetScheduleService;

        public ProcessSheetCTWTScheduleService(
            IAuthenticationHelper authenticationHelper,
            IUnitOfWorkAsync unitOfWork,
            IProjectSheetRepository projectSheetRepository,
            IStoredProcedureRepository storeProcedureRepository,
            IProcessSheetCTWTSchedulesRepository processSheetCTWTSchedulesRepo,
            ICTWTScheduleProcessingStageRepository ctwtScheduleStageRepo,
            IProcessSheetCTWTScheduleProcessingStageStatusRepository ctwtScheduleProcessingStageRepo,
            IProcessSheetCTWTSchedulePicklistRepository ctwtSchedulePickListRepo,
            IProcessSheetCTWTSchedulePicklistProcessingStageRepository ctwtSchedulePickListProcessingStageRepo,
            IProcessSheetCTWTSchedulePicklistProcessingStageLogRepository ctwtSchedulePickListProcessingStageLogRepo,
            IUserManagementService userManagementService,
            ICommonService commonService,
            IProjectSheetScheduleService projectSheetScheduleService)
        {
            _authenticationHelper = authenticationHelper;
            _unitOfWork = unitOfWork;
            _projectSheetRepository = projectSheetRepository;
            _storeProcedureRepository = storeProcedureRepository;
            _processSheetCTWTSchedulesRepo = processSheetCTWTSchedulesRepo;
            _ctwtScheduleStageRepo = ctwtScheduleStageRepo;
            _ctwtScheduleProcessingStageRepo = ctwtScheduleProcessingStageRepo;
            _ctwtSchedulePickListRepo = ctwtSchedulePickListRepo;
            _ctwtSchedulePickListProcessingStageRepo = ctwtSchedulePickListProcessingStageRepo;
            _ctwtSchedulePickListProcessingStageLogRepo = ctwtSchedulePickListProcessingStageLogRepo;
            _userManagementService = userManagementService;
            _commonService = commonService;
            _projectSheetScheduleService = projectSheetScheduleService;
        }

        #endregion

        #region CTWT Schedule Services
        public bool SyncProjectSheetWithCTWTScheduleProcess(bool suppressUnitOfWork = false)
        {
            try
            {
                Guid userId = GetUserId();
                List<GetCTWTSchedulesDTO> _lstProjectSheet = _storeProcedureRepository.QueueCTWTScheduleData();

                // Get Sub-Schedules Class Line date from Application Config
                var configurations = _commonService.GetAllConfiguration();
                var HVLineSubScheduleDays = Convert.ToInt32(configurations
                    .FirstOrDefault(x => x.KeySystemName.ToLower().Equals(AppConstants.HVLineSubScheduleDays.ToLower()))
                    .KeyValue);

                var HVLineSubScheduleDate = _commonService.AddDaysToGetEndWorkingDate(HVLineSubScheduleDays, DateTime.Now).Date;

                _lstProjectSheet = _lstProjectSheet
                    .Where(x => x.ClassLine.Trim().ToLower() == AppConstants.HVLine && x.PlannedSetDate <= HVLineSubScheduleDate)
                    .ToList();

                foreach (ProcessSheetCTWTSchedules ctwtSchedule in from ps in _lstProjectSheet
                                                                   let ctwtSchedule = new ProcessSheetCTWTSchedules
                                                                   {
                                                                       Id = Guid.NewGuid(),
                                                                       ProjectSheetId = ps.Id,
                                                                       CreatedBy = userId,
                                                                       CreatedDate = DateTime.Now,
                                                                       ScheduledDate = DateTime.Now,
                                                                       IsDisplayed = true
                                                                   }
                                                                   select ctwtSchedule)
                {
                    _processSheetCTWTSchedulesRepo.Insert(ctwtSchedule);
                }

                if (!suppressUnitOfWork)
                {
                    _unitOfWork.Commit();
                }

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<ProcessSheetCTWTSchedulesDTO> GetCTWTSchedules()
        {
            var _lstCTWTSchedules = _storeProcedureRepository.GetCTWTSchedules();

            foreach (var item in _lstCTWTSchedules)
            {
                item.Stages = _ctwtScheduleStageRepo.TableAsNoTracking.Where(x => x.IsActive == true)
               .GroupJoin(_ctwtScheduleProcessingStageRepo.TableAsNoTracking, ss => ss.Id, sp => sp.CTWTScheduleProcessingStageId,
               (ss, sp) => new { ss, sp = sp.Where(o => o.ProjectSheetId == item.ProjectSheetId).FirstOrDefault() })
               .Select(y => new CTWTSchedulesProcessingStagesDTO
               {
                   Id = y.ss.Id,
                   Name = y.ss.Name,
                   OrderNumber = y.ss.SequenceNumber,
                   Color = y.sp == null ? "" : "status-green",
                   Status = y.sp == null ? "InProcess" : "Complete"
               }).OrderBy(z => z.OrderNumber).ToList();
            }

            return _lstCTWTSchedules;
        }

        private Guid GetUserId(string passcode = "")
        {
            if (passcode != "")
            {
                var user = _userManagementService.GetAllUser().Where(q => q.Passcode == passcode).FirstOrDefault();
                if (user != null && user.Id != Guid.Empty)
                {
                    return user.Id;
                }
                throw new Exception("Passcode is invalid");
            }
            if (string.IsNullOrEmpty(_authenticationHelper.LoggedInUserName))
            {
                return _userManagementService.GetAllUser().Where(q => q.UserName == "admin").Select(q => q.Id).FirstOrDefault();
            }
            else
            {
                return _authenticationHelper.LoggedInUserID;
            }
        }
        #endregion
    }
}
