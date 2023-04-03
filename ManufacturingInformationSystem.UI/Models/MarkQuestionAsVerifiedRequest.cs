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

        public Guid ProjectSheetQualityModuleId { get; set; }
        public Guid ProjectSheetId { get; set; }
        public Guid StationId { get; set; }
        public Guid UserId { get; set; }
    }



    public class ReturnToAdjust
    {
        public Guid ProjectSheetQualityModuleId { get; set; }
        public Guid UserId { get; set; }
    }

    public class ReturnToAdjustDTO
    {
        public Guid ProjectSheetId { get; set; }
        public int ReturnToAdjustCount { get; set; }
    }
}