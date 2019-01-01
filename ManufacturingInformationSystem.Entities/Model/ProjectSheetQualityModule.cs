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
    [Table("ProjectSheetQualityModule")]
    public class ProjectSheetQualityModule : IObjectState
    {
        [Required]
        public Guid Id { get; set; }
        [ForeignKey("ProjectSheet")]
        [Required]
        public Guid ProjectSheetId { get; set; }
        public virtual ProjectSheet ProjectSheet { get; set; }

        [ForeignKey("QualityModule")]
        [Required]
        public Guid QualityModuleId { get; set; }
        public virtual QualityModule QualityModule { get; set; }

        [ForeignKey("FinalApprovalDoneByUser")]
        public Guid? FinalApprovalDoneBy { get; set; }
        public ApplicationUser FinalApprovalDoneByUser { get; set; }
        public DateTime? FinalApprovalDoneDateTime { get; set; }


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
