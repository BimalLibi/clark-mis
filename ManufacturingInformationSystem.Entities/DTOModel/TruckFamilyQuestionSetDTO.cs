using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{

    public class TruckFamilyQuestionSetDTO
    {
        public string TruckFamily { get; set; }
        public Guid Quality1 { get; set; }
        public Guid Quality2 { get; set; }
    }
    
}
