using ManufacturingInformationSystem.Entities.Model;
using Repository.Identity;
using Repository.Pattern.Infrastructure.Core;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;

namespace Service.Pattern
{
    public class CommonService : ICommonService
    {
        private readonly IApplicationUserRepository _applicationUserRepository;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IECRTypeRepository _ECRTypeRepository;
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly ITruckModelRepository _truckModelRepository;
        private readonly IUserManagementService _userManagementService;
        private readonly IProductionOrdersStatusRepository _prodOSRepo;
        private readonly IJobCardRepository _jobCardRepo;
        private readonly IReasonRepository _reasonRepo;
        public CommonService(IApplicationUserRepository applicationUserRepository,
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IECRTypeRepository ECRTypeRepository,
            ITruckModelRepository truckModelRepository,
            IUserManagementService userManagementService,
            IProductionOrdersStatusRepository prodOSRepo,
            IJobCardRepository jobCardRepo,
            IReasonRepository reasonRepo
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            this._ECRTypeRepository = ECRTypeRepository;
            this._applicationUserRepository = applicationUserRepository;
            this._truckModelRepository = truckModelRepository;
            this._userManagementService = userManagementService;
            this._prodOSRepo=prodOSRepo;
            this._jobCardRepo = jobCardRepo;
            this._reasonRepo = reasonRepo;
        }

        public IQueryable<ProductionOrdersStatus> GetAllProductionOrderStatus()
        {
            return this._prodOSRepo.TableAsNoTracking;
        }

        public IQueryable<JobCard> GetAllJobCard()
        {
            return this._jobCardRepo.TableAsNoTracking;
        }

        public IQueryable<Reason> GetAllReason()
        {
            return this._reasonRepo.TableAsNoTracking;
        }
        
    }
}
