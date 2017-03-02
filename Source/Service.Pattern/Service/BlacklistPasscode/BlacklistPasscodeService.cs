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

namespace Service.Pattern.Service
{
    public class BlacklistPasscodeService : IBlacklistPasscodeService
    {
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IBlacklistPasscodeRepository _blacklistPasscodeRepository;

        public BlacklistPasscodeService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IBlacklistPasscodeRepository blacklistPasscodeRepository
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            _blacklistPasscodeRepository = blacklistPasscodeRepository;
        }

        #endregion

        #region Sation
        public IQueryable<BlacklistPasscode> GetAllData()
        {
            return _blacklistPasscodeRepository.TableAsNoTracking;
        }
        public BlacklistPasscode GetById(Guid id)
        {
            return _blacklistPasscodeRepository.Find(id);
        }

        #endregion

    }
}
