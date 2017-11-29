using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class UserManagementDTO
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Passcode { get; set; }
        public string Roles { get; set; }
        public string FullName { get; set; }
        public string UserType { get; set; }
        public bool IsActive { get; set; }
    }

    public class UserDTO
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public List<string> DealerCodes { get; set; }
        public List<int> PartCodes { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public Guid RoleId { get; set; }
        public List<Guid> RoleIds { get; set; } 
        //public Guid TypeId { get; set; }
        public bool IsActive { get; set; }
        public string CellPhone { get; set; }
        public Guid? CellPhoneProvider { get; set; }

        public List<UserNotificationMatrixDTO> UserNotificationMatrixList { get; set; }
        public UserDTO()
        {
            this.UserNotificationMatrixList = new List<UserNotificationMatrixDTO>();
        }
    }

    public class UserNotificationMatrixDTO
    {
        public Guid CategoryId { get; set; }
        public Guid ColorId { get; set; }
        public Guid LineId { get; set; }
    }

    public class UserTypeDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
    public class PartsDTO
    {
        public string Id { get; set; }
        public string Code { get; set; }
    }

    public class EmailTemplateDTO
    {
        public string FirstName { get; set; }
        public string Password { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }

        public string Message { get; set; }
        public string Url { get; set; }

    }

    public class EmailTemplateForReviewDTO
    {
        public string FirstName { get; set; }
        public string ECRNumber { get; set; }
        public string Comment { get; set; }
        public string RequestorEmail { get; set; }
        public string Subject { get; set; }
        public ValidationDTO Result { get; set; }

        public EmailTemplateForReviewDTO()
        {
            Result = new ValidationDTO();
        }

    }
}
