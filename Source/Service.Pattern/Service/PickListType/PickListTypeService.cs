using Repository.Pattern.Infrastructure.Core;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Configuration;
using System.IO;
using ManufacturingInformationSystem.Entities.Model;


namespace Service.Pattern.Service
{
    public class PickListTypeService : IPickListTypeService
    {
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IPickListTypeRepository _pickListTypeRepo;

        public PickListTypeService(
            IAuthenticationHelper authenticationHelper,
            IUnitOfWorkAsync unitOfWork,
            IPickListTypeRepository pickListTypeRepo
            )
        {
            _authenticationHelper = authenticationHelper;
            _unitOfWork = unitOfWork;
            _pickListTypeRepo = pickListTypeRepo;
        }

        #endregion

        #region Methods

        public IQueryable<PickListType> GetAllCategory()
        {
            return _pickListTypeRepo.TableAsNoTracking;
        }

        #endregion
    }
}
