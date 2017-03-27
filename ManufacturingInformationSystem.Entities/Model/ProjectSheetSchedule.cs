using Repository.Identity;
using Repository.Pattern.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.Model
{
    public class ProjectSheetSchedule : IObjectState
    {
        public Guid Id { get; set; }
        [ForeignKey("ProjectSheet")]
        public Guid ProjectSheetId { get; set; }
        public virtual ProjectSheet ProjectSheet { get; set; }
        public DateTime ScheduledDate { get; set; }

        public bool IsDisplayed { get; set; }

        [ForeignKey("ProcessingStage")]
        public Guid? ProcessingStageId { get; set; }
        public virtual ProcessingStage ProcessingStage { get; set; }
        [ForeignKey("CreatedByUser")]
        public Guid CreatedBy { get; set; }
        public virtual ApplicationUser CreatedByUser { get; set; }

        [ForeignKey("ModifiedByUser")]
        public Guid? ModifiedBy { get; set; }
        public virtual ApplicationUser ModifiedByUser { get; set; }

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
