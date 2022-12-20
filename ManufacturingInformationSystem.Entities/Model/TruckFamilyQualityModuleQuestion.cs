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
    [Table("TruckFamilyQualityModuleQuestion")]
    public class TruckFamilyQualityModuleQuestion : IObjectState
    {
        [Required]
        public Guid Id { get; set; }

        [ForeignKey("TruckFamilyQualityModuleQuestionSet")]
        [Required]
        public Guid TruckFamilyQualityModuleQuestionSetId { get; set; }
        public virtual TruckFamilyQualityModuleQuestionSet TruckFamilyQualityModuleQuestionSet { get; set; }

        [Required(ErrorMessage = "This field is required")]
        public string Question { get; set; }

        [ForeignKey("QuestionType")]
        [Required]
        public Guid QuestionTypeId { get; set; }
        public virtual QuestionType QuestionType { get; set; }
        [Required]
        public int SequenceNumber { get; set; }
        [Required]
        public bool IsActive { get; set; }
        [Required]
        public bool AllowCheckInAtFinal { get; set; } = false;

        [ForeignKey("QAQuestionCategory")]
        public Guid CategoryId { get; set; }
        public virtual QAQuestionCategory QAQuestionCategory { get; set; }
        [ForeignKey("QAQuestionSeverity")]
        public Guid SeverityId { get; set; }
        public virtual QAQuestionSeverity QAQuestionSeverity { get; set; }

        [ForeignKey("PickListType")]
        public Guid? PicklistTypeId { get; set; }
        public virtual PickListType PickListType { get; set; }
        public bool? IsRangePerModel { get; set; }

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

        public virtual ICollection<ProjectSheetQualityModuleDetail> ProjectSheetQualityModuleDetails { get; set; }

        [NotMapped]
        public ObjectState ObjectState
        {
            get;
            set;
        }

        public string InspectionProcess { get; set; }
        public virtual ICollection<TruckFamilyQualityModuleQuestionFile> TruckFamilyQualityModuleQuestionFiles { get; set; }

    }
}
