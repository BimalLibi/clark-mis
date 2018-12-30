using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.CustomAttribute
{
    public class UserIdAuthorizeAttribute : FilterAttribute, IAuthorizationFilter
    {
        public string Module { get; set; }
        private readonly IUserManagementService _userManagementService;
        public UserIdAuthorizeAttribute()
        {
            this._userManagementService = System.Web.Mvc.DependencyResolver.Current.GetService<IUserManagementService>();
        }

        public void OnAuthorization(AuthorizationContext filterContext)
        {
            var userId = filterContext.HttpContext.Request.Headers.Get("userid");
            var username = filterContext.HttpContext.Request.Headers.Get("username");
            var doesUserExist = false;
            if (string.IsNullOrWhiteSpace(userId))
            {
                SetUnauthorizedResponse(filterContext);
            }
            else
            {
                doesUserExist = this._userManagementService.checkUserExist(Guid.Parse(userId));
                if(doesUserExist)
                {
                    var claimsIdentity = new ClaimsIdentity("Custom");
                    claimsIdentity.AddClaim(new Claim(ClaimTypes.NameIdentifier, userId));
                    claimsIdentity.AddClaim(new Claim(ClaimTypes.Name, username));

                    filterContext.HttpContext.User = new GenericPrincipal(claimsIdentity, new string[] { });
                }
                else
                {
                    SetUnauthorizedResponse(filterContext);
                }
            }            
        }

        private void SetUnauthorizedResponse(AuthorizationContext filterContext)
        {
            var redirectToUrl = "/login"; //?returnUrl=" + filterContext.HttpContext.Request.UrlReferrer.PathAndQuery;

            filterContext.Result = filterContext.HttpContext.Request.ContentType == "application/json"
                ? (ActionResult)
                    new JsonResult
                    {
                        Data = new { RedirectTo = redirectToUrl },
                        ContentEncoding = System.Text.Encoding.UTF8,
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet
                    }
                : new ContentResult
                {
                    Content = redirectToUrl,
                    ContentEncoding = System.Text.Encoding.UTF8,
                    ContentType = "text/html"
                };

            //Important: Cannot set 401 as asp.net intercepts and returns login page
            //so instead set 530 User access denied            
            filterContext.HttpContext.Response.StatusCode = 530; //User Access Denied
            filterContext.HttpContext.Response.TrySkipIisCustomErrors = true;
        }
    }
}