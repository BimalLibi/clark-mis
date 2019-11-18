using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class TaktTimeListDTO
    {
     
        public string MonthYear { get; set; }
        public Guid HVTaktTimeId { get; set; }
        public int HVTarget { get; set; }
        public Guid LVTaktTimeId { get; set; }
        public int LVTarget { get; set; }
    }
}
