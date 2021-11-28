using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class QualityModuleReport2and3ClosedateQAModelDTO
    {
        public string QAPersonName { get; set; }
        public string QualityModuleName { get; set; }
        public DateTime? ProjectCloseDate { get; set; }
    }
}
