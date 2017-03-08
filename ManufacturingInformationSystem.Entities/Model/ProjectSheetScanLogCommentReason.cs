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
    [Table("ProjectSheetScanLogCommentReason")]
    public class ProjectSheetScanLogCommentReason : IObjectState
    {
        public Guid Id { get; set; }
        [ForeignKey("ProjectSheetScanLogComment")]
        public Guid ProjectSheetScanLogCommentId { get; set; }
        public virtual ProjectSheetScanLogComment ProjectSheetScanLogComment { get; set; }

        [ForeignKey("Reason")]
        public Guid ReasonId { get; set; }
        public virtual Reason Reason { get; set; }

        [NotMapped]
        public ObjectState ObjectState
        {
            get;
            set;
        }
    }
}
