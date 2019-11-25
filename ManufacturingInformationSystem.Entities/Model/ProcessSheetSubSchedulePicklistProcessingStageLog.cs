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
    [Table("ProcessSheetSubSchedulePicklistProcessingStageLog")]
    public class ProcessSheetSubSchedulePicklistProcessingStageLog : IObjectState
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [ForeignKey("ProcessSheetSubSchedulePicklistProcessingStage")]
        public Guid ProcessSheetSubSchedulePicklistProcessingStageId { get; set; }
        public virtual ProcessSheetSubSchedulePicklistProcessingStage ProcessSheetSubSchedulePicklistProcessingStage { get; set; }

        [Required]
        public bool IsCompleted { get; set; }

        [Required]
        [ForeignKey("CreatedByUser")]
        public Guid CreatedBy { get; set; }
        public virtual ApplicationUser CreatedByUser { get; set; }

        [Required]
        public DateTime ModifiedDate { get; set; }

        [NotMapped]
        public ObjectState ObjectState
        {
            get;
            set;
        }
    }
}
