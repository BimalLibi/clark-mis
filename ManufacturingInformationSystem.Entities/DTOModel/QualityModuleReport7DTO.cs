using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class QualityModuleReport7DTO
    {
        public int SN { get; set; } = 0;
        public string Project { get; set; }
        public string SerialNumber { get; set; }       
        public string TruckFamily { get; set; }
        public string QAPerson { get; set; }
        public string Comment { get; set; }
        public string ProjectCloseDate { get; set; }
        public Guid ProjectSheetId { get; set; }
        public string HadIssue { get; set; }
    }
}
