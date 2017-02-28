using System.ComponentModel.DataAnnotations;
using Repository.Pattern.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository.Identity;

namespace ManufacturingInformationSystem.Entities.Model
{
    [Table("ApplicationUserType")]
    public class ApplicationUserType : IObjectState
    {
        public Guid Id { get; set; }

        [ForeignKey("ApplicationUser")]
        public Guid ApplicationUserId { get; set; }

        [ForeignKey("UserType")]
        public Guid UserTypeId { get; set; }
        public virtual ApplicationUser ApplicationUser { get; set; }
        public virtual UserType UserType { get; set; }

        [NotMapped]
        public ObjectState ObjectState
        {
            get;
            set;
        }
    }
}
