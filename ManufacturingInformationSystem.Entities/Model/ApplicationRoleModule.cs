using Repository.Identity;
using Repository.Pattern.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.Model
{
    [Table("ApplicationRoleModule")]
    public class ApplicationRoleModule : IObjectState
    {
        public Guid Id { get; set; }

        [ForeignKey("ApplicationRole")]
        public Guid ApplicationRoleId { get; set; }

        [ForeignKey("ApplicationModule")]
        public Guid ApplicationModuleId { get; set; }

        public virtual ApplicationModule ApplicationModule { get; set; }
        public virtual ApplicationRole ApplicationRole { get; set; }

        [NotMapped]
        public ObjectState ObjectState
        {
            get;
            set;
        }
    }
}
