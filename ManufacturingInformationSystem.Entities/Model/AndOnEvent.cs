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
    [Table("AndOnEvent")]
    public class AndOnEvent : IObjectState
    {
        public Guid Id { get; set; }

        [ForeignKey("ParentAndOnEvent")]
        public Guid? ParentAndOnEventId { get; set; }
        public virtual AndOnEvent ParentAndOnEvent { get; set; }
        [ForeignKey("AndOnIssueLevel")]
        public Guid AndOnIssueLevelId { get; set; }
        public virtual AndOnIssueLevel AndOnIssueLevel { get; set; }

        [ForeignKey("AndOnCategory")]
        public Guid? AndOnCategoryId { get; set; }
        public virtual AndOnCategory AndOnCategory { get; set; }

        public DateTime IssueStartTime { get; set; }
        public DateTime? IssueEndTime { get; set; }

        public bool? IsResolvedOnSameDay { get; set; }

        public bool? IsResolved { get; set; }

        [ForeignKey("AndOnStation")]
        public Guid AndOnStationId { get; set; }

        public virtual AndOnStation AndOnStation { get; set; }

        //[StringLength(500)]
        //public string Comments { get; set; }

        [ForeignKey("CreatedBy")]
        public Guid? CreatedById { get; set; }
        public virtual ApplicationUser CreatedBy { get; set; }
        [ForeignKey("ModifiedBy")]
        public Guid? ModifiedById { get; set; }
        public virtual ApplicationUser ModifiedBy { get; set; }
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
