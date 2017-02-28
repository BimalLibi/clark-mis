using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Identity;
using Repository.Pattern.Infrastructure.Core;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service
{
    public class UserManagementService : IUserManagementService
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IApplicationUserRepository _applicationUserRepository;
        private readonly IApplicationUserRoleRepository _applicationUserRoleRepository;
        private readonly IApplicationRoleRepository _applicationRoleRepository;
        private readonly IApplicationModuleRepository _applicationModuleRepository;
        private readonly IStoredProcedureRepository _storedProcedureRepository;
        private readonly IUserTypeRepository _userTypeRepository;
        private readonly IRoleManagementService _roleManagementService;
        private readonly IApplicationUserTypeRepository _applicationUserTypeRepository;

        public UserManagementService(
            IUnitOfWorkAsync unitOfWork,
            IApplicationUserRepository applicationUserRepository,
            IApplicationUserRoleRepository applicationUserRoleRepository,
            IApplicationRoleRepository applicationRoleRepository,
            IApplicationModuleRepository applicationModuleRepository,
            IStoredProcedureRepository storedProcedureRepository,
            IAuthenticationHelper authenticationHelper,
            IUserTypeRepository userTypeRepository,
            IRoleManagementService roleManagementService,
            IApplicationUserTypeRepository applicationUserTypeRepository
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            this._applicationUserRepository = applicationUserRepository;
            this._applicationUserRoleRepository = applicationUserRoleRepository;
            this._applicationRoleRepository = applicationRoleRepository;
            this._applicationModuleRepository = applicationModuleRepository;
            this._storedProcedureRepository = storedProcedureRepository;
            this._userTypeRepository = userTypeRepository;
            this._roleManagementService = roleManagementService;
            this._applicationUserTypeRepository = applicationUserTypeRepository;
        }
        public List<UserManagementDTO> GetAllUser()
        {
            List<UserManagementDTO> objUserManagements = new List<UserManagementDTO>();
            var objUserMgmnt = this._storedProcedureRepository.UserManagement_ListOfUsers(this._authenticationHelper.LoggedInUserID);

            //foreach (var item in objUserMgmnt)
            //{
            //    UserManagementDTO objUserManagement = new UserManagementDTO();
            //    objUserManagement.DealerCodes = objUserMgmnt.Where(q => q.Id == item.Id).Select(e => e.DealerCode).ToList();

            //    //List<int> parts = new List<int>();
            //    //foreach (var dealerCode in objUserManagement.DealerCodes)
            //    //{
            //    //    foreach (var partCodes in this._storedProcedureRepository.GetPartsCodeByDealerCode(dealerCode))
            //    //    {
            //    //        parts.Add(partCodes);
            //    //    }
            //    //}
            //    //objUserManagement.PartCodes = parts;
            //    objUserManagement.FullName = item.FullName;
            //    objUserManagement.UserName = item.UserName;
            //    objUserManagement.Type = item.Type;
            //    objUserManagement.Id = item.Id;

            //    objUserManagements.Add(objUserManagement);
            //}


            return objUserMgmnt;
        }
        public UserDTO GetUserInfoById(Guid id)
        {
            UserDTO objUserDTO = new UserDTO();

            var query = this._applicationUserRepository.GetAllQueryable().Where(q => q.Id == id).FirstOrDefault();
            objUserDTO.Id = query.Id;
            objUserDTO.FirstName = query.FirstName;
            objUserDTO.LastName = query.LastName;
            objUserDTO.Email = query.Email;
            objUserDTO.IsActive = query.IsActive;

            var userType = this._applicationUserTypeRepository.GetAllQueryable().Where(q => q.ApplicationUserId == id).FirstOrDefault();
            objUserDTO.TypeId = userType.UserTypeId;
            var userRoleIds = this._applicationUserRoleRepository.GetAllQueryable().Where(q => q.UserId == id).Select(q => q.RoleId).ToList();

            objUserDTO.RoleIds = userRoleIds;

            return objUserDTO;
        }
        public bool EditUser(UserDTO model)
        {
            var query = this._applicationUserRepository.GetAllQueryable().Where(q => q.Id == model.Id).FirstOrDefault();
            query.FirstName = model.FirstName;
            query.LastName = model.LastName;
            query.IsActive = model.IsActive;

            var userTypeName = this._userTypeRepository.GetAllQueryable().Where(q => q.Id == model.TypeId).Select(e => e.Name).FirstOrDefault();
            var userType = this._applicationUserTypeRepository.GetAllQueryable().Where(q => q.ApplicationUserId == model.Id).FirstOrDefault();
            if (userType.UserTypeId != model.TypeId)
            {
                userType.UserTypeId = model.TypeId;
                _applicationUserTypeRepository.Update(userType);
            }

            //var userRoleQuery = this._applicationUserRoleRepository.GetAllQueryable().Where(q => q.UserId == model.Id).FirstOrDefault();
            ApplicationUserRole objApplicationUserRole = null;
            //if (userRoleQuery.RoleId != model.RoleId)
            //{
            //    this._applicationUserRoleRepository.Delete(userRoleQuery);
            //    objApplicationUserRole = new ApplicationUserRole();
            //    objApplicationUserRole.RoleId = model.RoleId;
            //    objApplicationUserRole.UserId = model.Id;
            //}

            var userRolesList =
                this._applicationUserRoleRepository.GetAllQueryable()
                    .Where(q => q.UserId == model.Id)
                    .ToList();
            foreach (var userRole in userRolesList)//Delete all the userRole
            {
                if (!model.RoleIds.Contains(userRole.RoleId))
                {
                    this._applicationUserRoleRepository.Delete(userRole);
                }
            }


            this._applicationUserRepository.Update(query);

            foreach (var roleId in model.RoleIds)//Add userRole
            {
                if (!userRolesList.Any(c => c.RoleId == roleId))
                {
                    objApplicationUserRole = new ApplicationUserRole();
                    objApplicationUserRole.RoleId = roleId;
                    objApplicationUserRole.UserId = query.Id;
                    this._applicationUserRoleRepository.Insert(objApplicationUserRole);
                }
            }
            //this._dealerRegistrationRepository.Update(dealerRegistrationQuery);
            //this._applicationRoleRepository.Update(query);
            return this._unitOfWork.Commit();
        }
        public bool CreateUser(UserDTO model, string password)
        {
            ApplicationUser objApplicationUser = new ApplicationUser();
            objApplicationUser.Id = Guid.NewGuid();
            objApplicationUser.FirstName = model.FirstName;
            objApplicationUser.LastName = model.LastName;
            objApplicationUser.UserName = model.Email;
            objApplicationUser.Email = model.Email;
            objApplicationUser.EmailConfirmed = false;
            objApplicationUser.PasswordHash = password;
            objApplicationUser.SecurityStamp = Guid.NewGuid().ToString();
            objApplicationUser.PhoneNumberConfirmed = false;
            objApplicationUser.TwoFactorEnabled = true;
            objApplicationUser.IsActive = model.IsActive;
            objApplicationUser.LockoutEnabled = true;
            objApplicationUser.AccessFailedCount = 0;

            //ApplicationUserRole objApplicationUserRole = new ApplicationUserRole();
            //objApplicationUserRole.RoleId = model.RoleId;
            //objApplicationUserRole.UserId = objApplicationUser.Id;

            var userTypeName = this._userTypeRepository.GetAllQueryable().Where(q => q.Id == model.TypeId).Select(e => e.Name).FirstOrDefault();


            this._applicationUserRepository.Insert(objApplicationUser);

            foreach (var roleId in model.RoleIds)
            {
                ApplicationUserRole objApplicationUserRole = new ApplicationUserRole();
                objApplicationUserRole.RoleId = roleId;
                objApplicationUserRole.UserId = objApplicationUser.Id;

                this._applicationUserRoleRepository.Insert(objApplicationUserRole);
            }

            ApplicationUserType objApplicationUserType = new ApplicationUserType();
            objApplicationUserType.Id = Guid.NewGuid();
            objApplicationUserType.UserTypeId = model.TypeId;
            objApplicationUserType.ApplicationUserId = objApplicationUser.Id;

            this._applicationUserTypeRepository.Insert(objApplicationUserType);

            return this._unitOfWork.Commit();
        }
        public List<Guid> GetApplicationUserRole(Guid userId)
        {
            var list = new List<Guid>();
            list =
                _applicationUserRoleRepository.GetAllQueryable()
                    .Where(x => x.UserId == userId)
                    .Select(y => y.RoleId)
                    .ToList();
            return list;
        }
        public bool checkEmailExist(string email)
        {
            var isAvailable = true;
            if (email != "")
            {
                var query = (from ar in _applicationUserRepository.GetAllQueryable()
                             where ar.Email == email
                             select ar).FirstOrDefault();

                if (query == null)
                {
                    isAvailable = false;
                }
            }
            return isAvailable;
        }
        public bool ResetPassword(Guid userId, string password)
        {
            var query = this._applicationUserRepository.GetAllQueryable().Where(q => q.Id == userId).FirstOrDefault();
            query.PasswordHash = password;
            this._applicationUserRepository.Update(query);
            return this._unitOfWork.Commit();
        }

        public List<UserType> GetUserTypes()
        {
            return _userTypeRepository.GetAllQueryable().OrderBy(q => q.Name).ToList();
        }

        public List<ApplicationRole> GetApplicationRoles()
        {
            return _applicationRoleRepository.GetAllQueryable().Where(w => w.IsVisible == true).OrderBy(q => q.Name).ToList();
        }

        public void UpdateEmailConfirmed(Guid guid)
        {
            var user = _applicationUserRepository.GetAllQueryable().Where(q => q.Id == guid).FirstOrDefault();
            user.EmailConfirmed = true;
            _applicationUserRepository.Update(user);
        }
    }
}
