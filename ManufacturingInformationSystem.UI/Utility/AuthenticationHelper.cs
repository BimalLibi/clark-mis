using Repository.Pattern.Infrastructure.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;

namespace ManufacturingInformationSystem.UI.Utility
{
    public class AuthenticationHelper : IAuthenticationHelper
    {
        private Guid GetLoggedInUserId()
        {
            return HttpContext.Current.User.Identity.GetUserId<Guid>();   
        }

        private string GetLoggedInUserName()
        {
            return HttpContext.Current.User.Identity.Name;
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
                return HttpContext.Current.Request.Url.Scheme + "://" + HttpContext.Current.Request.Url.Host + (HttpContext.Current.Request.Url.Port == 80 ? "" : ":" + HttpContext.Current.Request.Url.Port.ToString()) + VirtualPathUtility.ToAbsolute("~/");
            }
        }
    }
}