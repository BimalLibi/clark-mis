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
    public interface IRoleManagementService
    {
        List<ApplicationRoleDTO> GetAllRole();
        List<ApplicationModuleDTO> GetAllModule();
        ApplicationRoleDTO GetRoleById(Guid id);
        ApplicationModuleDTO GetModuleById(Guid id);
        bool EditModule(ApplicationModule model);
        bool EditRole(ApplicationRole model);
        bool CreateRole(ApplicationRole model);
        bool CreateModule(ApplicationModule model);
        bool DeleteModule(Guid id);
        bool DeleteRole(Guid id);
        bool IsAutoAssignPartsCodeForDealer(List<Guid> rolesIds);
        bool AllowViewingForecastHistory(List<Guid> rolesIds);
    }
}
