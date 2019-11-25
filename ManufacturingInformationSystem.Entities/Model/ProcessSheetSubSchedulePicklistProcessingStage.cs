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
    [Table("ProcessSheetSubSchedulePicklistProcessingStage")]
    public class ProcessSheetSubSchedulePicklistProcessingStage : IObjectState
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [ForeignKey("ProcessSheetSubSchedulePicklist")]
        public Guid ProcessSheetSubSchedulePicklistId { get; set; }
        public virtual ProcessSheetSubSchedulePicklist ProcessSheetSubSchedulePicklist { get; set; }

        [Required]
        [ForeignKey("SubScheduleProcessingStage")]
        public Guid SubScheduleProcessingStageId { get; set; }
        public virtual SubScheduleProcessingStage SubScheduleProcessingStage { get; set; }

        [Required]
        public bool IsCompleted { get; set; }

        [Required]
        public bool IsRequired { get; set; }

        [Required]
        [ForeignKey("CreatedByUser")]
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
