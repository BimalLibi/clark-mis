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
    [Table("ProjectSheetStationScanLog")]
    public class ProjectSheetStationScanLog : IObjectState
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [ForeignKey("ProjectSheet")]
        public Guid ProjectSheetId { get; set; }
        public virtual ProjectSheet ProjectSheet { get; set; }


        [Required]
        [ForeignKey("Station")]
        public Guid StationId { get; set; }
        public virtual Station Station { get; set; }

        [Required]
        [ForeignKey("ScannedBy")]
        public Guid ScannedById { get; set; }
        public virtual ApplicationUser ScannedBy { get; set; }

        public virtual ICollection<ProjectSheetStationScanSnapShot> ProjectSheetScanSnapShotList { get; set; }

        [Required]
        public DateTime ScannedDate { get; set; }

        [NotMapped]
        public ObjectState ObjectState
        {
            get;
            set;
        }
    }
}
