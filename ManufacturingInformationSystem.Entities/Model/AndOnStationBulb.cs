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
    [Table("AndOnStationBulb")]
    public class AndOnStationBulb : IObjectState
    {
        public Guid Id { get; set; }
        [ForeignKey("AndOnStation")]
        public Guid AndOnStationId { get; set; }
        public virtual AndOnStation AndOnStation { get; set; }
        [MaxLength(50)]
        public string UserName { get; set; }
        [Required]
        [MaxLength(50)]
        public string IP { get; set; }
        [Required]
        public string BulbId { get; set; }
        [ForeignKey("CreatedBy")]
        public Guid CreatedById { get; set; }
        public virtual ApplicationUser CreatedBy { get; set; }
       
        public DateTime CreatedDate { get; set; }
        [ForeignKey("ModifiedBy")]
        public Guid? ModifiedById { get; set; }
        public virtual ApplicationUser ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        [NotMapped]
        public ObjectState ObjectState
        {
            get;
            set;
        }
    }
}
