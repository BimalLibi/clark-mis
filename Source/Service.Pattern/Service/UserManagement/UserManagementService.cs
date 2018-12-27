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
        private readonly IApplicationRoleModuleRepository _applicationRoleModuleRepository;
        private readonly IApplicationRoleRepository _applicationRoleRepository;
        private readonly IApplicationModuleRepository _applicationModuleRepository;
        private readonly IStoredProcedureRepository _storedProcedureRepository;
        private readonly IUserTypeRepository _userTypeRepository;
        private readonly IRoleManagementService _roleManagementService;
        private readonly IApplicationUserTypeRepository _applicationUserTypeRepository;
        private readonly IUserNotificationMatrixRepository _userNotificationMatrixRepository;

        public UserManagementService(
            IUnitOfWorkAsync unitOfWork,
            IApplicationUserRepository applicationUserRepository,
            IApplicationUserRoleRepository applicationUserRoleRepository,
            IApplicationRoleModuleRepository applicationRoleModuleRepository,
             IApplicationRoleRepository applicationRoleRepository,
            IApplicationModuleRepository applicationModuleRepository,
            IStoredProcedureRepository storedProcedureRepository,
            IAuthenticationHelper authenticationHelper,
            IUserTypeRepository userTypeRepository,
            IRoleManagementService roleManagementService,
            IApplicationUserTypeRepository applicationUserTypeRepository,
            IUserNotificationMatrixRepository userNotificationMatrixRepository
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            this._applicationUserRepository = applicationUserRepository;
            this._applicationUserRoleRepository = applicationUserRoleRepository;
            this._applicationRoleModuleRepository = applicationRoleModuleRepository;
            this._applicationRoleRepository = applicationRoleRepository;
            this._applicationModuleRepository = applicationModuleRepository;
            this._storedProcedureRepository = storedProcedureRepository;
            this._userTypeRepository = userTypeRepository;
            this._roleManagementService = roleManagementService;
            this._applicationUserTypeRepository = applicationUserTypeRepository;
            this._userNotificationMatrixRepository = userNotificationMatrixRepository;
        }
        public List<UserManagementDTO> GetAllUser()
        {
            List<UserManagementDTO> objUserManagements = new List<UserManagementDTO>();
            var objUserMgmnt = this._storedProcedureRepository.UserManagement_ListOfUsers();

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

        public List<string> GetUserModules(Guid id)
        {
         var modules = ((from arm in _applicationRoleModuleRepository.GetAllQueryable()
                        join aur in _applicationUserRoleRepository.GetAllQueryable()
                        on arm.ApplicationRoleId equals aur.RoleId
                        where aur.UserId == id
                        select arm.ApplicationModule.Name).ToList());
            return modules;
            
        }
        public UserDTO GetUserInfoById(Guid id)
        {
            UserDTO objUserDTO = new UserDTO();

            var query = this._applicationUserRepository.GetAllQueryable().Where(q => q.Id == id).FirstOrDefault();
            objUserDTO.Id = query.Id;
            objUserDTO.FirstName = query.FirstName;
            objUserDTO.LastName = query.LastName;
            objUserDTO.Email = query.Email;
            objUserDTO.UserName = query.UserName;
            objUserDTO.IsActive = query.IsActive;
            objUserDTO.CellPhone = query.PhoneNumber;
            objUserDTO.CellPhoneProvider = query.CellProviders;
            var userRoleIds = this._applicationUserRoleRepository.GetAllQueryable().Where(q => q.UserId == id).Select(q => q.RoleId).ToList();

            objUserDTO.RoleIds = userRoleIds;


            objUserDTO.UserNotificationMatrixList = this._userNotificationMatrixRepository.TableAsNoTracking.Where(q => q.UserId == id).ToList();

            return objUserDTO;
        }
        public bool EditUser(UserDTO model)
        {
            var query = this._applicationUserRepository.GetAllQueryable().Where(q => q.Id == model.Id).FirstOrDefault();
            query.FirstName = model.FirstName;
            query.LastName = model.LastName;
            query.IsActive = model.IsActive;
            query.Email = model.Email;
            query.CellProviders = model.CellPhoneProvider;
            query.PhoneNumber = model.CellPhone;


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

            var userNotificationList =
               this._userNotificationMatrixRepository.GetAllQueryable()
                   .Where(q => q.UserId == model.Id)
                   .ToList();

            foreach (var notification in userNotificationList)//Delete all the userRole
            {
                _userNotificationMatrixRepository.Delete(notification);
            }

            foreach (var notification in model.UserNotificationMatrixList)
            {
                UserNotificationMatrix matrixItem = new UserNotificationMatrix();
                matrixItem.Id = Guid.NewGuid();
                matrixItem.UserId = query.Id;
                matrixItem.CreatedById = _authenticationHelper.LoggedInUserID;
                matrixItem.CreatedDate = DateTime.Now;
                matrixItem.ModifiedById = _authenticationHelper.LoggedInUserID;
                matrixItem.ModifiedDate = DateTime.Now;
                matrixItem.AndOnCategoryId = notification.AndOnCategoryId;
                matrixItem.AndOnIssueLevelId = notification.AndOnIssueLevelId;
                matrixItem.AndOnLocationId = notification.AndOnLocationId;
                _userNotificationMatrixRepository.Insert(matrixItem);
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
            if (!string.IsNullOrEmpty(model.Email))
            {
                objApplicationUser.Email = model.Email.ToLower();
            }
            objApplicationUser.UserName = model.UserName;
            objApplicationUser.EmailConfirmed = true;
            objApplicationUser.PasswordHash = password;
            objApplicationUser.SecurityStamp = Guid.NewGuid().ToString();
            objApplicationUser.PhoneNumberConfirmed = false;
            objApplicationUser.TwoFactorEnabled = true;
            objApplicationUser.IsActive = model.IsActive;
            objApplicationUser.LockoutEnabled = true;
            objApplicationUser.AccessFailedCount = 0;
            objApplicationUser.PhoneNumber = model.CellPhone;
            objApplicationUser.CellProviders = model.CellPhoneProvider;

            //ApplicationUserRole objApplicationUserRole = new ApplicationUserRole();
            //objApplicationUserRole.RoleId = model.RoleId;
            //objApplicationUserRole.UserId = objApplicationUser.Id;

            this._applicationUserRepository.Insert(objApplicationUser);

            foreach (var roleId in model.RoleIds)
            {
                ApplicationUserRole objApplicationUserRole = new ApplicationUserRole();
                objApplicationUserRole.RoleId = roleId;
                objApplicationUserRole.UserId = objApplicationUser.Id;

                this._applicationUserRoleRepository.Insert(objApplicationUserRole);
            }

            foreach(var notification in model.UserNotificationMatrixList)
            {
                UserNotificationMatrix matrixItem = new UserNotificationMatrix();
                matrixItem.Id = Guid.NewGuid();
                matrixItem.UserId = objApplicationUser.Id;
                matrixItem.CreatedById = _authenticationHelper.LoggedInUserID;
                matrixItem.CreatedDate = DateTime.Now;
                matrixItem.ModifiedById = _authenticationHelper.LoggedInUserID;
                matrixItem.ModifiedDate = DateTime.Now;
                matrixItem.AndOnCategoryId = notification.AndOnCategoryId;
                matrixItem.AndOnIssueLevelId = notification.AndOnIssueLevelId;
                matrixItem.AndOnLocationId = notification.AndOnLocationId;
                _userNotificationMatrixRepository.Insert(matrixItem);
            }

            return this._unitOfWork.Commit();
        }

        public bool CreatePassCode(Guid id, string passCode)
        {
            var query = this._applicationUserRepository.GetAllQueryable().Where(q => q.Id == id).FirstOrDefault();
            query.PassCode = passCode;

            this._applicationUserRepository.Update(query);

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
        public bool checkEmailExist(string email,Guid userId)
        {
            var isAvailable = true;
            if (email != "")
            {
                var query = (from ar in _applicationUserRepository.GetAllQueryable()
                             where ar.Email == email
                             select ar).FirstOrDefault();

                if (userId != Guid.Empty)
                {
                    query = (from ar in _applicationUserRepository.GetAllQueryable()
                             where ar.Email == email && ar.Id != userId
                             select ar).FirstOrDefault();
                }

                if (query == null)
                {
                    isAvailable = false;
                }
            }
            return isAvailable;
        }


        public bool checkUserName(string userName,Guid userId)
        {
            var isAvailable = true;
            if (userName != "")
            {
                var query = (from ar in _applicationUserRepository.GetAllQueryable()
                             where ar.UserName == userName
                             select ar).FirstOrDefault();

                if(userId!=Guid.Empty)
                {
                    query = (from ar in _applicationUserRepository.GetAllQueryable()
                             where ar.UserName == userName && ar.Id !=userId
                             select ar).FirstOrDefault();
                }

                if (query == null)
                {
                    isAvailable = false;
                }
            }
            return isAvailable;
        }
        public bool checkUserExist(Guid id)
        {
            var isAvailable = true;
            if (id != Guid.Empty)
            {
                var query = (from ar in _applicationUserRepository.GetAllQueryable()
                             where ar.Id == id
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
