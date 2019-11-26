using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class ProcessSheetSubSchedulesDTO
    {
        public Guid ProjectSheetId { get; set; }
        public DateTime ScheduledDate { get; set; }
        public bool IsDisplayed { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid? ModifiedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
