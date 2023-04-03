using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class ProcessSheetQualityModuleValidationDTO
    {
        public bool IsValid { get; set; }
        public string ValidationMessage { get; set; }
    }


    public class ProcessSheetQualityModuleReturnToAdjustValidationDTO
    {
        public bool IsValid { get; set; }
        public string ValidationMessage { get; set; }
    }
}
