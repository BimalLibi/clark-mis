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
    
        public Guid CreatedById { get; set; }
        public ApplicationUser CreatedBy { get; set; }
      
        public Guid? ModifiedById { get; set; }
        public virtual ApplicationUser ModifiedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsActive { get; set; }

        public Guid AndOnStationId { get; set; }
        public virtual AndOnStation AndOnStation { get; set; }
       
        public Guid AndOnIssueLevelId { get; set; }
        public virtual AndOnIssueLevel AndOnIssueLevel { get; set; }

        public DateTime IssueStartTime { get; set; }


        public Guid CreatedById_ForStatus { get; set; }
        public virtual ApplicationUser CreatedBy_ForStatus { get; set; }

        public Guid? ModifiedById_ForStatus { get; set; }
        public virtual ApplicationUser ModifiedBy_ForStatus { get; set; }
        public DateTime CreatedDate_ForStatus { get; set; }
        public DateTime? ModifiedDate_ForStatus { get; set; }
    }

  
}
