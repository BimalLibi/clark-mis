using ManufacturingInformationSystem.Entities.DTOModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository.Pattern.Repositories;

namespace Service.Pattern.Service
{
    public class UserProfileService : IUserProfileService
    {
        private readonly IApplicationUserRepository _applicationUserRepository;
        private readonly IStoredProcedureRepository _storedProcedureRepository;
        public UserProfileService(
            IApplicationUserRepository applicationUserRepository,
            IStoredProcedureRepository storedProcedureRepository)
        {
            this._applicationUserRepository = applicationUserRepository;
            this._storedProcedureRepository = storedProcedureRepository;
        }
    }
}
