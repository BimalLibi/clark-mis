using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNet.SignalR.Hubs;
using Microsoft.AspNet.SignalR;

namespace ManufacturingInformationSystem.UI.HubCollection
{
    //[Authorize]
    [HubName("andOnNotification")]
    public class AndOnNotificationHub : Hub
    {
        private readonly AndOnNotification _andOnNotification;

        public AndOnNotificationHub() :
            this(AndOnNotification.Instance)
        {

        }

        public AndOnNotificationHub(AndOnNotification andOnNotification)
        {
            _andOnNotification = andOnNotification;
        }
        //public override System.Threading.Tasks.Task OnConnected()
        //{
        //    // map user and connection
        //    Clients.All.sayHello();
        //    return base.OnConnected();
        //}

    }
    
}