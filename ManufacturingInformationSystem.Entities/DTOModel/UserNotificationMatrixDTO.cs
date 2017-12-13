using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class UserNotificationMatrixDTO
    {
        public string Message { get; set; }
        public Guid UserId { get; set; }
        public string PhoneNumber { get; set; }
        public Guid? CellphoneProvider { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }
}
