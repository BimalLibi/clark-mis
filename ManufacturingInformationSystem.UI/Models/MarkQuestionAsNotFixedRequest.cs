using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ManufacturingInformationSystem.UI.Models
{
    public class MarkQuestionAsNotFixedRequest
    {
        public Guid ProjectSheetQualityModuleDetailId { get; set; }
        public string Comment { get; set; }
    }
}