using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class QualityModuleReturnToAdjustStatusDTO
    {
        public bool IsReturnedToAdjust { get; set; }
        public bool IsSentBackToRecheck { get; set; }
    }
}
