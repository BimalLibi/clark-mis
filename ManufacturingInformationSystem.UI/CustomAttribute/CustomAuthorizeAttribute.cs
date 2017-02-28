using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.CustomAttribute
{
    public class CustomAuthorizeAttribute : AuthorizeAttribute
    {
        public string Module { get; set; }
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);
            if (!filterContext.HttpContext.Request.IsAjaxRequest())
            {
                if (!filterContext.HttpContext.User.Identity.IsAuthenticated)
                {
                    filterContext.Result = new RedirectResult("~/home/index");
                    return;
                }

                if (!CheckAuthorityUtility.CheckAuthority(Module))
                {
                    filterContext.Result = new RedirectResult("~/Account/AccessDenied");
                    return;
                }
            }
            else
            {
                if (!CheckAuthorityUtility.CheckAuthority(Module))
                {
                    var redirectToUrl = "/login?returnUrl=" + filterContext.HttpContext.Request.UrlReferrer.PathAndQuery;

                    filterContext.Result = filterContext.HttpContext.Request.ContentType == "application/json"
                        ? (ActionResult)
                          new JsonResult
                          {
                              Data = new { RedirectTo = redirectToUrl },
                              ContentEncoding = System.Text.Encoding.UTF8,
                              JsonRequestBehavior = JsonRequestBehavior.DenyGet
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
    }

    public class CheckAuthorityUtility
    {
        public static bool CheckAuthority(string module)
        {
            bool hasAuthority = false;
            var identity = (ClaimsIdentity)HttpContext.Current.User.Identity;
            return identity.HasClaim(module, "1");
        }
    }
}