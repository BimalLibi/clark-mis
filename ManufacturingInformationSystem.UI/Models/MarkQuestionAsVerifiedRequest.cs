using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ManufacturingInformationSystem.UI.Models
{
    public class MarkQuestionAsVerifiedRequest
    {
        public Guid ProjectSheetQualityModuleDetailId { get; set; }
        public string Comment { get; set; }
        public decimal? EnteredValue { get; set; }

        public Guid QualityCheckResultId { get; set; }

        public List<Guid> PicklistIds { get; set; }
    }
}