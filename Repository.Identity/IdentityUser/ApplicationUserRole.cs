using Microsoft.AspNet.Identity.EntityFramework;
using Repository.Pattern.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Identity
{
    public class ApplicationUserRole : IdentityUserRole<Guid>, IObjectState
    {
        [NotMapped]
        public ObjectState ObjectState
        {
            get; set;            
        }
    }
}
