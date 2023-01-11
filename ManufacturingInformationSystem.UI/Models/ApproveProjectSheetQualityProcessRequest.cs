using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ManufacturingInformationSystem.UI.Models
{
    public class ApproveProjectSheetQualityProcessRequest
    {
        public Guid ProjectSheetQualityModuleId { get; set; }

        public Guid ProjectSheetId { get; set; }
        public Guid StationId { get; set; }

        public Guid UserId { get; set; }
    }
}