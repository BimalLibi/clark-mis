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
    [Table("ProcessSheetCTWTSchedulePicklistProcessingStage")]
    public class ProcessSheetCTWTSchedulePicklistProcessingStage : IObjectState
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [ForeignKey("ProcessSheetCTWTSchedulePicklist")]
        public Guid ProcessSheetCTWTSchedulePicklistId { get; set; }
        public virtual ProcessSheetCTWTSchedulePicklist ProcessSheetCTWTSchedulePicklist { get; set; }

        [Required]
        [ForeignKey("CTWTScheduleProcessingStage")]
        public Guid CTWTScheduleProcessingStageId { get; set; }
        public virtual CTWTScheduleProcessingStage CTWTScheduleProcessingStage { get; set; }

        [Required]
        public bool IsCompleted { get; set; }
        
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
