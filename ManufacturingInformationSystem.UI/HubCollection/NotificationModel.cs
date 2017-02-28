using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ManufacturingInformationSystem.UI.HubCollection
{
    public class NotificationModel
    {
        public Guid UserId { get; set; }
        public string NotificationTitle { get; set; }
        public string NotificationText { get; set; }
        public string NotificationDateTime { get; set; }
    }
}