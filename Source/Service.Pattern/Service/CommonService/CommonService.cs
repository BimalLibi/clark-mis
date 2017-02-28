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
        public CommonService(IApplicationUserRepository applicationUserRepository,
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IECRTypeRepository ECRTypeRepository,
            ITruckModelRepository truckModelRepository,
            IUserManagementService userManagementService
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            this._ECRTypeRepository = ECRTypeRepository;
            this._applicationUserRepository = applicationUserRepository;
            this._truckModelRepository = truckModelRepository;
            this._userManagementService = userManagementService;
        }
        
    }
}
