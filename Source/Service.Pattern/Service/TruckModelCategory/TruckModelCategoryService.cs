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
    public class TruckModelCategoryService : ITruckModelCategoryService
    {
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly ITruckModelCategoryRepository _truckMCRepo;

        public TruckModelCategoryService(
            IAuthenticationHelper authenticationHelper,
            IUnitOfWorkAsync unitOfWork,
            ITruckModelCategoryRepository truckMCRepo
            )
        {
            _authenticationHelper = authenticationHelper;
            _unitOfWork = unitOfWork;
            _truckMCRepo = truckMCRepo;
        }

        #endregion

        #region Methods

        public IQueryable<TruckModelCategory> GetAllCategory()
        {
            return _truckMCRepo.TableAsNoTracking;
        }

        #endregion
    }
}
