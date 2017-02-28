using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class ApplicationRoleDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }

    public class ApplicationModuleDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Caption { get; set; }
        public int OrderNumber { get; set; }
    }

    public class ApplicationRoleModuleDTO
    {
        public Guid Id { get; set; }
        public Guid RoleId { get; set; }
        public Guid ModuleId { get; set; }
        public string RoleName { get; set; }
        public string ModuleName { get; set; }
    }
}
