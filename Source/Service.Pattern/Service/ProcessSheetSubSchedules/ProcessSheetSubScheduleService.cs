using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Pattern.Infrastructure.Core;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service
{
    public class ProcessSheetSubScheduleService : IProcessSheetSubScheduleService
    {
        #region Initialization
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IStoredProcedureRepository _storeProcedureRepository;
        private readonly IProcessSheetSubSchedulesRepository _processSheetSubSchedulesRepo;
        private readonly ISubScheduleProcessingStageRepository _subScheduleStageRepo;

        public ProcessSheetSubScheduleService(
            IAuthenticationHelper authenticationHelper,
            IUnitOfWorkAsync unitOfWork,
            IStoredProcedureRepository storedProcedureRepository,
            IProcessSheetSubSchedulesRepository processSheetSubSchedulesRepo,
            ISubScheduleProcessingStageRepository subScheduleStageRepo
            )
        {
            _authenticationHelper = authenticationHelper;
            _unitOfWork = unitOfWork;
            _storeProcedureRepository = storedProcedureRepository;
            _processSheetSubSchedulesRepo = processSheetSubSchedulesRepo;
            _subScheduleStageRepo = subScheduleStageRepo;
        }
        #endregion

        #region SubSchedule Services
        public bool SyncProjectSheetWithSubScheduleProcess()
        {
            try
            {
                var _lstProjectSheet = _storeProcedureRepository.QueueSubScheduleData();
                var _lstSubSchedules = _processSheetSubSchedulesRepo.GetAllQueryable().ToList();
                foreach (ProcessSheetSubSchedules subSchedule in from ps in _lstProjectSheet
                                                                 where !_lstSubSchedules.Any(x => x.ProjectSheetId == ps)
                                                                 let subSchedule = new ProcessSheetSubSchedules
                                                                 {
                                                                     Id = Guid.NewGuid(),
                                                                     ProjectSheetId = ps,
                                                                     CreatedBy = _authenticationHelper.LoggedInUserID,
                                                                     CreatedDate = DateTime.Now,
                                                                     ScheduledDate = DateTime.Now,
                                                                     IsDisplayed = true
                                                                 }
                                                                 select subSchedule)
                {
                    _processSheetSubSchedulesRepo.Insert(subSchedule);
                }

                _unitOfWork.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public List<ProcessSheetSubSchedulesDTO> GetSubSchedules()
        {
            var _lstSubSchedules = _storeProcedureRepository.GetSubSchedules();
            var _lstSubSchedulesStages = _subScheduleStageRepo.GetAllQueryable().Where(x => x.IsActive == true)
                .Select(y => new SubSchedulesProcessingStagesDTO
                {
                    Name = y.Name,
                    OrderNumber = y.SequenceNumber,
                    Color = "",
                    Status = ""
                })
                .OrderBy(o => o.OrderNumber)
                .ToList();
            foreach (ProcessSheetSubSchedulesDTO ss in _lstSubSchedules)
            {
                ss.Stages.AddRange(from subStage in _lstSubSchedulesStages
                                   select subStage);
            }
            return _lstSubSchedules;
        }

        public ProcessSheetSubSchedulePickListDTO GetSubSchedulePicklistByProjectSheet(Guid projectSheetId)
        {
            return null;
        }

        #endregion
    }
}
