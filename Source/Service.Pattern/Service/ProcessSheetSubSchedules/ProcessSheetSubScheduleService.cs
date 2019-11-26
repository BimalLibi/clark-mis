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
        private readonly IRepository<ProcessSheetSubSchedules> _processSheetSubSchedulesRepo;

        public ProcessSheetSubScheduleService(
            IAuthenticationHelper authenticationHelper, 
            IUnitOfWorkAsync unitOfWork,
            IStoredProcedureRepository storedProcedureRepository,
            IRepository<ProcessSheetSubSchedules> processSheetSubSchedulesRepo
            )
        {
            _authenticationHelper = authenticationHelper;
            _unitOfWork = unitOfWork;
            _storeProcedureRepository = storedProcedureRepository;
            _processSheetSubSchedulesRepo = processSheetSubSchedulesRepo;
        }
        #endregion

        #region SubSchedule Services
        public string SyncProjectSheetWithSubScheduleProcess()
        {
            string result= _storeProcedureRepository.QueueSubScheduleData(_authenticationHelper.LoggedInUserID);
            return result;
        }

        #endregion
    }
}
