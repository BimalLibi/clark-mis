using System.Data.Entity.Core.Metadata.Edm;
using System.Xml.Serialization;
using ManufacturingInformationSystem.Entities.DTOModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository.Pattern.Repositories;
using System.Globalization;
using System.Collections;
using Repository.Pattern.UnitOfWork;

namespace Service.Pattern.Service
{
    public class LookUpService : ILookUpService
    {
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IApplicationUserRepository _applicationUserRepository;
        private readonly IApplicationRoleRepository _applicationRoleRepository;
        private readonly IApplicationModuleRepository _applicationModuleRepository;
        private readonly IApplicationRoleModuleRepository _applicationRoleModuleRepository;
        private readonly IApplicationUserRoleRepository _applicationUserRoleRepository;
        private readonly IStoredProcedureRepository _storedProcedureRepository;
        public LookUpService(
            IUnitOfWorkAsync unitOfWork,
            IApplicationUserRepository applicationUserRepository,
            IApplicationRoleRepository applicationRoleRepository,
            IApplicationModuleRepository applicationModuleRepository,
            IApplicationRoleModuleRepository applicationRoleModuleRepository,
            IApplicationUserRoleRepository applicationUserRoleRepository,
            IStoredProcedureRepository storedProcedureRepository)
        {
            this._unitOfWork = unitOfWork;
            this._applicationUserRepository = applicationUserRepository;
            this._applicationRoleRepository = applicationRoleRepository;
            this._applicationModuleRepository = applicationModuleRepository;
            this._applicationRoleModuleRepository = applicationRoleModuleRepository;
            this._applicationUserRoleRepository = applicationUserRoleRepository;
            this._storedProcedureRepository = storedProcedureRepository;
        }
    
        public bool CheckUserIsAdmin(Guid Id)
        {
            var query = (from arm in _applicationRoleModuleRepository.GetAllQueryable()
                         join am in _applicationModuleRepository.GetAllQueryable()
                            on arm.ApplicationModuleId equals am.Id
                         join aur in _applicationUserRoleRepository.GetAllQueryable()
                            on arm.ApplicationRoleId equals aur.RoleId
                         join au in _applicationUserRepository.GetAllQueryable()
                             on aur.UserId equals au.Id
                         where aur.UserId == Id && am.Name == "DashboardAdminAccess"
                         select arm).Count();
            if (query > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

       public List<ApplicationRoleDTO> GetAllUserRoles()
        {
            List<ApplicationRoleDTO> objApplicationRoleDTO = new List<ApplicationRoleDTO>();
            var query = this._applicationRoleRepository.GetAllQueryable().ToList();

            foreach (var item in query)
            {
                ApplicationRoleDTO objApplicationRole = new ApplicationRoleDTO();
                objApplicationRole.Id = item.Id;
                objApplicationRole.Name = item.Name;

                objApplicationRoleDTO.Add(objApplicationRole);
            }

            return objApplicationRoleDTO;
        }
    }
}
