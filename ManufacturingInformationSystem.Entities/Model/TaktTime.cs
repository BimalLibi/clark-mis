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
    [Table("TaktTime")]
    public class TaktTime: IObjectState
    {
        public Guid Id { get; set; }
        [Required]
        public int ShiftDuration { get; set; }
        [Required]
        public decimal Rate { get; set; }
        [Required]
        public DateTime TaktTimeDate { get; set; }
        [ForeignKey("AndOnLocation")]
        [Required]
        public Guid AndonLocationId { get; set; }
        public virtual AndOnLocation AndOnLocation { get; set; }
        [Required]
        public int Target { get; set; }
        [Required]
        public int LineStopGoal { get; set; }
        [Required]
        public int ProductionDays { get; set; }
        [ForeignKey("CreatedByUser")]
        [Required]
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
