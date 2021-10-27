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
    public class QualityModuleService : IQualityModuleService
    {
        private IQualityModuleRepository _qualityModuleRepository;
        private readonly IProjectSheetQualityModuleDetailRepository _projectSheetQualityModuleDetailRepository;

        #region Initialization
        public QualityModuleService(
            IQualityModuleRepository qualityModuleRepository
, IProjectSheetQualityModuleDetailRepository projectSheetQualityModuleDetailRepository)
        {
            this._qualityModuleRepository = qualityModuleRepository;
            _projectSheetQualityModuleDetailRepository = projectSheetQualityModuleDetailRepository;
        }

        #endregion

        #region

        public IQueryable<QualityModule> GetAll()
        {
            return _qualityModuleRepository.TableAsNoTracking;
        }
        public QualityModule GetById(Guid Id)
        {
            return this._qualityModuleRepository.Find(Id);
        }

        public QualityModule GetByName(string moduleName)
        {
            return this._qualityModuleRepository
                .TableAsNoTracking
                .Where(x => x.Name.Equals(moduleName)).FirstOrDefault();
        }
        #endregion

        
    }
}
