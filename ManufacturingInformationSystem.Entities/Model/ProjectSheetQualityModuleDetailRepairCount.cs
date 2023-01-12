using Repository.Identity;
using Repository.Pattern.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.Model
{
    public class ProjectSheetQualityModuleDetailRepairCount : IObjectState
    {
        public Guid Id { get; set; }
        [ForeignKey("ProjectSheetQualityModuleDetail")]
        [Required]
        public Guid ProjectSheetQualityModuleDetailId { get; set; }

        public virtual ProjectSheetQualityModuleDetail ProjectSheetQualityModuleDetail { get; set; }

        public int RepairCount { get; set; }
        [ForeignKey("CreatedByUser")]
        
        public Guid? CreatedBy { get; set; }
        public virtual ApplicationUser CreatedByUser { get; set; }
        [ForeignKey("ModifiedByUser")]
        public Guid? ModifiedBy { get; set; }
        public virtual ApplicationUser ModifiedByUser { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        [NotMapped]
        public ObjectState ObjectState
        {
            get;
            set;
        }

    }
}
