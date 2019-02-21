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
    [Table("TruckFamilyQualityModuleQuestionRange")]
    public class TruckFamilyQualityModuleQuestionRange : IObjectState
    {
        [Required]
        public Guid Id { get; set; }
        [ForeignKey("TruckFamilyQualityModuleQuestion")]
        [Required]
        public Guid TruckFamilyQualityModuleQuestionId { get; set; }
        public virtual TruckFamilyQualityModuleQuestion TruckFamilyQualityModuleQuestion { get; set; }
        [Required]
        public decimal UpperLimit { get; set; }
        [Required]
        public decimal LowerLimit { get; set; }
        [Required]
        public bool IsActive { get; set; }
        
        [ForeignKey("TruckModel")]
        public Guid? TruckModelId { get; set; }
        public virtual TruckModel TruckModel { get; set; }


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
