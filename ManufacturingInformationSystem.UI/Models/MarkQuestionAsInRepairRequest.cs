using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ManufacturingInformationSystem.UI.Models
{
    public class MarkQuestionAsInRepairRequest
    {
        public Guid ProjectSheetQualityModuleDetailId { get; set; }
        public string Comment { get; set; }
    }
}