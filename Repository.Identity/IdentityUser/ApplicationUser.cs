using System.ComponentModel.DataAnnotations;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Repository.Pattern.Infrastructure;

namespace Repository.Identity
{
    public class ApplicationUser : IdentityUser<Guid, ApplicationUserLogin, ApplicationUserRole, ApplicationUserClaim>, IObjectState
    {
        public ApplicationUser()
        {
            Id = Guid.NewGuid();
        }

        [StringLength(50), Required]
        public string FirstName { get; set; }

        [StringLength(50), Required]
        public string LastName { get; set; }

        public string PassCode { get; set; }

        public bool IsActive { get; set; }

        [MaxLength(50)]
        public string  AndOnCellProviders { get; set; }

        [NotMapped]
        public ObjectState ObjectState
        {
            get; set;            
        }

        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser, Guid> manager)
        {
            // Note the authenticationType must match the one defined in CookieAuthenticationOptions.AuthenticationType
            var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);            
            // Add custom user claims here
            return userIdentity;
        }
    }
}
