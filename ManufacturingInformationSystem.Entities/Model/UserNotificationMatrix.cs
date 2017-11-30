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
    [Table("UserNotificationMatrix")]
    public class UserNotificationMatrix : IObjectState
    {
        public Guid Id { get; set; }
        [ForeignKey("User")]
        public Guid UserId { get; set; }
        public Guid CreatedById { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public Guid? ModifiedById { get; set; }

        [ForeignKey("AndOnCategory")]
        public Guid AndOnCategoryId { get; set; }
        public virtual AndOnCategory AndOnCategory { get; set; }

        [ForeignKey("AndOnLocation")]
        public Guid AndOnLocationId { get; set; }
        public virtual AndOnLocation AndOnLocation { get; set; }

        [ForeignKey("AndOnIssueLevel")]
        public Guid AndOnIssueLevelId { get; set; }

        public virtual AndOnIssueLevel AndOnIssueLevel { get; set; }

        public virtual ApplicationUser User { get; set; }
        public virtual ApplicationUser CreatedBy { get; set; }
        public virtual ApplicationUser ModifiedBy { get; set; }
        [NotMapped]
        public ObjectState ObjectState
        {
            get;
            set;
        }
    }
}
