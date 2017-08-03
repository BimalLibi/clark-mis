using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNet.SignalR.Hubs;
using Microsoft.AspNet.SignalR;

namespace ManufacturingInformationSystem.UI.HubCollection
{
    //[Authorize]
    [HubName("messageNotification")]
    public class MessageNotificationHub : Hub
    {
        private readonly MessageNotification _messageNotification;

        public MessageNotificationHub() :
            this(MessageNotification.Instance)
        {

        }

        public MessageNotificationHub(MessageNotification messageNotification)
        {
            _messageNotification = messageNotification;
        }
        //public override System.Threading.Tasks.Task OnConnected()
        //{
        //    // map user and connection
        //    Clients.All.sayHello();
        //    return base.OnConnected();
        //}

    }
}