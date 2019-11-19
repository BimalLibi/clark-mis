using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class LineStopGoalListDTO
    {
        public DateTime TaktTimeDate { get; set; }
        public Guid HVLineStopGoalId { get; set; }
        public int HVTarget { get; set; }
        public Guid LVLineStopGoalId { get; set; }
        public int LVTarget { get; set; }
    }
}
