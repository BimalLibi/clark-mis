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
    [Table("ProcessSheetCTWTSchedulePicklist")]
    public class ProcessSheetCTWTSchedulePicklist : IObjectState
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [ForeignKey("ProjectSheet")]
        public Guid ProjectSheetId { get; set; }
        public virtual ProjectSheet ProjectSheet { get; set; }

        public string PartNumber { get; set; }
        public string Description { get; set; }
        public string ColorOption { get; set; }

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
