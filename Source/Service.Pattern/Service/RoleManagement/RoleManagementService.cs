
using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Identity;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service
{
    public class RoleManagementService : IRoleManagementService
    {
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IApplicationUserRepository _applicationUserRepository;
        private readonly IApplicationRoleRepository _applicationRoleRepository;
        private readonly IApplicationModuleRepository _applicationModuleRepository;
        private readonly IStoredProcedureRepository _storedProcedureRepository;
        private readonly IApplicationRoleModuleRepository _applicationRoleModuleRepository;
        public RoleManagementService(
            IUnitOfWorkAsync unitOfWork,
            IApplicationUserRepository applicationUserRepository,
            IApplicationRoleRepository applicationRoleRepository,
            IApplicationModuleRepository applicationModuleRepository,
            IStoredProcedureRepository storedProcedureRepository,
            IApplicationRoleModuleRepository applicationRoleModuleRepository
            )
        {
            this._unitOfWork = unitOfWork;
            this._applicationUserRepository = applicationUserRepository;
            this._applicationRoleRepository = applicationRoleRepository;
            this._applicationModuleRepository = applicationModuleRepository;
            this._storedProcedureRepository = storedProcedureRepository;
            this._applicationRoleModuleRepository = applicationRoleModuleRepository;
        }
        public List<ApplicationRoleDTO> GetAllRole()
        {
            var objApplicationRoles = this._applicationRoleRepository.GetAllQueryable().Select(q => new ApplicationRoleDTO{ Id = q.Id, Name = q.Name }).ToList();

            return objApplicationRoles;
        }

        public List<ApplicationModuleDTO> GetAllModule()
        {
            var objApplicationModules = this._applicationModuleRepository.GetAllQueryable().Select(q => new ApplicationModuleDTO { Id = q.Id, Name = q.Name, Caption = q.Caption, OrderNumber = q.OrderNumber }).ToList();

            return objApplicationModules;
        }

        public ApplicationRoleDTO GetRoleById(Guid id)
        {
            var objApplicationRole = this._applicationRoleRepository.GetAllQueryable().Where(q => q.Id == id).Select(q => new ApplicationRoleDTO { Id = q.Id, Name = q.Name }).FirstOrDefault();

            return objApplicationRole;
        }

        public ApplicationModuleDTO GetModuleById(Guid id)
        {
            var objApplicationModule = this._applicationModuleRepository.GetAllQueryable().Where(q => q.Id == id).Select(q => new ApplicationModuleDTO { Id = q.Id, Name = q.Name, Caption = q.Caption, OrderNumber = q.OrderNumber }).FirstOrDefault();

            return objApplicationModule;
        }
        
        public bool EditModule(ApplicationModule model)
        {
            var query = this._applicationModuleRepository.GetAllQueryable().Where(q => q.Id == model.Id).FirstOrDefault();

            query.Name = model.Name;
            query.Caption = model.Caption;
            query.OrderNumber = model.OrderNumber;

            this._applicationModuleRepository.Update(query);
            return _unitOfWork.Commit();
        }

        public bool EditRole(ApplicationRole model)
        {
            var query = this._applicationRoleRepository.GetAllQueryable().Where(q => q.Id == model.Id).FirstOrDefault();

            query.Name = model.Name;

            this._applicationRoleRepository.Update(query);
            return this._unitOfWork.Commit();
        }

        public bool CreateRole(ApplicationRole model)
        {
            model.Id = Guid.NewGuid();

            this._applicationRoleRepository.Insert(model);
            return this._unitOfWork.Commit();
        }

        public bool CreateModule(ApplicationModule model)
        {
            model.Id = Guid.NewGuid();

            this._applicationModuleRepository.Insert(model);
            return this._unitOfWork.Commit();
        }

        public bool DeleteModule(Guid id)
        {
            this._applicationModuleRepository.Delete(id);
            return this._unitOfWork.Commit();
        }

        public bool DeleteRole(Guid id)
        {
            this._applicationRoleRepository.Delete(id);
            return this._unitOfWork.Commit();
        }

        public bool IsAutoAssignPartsCodeForDealer(List<Guid>rolesIds )
        {
            //var autoAssignModule =
            //    _applicationModuleRepository.GetAllQueryable()
            //        .Where(x => x.Name == "AutoAssignPartsCodeForDealer")
            //        .FirstOrDefault()
            //        .Id;

            var ok = false;
            var list =
                _applicationRoleModuleRepository.GetAllQueryable()
                    .Where(
                        x =>
                            rolesIds.Contains(x.ApplicationRoleId) &&
                            x.ApplicationModule.Name == "AutoAssignPartsCodeForDealer").ToList();
                   
            if (list.Any())
            {
                ok = true;
            }
            return ok;
        }

        public bool AllowViewingForecastHistory(List<Guid> rolesIds)
        {
            var ok = false;
            var list =
                _applicationRoleModuleRepository.GetAllQueryable()
                    .Where(
                        x =>
                            rolesIds.Contains(x.ApplicationRoleId) &&
                            x.ApplicationModule.Name == "AllowViewingForecastHistory").ToList();

            if (list.Any())
            {
                ok = true;
            }
            return ok; 
        }

    }
}
