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
    [Table("TruckModel")]
    public class TruckModel : IObjectState
    {
        [Required]
        public Guid Id { get; set; }
        [StringLength(20)]

        [Required]
        public string Name { get; set; }
        [StringLength(20)]

        [Required]
        public string Caption { get; set; }

        [StringLength(50)]
        public string TruckFamilyName { get; set; }

        [Required(ErrorMessage="Truck Model Category is required.")]
        [ForeignKey("TruckModelCategory")]
        public Guid TruckModelCategoryId { get; set; }
        public virtual TruckModelCategory TruckModelCategory { get; set; }
        public bool IsActive { get; set; }
        [ForeignKey("CreatedByUser")]

        [Required]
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
