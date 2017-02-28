using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManufacturingInformationSystem.Entities.DTOModel;

namespace Service.Pattern.Service
{
    public interface ILookUpService
    {
        bool CheckUserIsAdmin(Guid Id);
        List<ApplicationRoleDTO> GetAllUserRoles();
    }
}
