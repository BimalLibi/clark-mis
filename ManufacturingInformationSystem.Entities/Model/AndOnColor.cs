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
    [Table("AndOnIssueLevel")]
    public class AndOnIssueLevel : IObjectState
    {
        public Guid Id { get; set; }
        [MaxLength(50)]
        public string IssueLevelName { get; set; }
        [MaxLength(200)]
        public string IssueLevelDescription { get; set; }
        public int IssueLevelOrder { get; set; }
        [MaxLength(50)]
        public string Color { get; set; }
        [ForeignKey("CreatedBy")]
        public Guid CreatedById { get; set; }
        public virtual ApplicationUser CreatedBy { get; set; }
        [ForeignKey("ModifiedBy")]
        public Guid? ModifiedById { get; set; }
        public virtual ApplicationUser ModifiedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int Brightness { get; set; }
        public int Saturation { get; set; }
        public int Hue { get; set; }
        [NotMapped]
        public ObjectState ObjectState
        {
            get;
            set;
        }
    }
}
