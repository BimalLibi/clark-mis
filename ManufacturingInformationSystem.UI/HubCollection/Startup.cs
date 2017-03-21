using Owin;
using Microsoft.Owin;
using Microsoft.AspNet.SignalR;
using System.Security.Claims;
using System;
using System.Web;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;

namespace ManufacturingInformationSystem.UI.HubCollection
{
    public static class Startup
    {
        //public static void Configuration(IAppBuilder app)
        //{
        //    // Any connection or hub wire up and configuration should go here
        //    app.MapSignalR();
        //}
        public static void Configuration(IAppBuilder app)
        {
            // For more information on how to configure your application using OWIN startup, visit http://go.microsoft.com/fwlink/?LinkID=316888

            //GlobalHost.DependencyResolver.Register(typeof(IUserIdProvider), () => new CustomUserIdProvider());
            app.MapSignalR();
        }
        public class CustomUserIdProvider : IUserIdProvider
        {
            public string GetUserId(IRequest request)
            {
                var userIdentity = (System.Security.Claims.ClaimsIdentity)HttpContext.Current.User.Identity;
                return userIdentity.GetUserId();
            }
        }
    }
}