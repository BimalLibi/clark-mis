using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ManufacturingInformationSystem.UI.Models
{
    public class ResetQuestionRequestDTO
    {
        public Guid ProjectSheetQualityModuleDetailId { get; set; }
        public Guid ProjectSheetId { get; set; }
        public Guid UserId { get; set; }
    }
}