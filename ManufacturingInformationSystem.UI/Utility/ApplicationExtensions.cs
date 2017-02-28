using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ManufacturingInformationSystem.UI.Utility
{
    public static class ApplicationExtensions
    {
        public static string ToApplicationDateString(this DateTime input)
        {
            return input.ToString("MM/dd/yyyy");
        }

        public static string ToApplicationDateTimetring(this DateTime input)
        {
            return input.ToString("MM/dd/yyyy hh:mm:ss tt");
        }
    }
}