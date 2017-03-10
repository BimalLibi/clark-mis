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
    [Table("ProjectSheetStationScanSnapShot")]
    public class ProjectSheetStationScanSnapShot : IObjectState
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [ForeignKey("ProjectSheetStationScanLog")]
        public Guid ProjectSheetStationScanLogId { get; set; }

        public virtual ProjectSheetStationScanLog ProjectSheetStationScanLog { get; set; }

        [Required]
        [ForeignKey("ProcessingStage")]
        public Guid ProcessingStageId { get; set; }
        public virtual ProcessingStage ProcessingStage { get; set; }

        [Required]
        [ForeignKey("ScanStatus")]
        public Guid ScanStatusId { get; set; }
        public virtual ScanStatus ScanStatus { get; set; }

        public int SequenceNumber { get; set; }

        [ForeignKey("CreatedByUser")]
        [Required]
        public Guid? CreatedBy { get; set; }
        public virtual ApplicationUser CreatedByUser { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [NotMapped]
        public ObjectState ObjectState
        {
            get;
            set;
        }
    }
}
