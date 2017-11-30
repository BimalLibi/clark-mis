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
    [Table("AndOnColor")]
    public class AndOnColor : IObjectState
    {
        public Guid Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        [Required]
        [MaxLength(50)]
        public string Caption { get; set; }

        [ForeignKey("CreatedBy")]
        public Guid CreatedById { get; set; }
        public virtual ApplicationUser CreatedBy { get; set; }
        [ForeignKey("ModifiedBy")]
        public Guid? ModifiedById { get; set; }
        public virtual ApplicationUser ModifiedBy { get; set; }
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
