using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class TruckModelQuestionRangeDTO
    {
        public Guid? TruckModelId { get; set; }
        public Guid TruckFamilyQualiytModuleQuestionRangeId { get; set; }
    }
}
