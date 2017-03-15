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
using System.Data.Entity.Infrastructure;

namespace Service.Pattern.Service
{
    public class EngineerProjectSheetDetailService : IEngineerProjectSheetDetailService
    {
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IStoredProcedureRepository _storeProcedureRepository;

        public EngineerProjectSheetDetailService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IStoredProcedureRepository storeProcedureRepository
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            this._storeProcedureRepository = storeProcedureRepository;
        }

        #endregion

        #region ProjectSheet

        public List<VariantOptionDTO> GetRelevantVariantOptionByProjectSheet(string projectNumberId)
        {
            return _storeProcedureRepository.GetVariantOptionByProjectSheet(projectNumberId);
        }
        public List<CBOMDTO> GetRelevantCBOMByProjectSheet(string projectNumberId)
        {
            return _storeProcedureRepository.GetCBOMByProjectSheet(projectNumberId);
        }
        public List<PickListDTO> GetRelevantPickListByProjectSheet(string projectNumberId)
        {
            return _storeProcedureRepository.GetPickListByProjectSheet(projectNumberId);
        }

        #endregion


    }
}
