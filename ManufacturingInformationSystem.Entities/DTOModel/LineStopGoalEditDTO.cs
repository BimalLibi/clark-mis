using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class LineStopGoalEditDTO
    {
        public Guid HVLineStopGoalId { get; set; }
        public Guid LVLineStopGoalId { get; set; }
        public DateTime TaktTimeDate { get; set; }
        public int HVLineTarget { get; set; }
        public int LVLineTarget { get; set; }
    }
}
