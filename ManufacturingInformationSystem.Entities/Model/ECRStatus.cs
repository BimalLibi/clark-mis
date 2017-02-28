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
    [Table("ECRStatus")]
    public class ECRStatus : IObjectState
    {
        public Guid Id { get; set; }
        [StringLength(50)]
        public string Name { get; set; }
        [StringLength(50)]
        public string Caption { get; set; }
        public bool IsActive { get; set; }
        public bool? IsSystem { get; set; }
        [StringLength(50)]
        public string TypeOfStatus { get; set; }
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
