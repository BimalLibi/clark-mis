using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class AndOnReportDTO
    {
        public Guid AndOnEventId { get; set; }
        public Guid AndOnStationId { get; set; }
        public string AndOnStationName { get; set; }

        public Guid AndOnCategoryId { get; set; }

        public string AndOnCategory { get; set; }
        public Guid AndOnLocationId { get; set; }

        public string AndOnLocationName { get; set; }

        public Guid AndOnIssueLevelId { get; set; }
        public string AndOnIssueLevel { get; set; }
        public DateTime IssueStartTime { get; set; }
        public DateTime IssueEndTime { get; set; }
        public string Comments { get; set; }
        public int? StoppageDuration { get; set; }
        public int Duration { get; set; }
        public bool IsResolved { get; set; }
        public int ResponseTime { get; set; }
        public int ResponseStoppageDuration { get; set; }
    }
}
