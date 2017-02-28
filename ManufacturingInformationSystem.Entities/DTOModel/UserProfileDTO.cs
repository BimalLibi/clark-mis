using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class UserProfileDTO
    {
        public Guid Id { get; set; }
        public string Username { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserOrganizationUrl { get; set; }
        public string UserOrganizationContact { get; set; }
        public string UserOrganizationAddress { get; set; }
        public string UserOrganizationCode { get; set; }
        public string UserOrganizationName { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
    }
}
