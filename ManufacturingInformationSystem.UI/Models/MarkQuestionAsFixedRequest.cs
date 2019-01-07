using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ManufacturingInformationSystem.UI.Models
{
    public class MarkQuestionAsFixedRequest
    {
        public Guid ProjectSheetQualityModuleDetailId { get; set; }
        public Guid AdjustmentRootCauseId { get; set; }
        public string Comment { get; set; }
    }
}