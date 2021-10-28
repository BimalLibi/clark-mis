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
    public class TruckFamilyQualityModuleQuestionFile : IObjectState
    {
        [Required]
        public Guid Id { get; set; }
        
        [Required]
        [ForeignKey("TruckFamilyQualityModuleQuestion")]
        public Guid TruckFamilyQualityModuleQuestionId { get; set; }
        public virtual TruckFamilyQualityModuleQuestion TruckFamilyQualityModuleQuestion { get; set; }
        
        public string FileURL { get; set; } 
        public string FileSelectionName { get; set; }
        public string DisplayFileName { get; set; }
        public string DisplayFileSize { get; set; }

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
        public ObjectState ObjectState { get; set; }
        public string DisplayFileExtension { get; set; }
    }
}
