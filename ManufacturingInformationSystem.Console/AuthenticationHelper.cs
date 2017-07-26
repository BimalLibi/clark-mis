using Repository.Pattern.Infrastructure.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Web;


namespace ManufacturingInformationSystem.Console
{
    public class AuthenticationHelper : IAuthenticationHelper
    {
        private Guid GetLoggedInUserId()
        {
            return Guid.Parse("506A4D2B-C845-4974-A60A-974BC3C08A2A");
        }

        private string GetLoggedInUserName()
        {
            return "admin"; 
        }

        public string LoggedInUserName
        {
            get { return GetLoggedInUserName(); }
        }

        public Guid LoggedInUserID
        {
            get { return GetLoggedInUserId(); }
        }


        public string BaseURL
        {
            get
            {
                return System.Configuration.ConfigurationManager.AppSettings["BaseURL"];
            }
        }
    }
}