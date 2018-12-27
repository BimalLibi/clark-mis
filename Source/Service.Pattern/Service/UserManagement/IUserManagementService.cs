using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Identity;

namespace Service.Pattern.Service
{
    public interface IUserManagementService
    {
        List<UserManagementDTO> GetAllUser();
        List<string> GetUserModules(Guid id);
        bool EditUser(UserDTO model);
        bool CreateUser(UserDTO model, string password);
        bool CreatePassCode(Guid id, string passCode);
        bool checkEmailExist(string email, Guid userId);
        bool checkUserExist(Guid id);
        UserDTO GetUserInfoById(Guid id);
        List<Guid> GetApplicationUserRole(Guid userId);
        List<ApplicationRole> GetApplicationRoles();
        bool ResetPassword(Guid userId, string password);
        bool checkUserName(string userName,Guid userId);

        List<UserType> GetUserTypes();

        void UpdateEmailConfirmed(Guid guid);
    }
}
