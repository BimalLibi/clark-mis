using Microsoft.AspNet.Identity.EntityFramework;
using Repository.Pattern.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Identity
{
    public class ApplicationRole : IdentityRole<Guid, ApplicationUserRole>, IObjectState
    {
        public ApplicationRole()
        {
            //Id = Guid.NewGuid();
        }
        //
        // Summary:
        //     Constructor
        //
        // Parameters:
        //   roleName:
        public ApplicationRole(string roleName) : this() { Name = roleName; }

        [Required]
        public bool IsVisible { get; set; }

        [MaxLength(1000)]
        public string Description { get; set; }

        [NotMapped]
        public ObjectState ObjectState
        {
            get; set;            
        }
    }
}
