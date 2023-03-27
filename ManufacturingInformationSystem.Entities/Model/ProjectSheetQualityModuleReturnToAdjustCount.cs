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
    public class ProjectSheetQualityModuleReturnToAdjustCount :  IObjectState
    {
        [Required]
        public Guid Id { get; set; }
        [ForeignKey("ProjectSheetQualityModule")]
        [Required]
        public Guid ProjectSheetQualityModuleId { get; set; }
        public virtual ProjectSheetQualityModule ProjectSheetQualityModule { get; set; }

        public int Count { get; set; }

        [ForeignKey("CreatedByUser")]
        [Required]
        public Guid CreatedBy { get; set; }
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
