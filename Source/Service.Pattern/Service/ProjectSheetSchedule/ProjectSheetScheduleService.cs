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
    public class ProjectSheetScheduleService : IProjectSheetScheduleService
    {
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IProjectSheetScheduleRepository _projectSheetScheduleRepository;
        private readonly IProjectSheetRepository _projectSheetRepository;

        public ProjectSheetScheduleService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IProjectSheetScheduleRepository projectSheetScheduleRepository,
            IProjectSheetRepository projectSheetRepository
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            this._projectSheetScheduleRepository = projectSheetScheduleRepository;
            this._projectSheetRepository = projectSheetRepository;
        }

        #endregion

        #region ProjectSheetSchedule

       

        #endregion


    }
}
