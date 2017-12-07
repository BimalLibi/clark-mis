using ManufacturingInformationSystem.Entities.Model;
using Repository.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class AndOnDTO
    {
        public Guid Id { get; set; }
       
        public string Name { get; set; }
       
        public string Code { get; set; }
       
        public Guid AndOnLocationId { get; set; }
        public AndOnLocation AndOnLocation { get; set; }
        public DateTime IssueStartTime { get; set; }
        public Guid AndOnStationId { get; set; }
        public virtual AndOnStation AndOnStation { get; set; }
       
        public Guid AndOnIssueLevelId { get; set; }
        public virtual AndOnIssueLevel AndOnIssueLevel { get; set; }

 
       
    }

    public class LocationMapDTO
    {
        public Guid LocationId { get; set; }
        public string LocationName { get; set; }
        public string FullCycleCount { get; set; }
        public string Duration { get; set; }
        public List<AndOnDTO> Station { get; set; }
    }
}
