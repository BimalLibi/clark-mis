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
    [Table("ProjectSheetScanLogComment")]
    public class ProjectSheetScanLogComment : IObjectState
    {
        public Guid Id { get; set; }
        [ForeignKey("ProjectSheetScanLogCommentLog")]
        public Guid ProjectSheetStationScanLogId { get; set; }
        public virtual ProjectSheetScanLogComment ProjectSheetScanLogCommentLog { get; set; }
        [Required]
        public string Comment { get; set; }
        [ForeignKey("CommentByUser")]
        public Guid CommentBy { get; set; }
        public virtual ApplicationUser CommentByUser { get; set; }
        public DateTime CommentDate { get; set; }


        [NotMapped]
        public ObjectState ObjectState
        {
            get;
            set;
        }
    }
}
