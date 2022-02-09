using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin;
using Microsoft.Owin.Security;
using Repository.Identity;
using ManufacturingInformationSystem.Data;
using Repository.Pattern.Infrastructure;
//using System.Web.Mail;
using System.Configuration;
using System.Net.Mail;
using System.Net;


namespace ManufacturingInformationSystem.UI
{
    public class EmailService : IIdentityMessageService
    {
        public Task SendAsync(IdentityMessage message)
        {
            // Plug in your email service here to send an email.
            return Task.FromResult(0);
        }
    }

    public class SmsService : IIdentityMessageService
    {
        public Task SendAsync(IdentityMessage message)
        {
            // Plug in your SMS service here to send a text message.
            return Task.FromResult(0);
        }
    }

    // Configure the application user manager used in this application. UserManager is defined in ASP.NET Identity and is used by the application.
    public class ApplicationUserManager : UserManager<ApplicationUser, Guid>
    {
        public ApplicationUserManager(IUserStore<ApplicationUser, Guid> store)
            : base(store)
        {
        }

        public Task SendEmailAsynced(string email, string subject, string body)
        {
            try
            {
                MailMessage mesage = new MailMessage(ConfigurationManager.AppSettings["DefaultEmail"], email);

                SmtpClient client = new SmtpClient();
                client.Port = Int32.Parse(ConfigurationManager.AppSettings["SMTPPort"]);
                client.DeliveryMethod = SmtpDeliveryMethod.Network;

                var credential = new NetworkCredential
                {
                    UserName = ConfigurationManager.AppSettings["MailUsername"], // replace with valid value
                    Password = ConfigurationManager.AppSettings["MailPassword"] // replace with valid value
                };

                client.UseDefaultCredentials = false;
                client.EnableSsl = bool.Parse(ConfigurationManager.AppSettings["EnableSsl"]);
                client.Credentials = credential;
                client.Host = ConfigurationManager.AppSettings["DefaultGateway"];

                mesage.Subject = subject;
                mesage.Body = body;
                mesage.IsBodyHtml = true;

                return client.SendMailAsync(mesage);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return base.SendEmailAsync(userId, subject, body);
        }

        public static ApplicationUserManager Create(IdentityFactoryOptions<ApplicationUserManager> options, IOwinContext context)
        {
            var manager = 
                new ApplicationUserManager(
                    new UserStore<ApplicationUser, ApplicationRole, Guid, ApplicationUserLogin, ApplicationUserRole, ApplicationUserClaim>(
                        context.Get<ApplicationDBContext>()));
            // Configure validation logic for usernames
            manager.UserValidator = new UserValidator<ApplicationUser, Guid>(manager)
            {
                AllowOnlyAlphanumericUserNames = false,
                RequireUniqueEmail = true
            };

            // Configure validation logic for passwords
            manager.PasswordValidator = new PasswordValidator
            {
                RequiredLength = 6,
                RequireNonLetterOrDigit = true,
                RequireDigit = true,
                RequireLowercase = true,
                RequireUppercase = true,
            };

            // Configure user lockout defaults
            manager.UserLockoutEnabledByDefault = true;
            manager.DefaultAccountLockoutTimeSpan = TimeSpan.FromMinutes(5);
            manager.MaxFailedAccessAttemptsBeforeLockout = 5;

            // Register two factor authentication providers. This application uses Phone and Emails as a step of receiving a code for verifying the user
            // You can write your own provider and plug it in here.
            manager.RegisterTwoFactorProvider("Phone Code", new PhoneNumberTokenProvider<ApplicationUser, Guid>
            {
                MessageFormat = "Your security code is {0}"
            });
            manager.RegisterTwoFactorProvider("Email Code", new EmailTokenProvider<ApplicationUser, Guid>
            {
                Subject = "Security Code",
                BodyFormat = "Your security code is {0}"
            });
            manager.EmailService = new EmailService();
            manager.SmsService = new SmsService();
            var dataProtectionProvider = options.DataProtectionProvider;
            if (dataProtectionProvider != null)
            {
                manager.UserTokenProvider =
                    new DataProtectorTokenProvider<ApplicationUser, Guid>(dataProtectionProvider.Create("Application Identity"));
            }
            return manager;
        }

        public override Task<IdentityResult> CreateAsync(ApplicationUser user, string password)
        {
            var result = base.CreateAsync(user, password);
            return result;
        }

        public override Task<ClaimsIdentity> CreateIdentityAsync(ApplicationUser user, string authenticationType)
        {
            var claimsIdentity = base.CreateIdentityAsync(user, authenticationType);
            using (ApplicationDBContext ctx = new ApplicationDBContext())
            {
                var query = ((from applicationRoleModule in ctx.ApplicationRoleModule.AsNoTracking()
                              join applicationUserRole in ctx.ApplicationUserRole.AsNoTracking()
                              on applicationRoleModule.ApplicationRoleId equals applicationUserRole.RoleId
                              where applicationUserRole.UserId == user.Id
                              select applicationRoleModule.ApplicationModule.Name).ToList()).Union(
                            ctx.ApplicationUserModule.Where(x => x.ApplicationUserId == user.Id).Select(y => y.ApplicationModule.Name).ToList()).Distinct().ToList();

                foreach (var item in query)
                {
                    claimsIdentity.Result.AddClaim(new Claim(item, "1"));
                }

                claimsIdentity.Result.AddClaim(new Claim("UserId", user.Id.ToString()));
                claimsIdentity.Result.AddClaim(new Claim("LoggedInUserName", user.FirstName + " " + user.LastName));
            }
            return claimsIdentity;
        }
    }

    // Configure the application sign-in manager which is used in this application.
    public class ApplicationSignInManager : SignInManager<ApplicationUser, Guid>
    {
        public ApplicationSignInManager(ApplicationUserManager userManager, IAuthenticationManager authenticationManager)
            : base(userManager, authenticationManager)
        {
        }

        public override Task<ClaimsIdentity> CreateUserIdentityAsync(ApplicationUser user)
        {
            return user.GenerateUserIdentityAsync((ApplicationUserManager)UserManager);
        }

        public static ApplicationSignInManager Create(IdentityFactoryOptions<ApplicationSignInManager> options, IOwinContext context)
        {
            return new ApplicationSignInManager(context.GetUserManager<ApplicationUserManager>(), context.Authentication);
        }
    }
}