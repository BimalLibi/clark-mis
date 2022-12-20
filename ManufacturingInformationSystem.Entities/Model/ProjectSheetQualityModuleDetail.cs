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
    [Table("ProjectSheetQualityModuleDetail")]
    public class ProjectSheetQualityModuleDetail : IObjectState
    {
        [Required]
        public Guid Id { get; set; }

        [ForeignKey("ProjectSheetQualityModule")]
        [Required]
        public Guid ProjectSheetQualityModuleId { get; set; }
        public virtual ProjectSheetQualityModule ProjectSheetQualityModule { get; set; }

        [ForeignKey("TruckFamilyQualityModuleQuestion")]
        [Required]
        public Guid TruckFamilyQualityModuleQuestionId { get; set; }
        public virtual TruckFamilyQualityModuleQuestion TruckFamilyQualityModuleQuestion { get; set; }
        [ForeignKey("QualityCheckResult")]
        public Guid? QualityCheckResultId { get; set; }
        public virtual QualityCheckResult QualityCheckResult { get; set; }
        [Required]
        public int SequenceNumber { get; set; }

        [ForeignKey("TruckFamilyQualityModuleQuestionRange")]
        public Guid? TruckFamilyQualityModuleQuestionRangeId { get; set; }
        public virtual TruckFamilyQualityModuleQuestionRange TruckFamilyQualityModuleQuestionRange { get; set; }

        public string Comment { get; set; }

        [ForeignKey("QualityInspector")]
        public Guid? QualityInspectorId { get; set; }
        public virtual ApplicationUser QualityInspector { get; set; }
        public DateTime? InspectedDateTime { get; set; }
        [ForeignKey("QualityRepairPerson")]
        public Guid? QualityRepairPersonId { get; set; }
       
        public Guid? MovedToCheckInAtFinalById { get; set; }
        public virtual ApplicationUser QualityRepairPerson { get; set; }
        public DateTime? RepairPersonAssignedDateTime { get; set; }


        public decimal? InputValue { get; set; }
        public decimal? FailedValue { get; set; }

        public bool? HadIssue { get; set; }
        public bool? MovedToCheckInAtFinal { get; set; }
        public DateTime? MovedToCheckInAtFinalDateTime { get; set; }
        [Required]
        public bool AllowCheckInAtFinal { get; set; } = false;
        public bool? IsSkipped { get; set; }
        public bool? IsFixed { get; set; }
        public DateTime? FixedDateTime { get; set; }
        [ForeignKey("AdjustmentRootCause")]
        public Guid? AdjustmentRootCauseId { get; set; }
        public virtual AdjustmentRootCause AdjustmentRootCause { get; set; }

        public bool? IsVerified { get; set; }

        [ForeignKey("VerifiedBy")]
        public Guid? VerifiedById { get; set; }
        public virtual ApplicationUser VerifiedBy { get; set; }
        public DateTime? VerifiedDateTime { get; set; }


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

        public virtual ICollection<QAIssueImages>  QAIssueImages { get; set; }
    }
}
