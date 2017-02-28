using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Web;
using Microsoft.AspNet.Identity;
using System.ComponentModel;

namespace ManufacturingInformationSystem.UI.Utility
{
    public static class IdentityExtensions
    {
        public static T GetUserId<T>(this IIdentity identity)
        {
            var userId = identity.GetUserId();

            return (T)TypeDescriptor.GetConverter(typeof(T)).ConvertFromInvariantString(userId);
        }
    }
}