using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class RecordAnswerDTO
    {
        public Guid ProjectSheetQualityModuleDetailId { get; set; }
        public decimal? EnteredValue { get; set; }
        public Guid QualityCheckResultId { get; set; }
        public string Comment { get; set; }

        public List<Guid> PicklistIds { get; set; }
    }
}
