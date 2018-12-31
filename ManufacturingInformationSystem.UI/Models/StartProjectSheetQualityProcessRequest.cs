using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ManufacturingInformationSystem.UI.Models
{
    public class StartProjectSheetQualityProcessRequest
    {
        public string ProjectNumber { get; set; }
        public Guid QualityModuleId { get; set; }
    }
}