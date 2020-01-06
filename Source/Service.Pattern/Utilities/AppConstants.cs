using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Utilities
{
    public static class AppConstants
    {
        public const string AdminDefaultUserName = "admin";

        public const string HVLineSubScheduleDays = "HVLineSubScheduleDays";
        public const string LVLineSubScheduleDays = "LVLineSubScheduleDays";
        public const string CL3LineSubScheduleDays = "CL3LineSubScheduleDays";

        public const string HVLineOfflineDays = "HVLineOfflineDays";
        public const string LVLineOfflineDays = "LVLineOfflineDays";
        public const string CL3LineOfflineDays = "CL3LineOfflineDays";

        public const string HVLine = "hvline";
        public const string LVLine = "lvline";
        public const string Class3Line = "class3line";

        public const string SubStageWeld = "weld";
        public const string SubStagePaint = "paint";

        public const string CTWTStageOP = "OP";
        public const string CTWTStageCP = "CP";
        public const string CTWTStageSet = "SET";

        public const string StatusInProcess = "InProcess";
        public const string StatusComplete = "Complete";
        public const string StatusCompleteClass = "status-green";
        public const string StatusNotRequiredClass = "status-black";

        public const string VariantOptionProductFeaturePain = "pain";
        public const string VariantOptionColorOptionGreen = "GREEN";
        public const string VariantOptionColorOptionBlack = "BLACK";
    }
}
