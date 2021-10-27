using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class QualityModuleWorkflowIssueRemaningPrintDTO
    {
        public string ProjectNumber { get; set; }
        public string SerialNumber { get; set; }
        public DateTime PrintedDate { get; set; }
    }
}
