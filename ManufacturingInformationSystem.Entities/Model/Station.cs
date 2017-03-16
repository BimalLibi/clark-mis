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
    [Table("Station")]
    public class Station : IObjectState
    {
        [Required]
        public Guid Id { get; set; }
        [StringLength(20)]

        [Required]
        public string Name { get; set; }

        [Required]
        [StringLength(20)]
        public string Caption { get; set; }

        [Required]
        [StringLength(50)]
        [RegularExpression("^(?=.*[a-zA-Z])(?=.*[0-9])[a-zA-Z0-9]+$", ErrorMessage = "Please enter only aplhanumeric characters")]
        public string BarCode { get; set; }
        public bool IsActive { get; set; }
        [ForeignKey("ProcessingStage")]
        [Required(ErrorMessage = "Main station is required")]
        public Guid ProcessingStageId { get; set; }
        public virtual ProcessingStage ProcessingStage { get; set; }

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
