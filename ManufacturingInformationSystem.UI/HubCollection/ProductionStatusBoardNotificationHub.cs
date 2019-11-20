using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNet.SignalR.Hubs;
using Microsoft.AspNet.SignalR;

namespace ManufacturingInformationSystem.UI.HubCollection
{
    //[Authorize]
    [HubName("productionStatusBoardNotification")]
    public class ProductionStatusBoardNotificationHub : Hub
    {
        private readonly ProductionStatusBoardNotification _productionStatusBoardNotification;

        public ProductionStatusBoardNotificationHub() :
            this(ProductionStatusBoardNotification.Instance)
        {

        }

        public ProductionStatusBoardNotificationHub(ProductionStatusBoardNotification productionStatusBoardNotification)
        {
            _productionStatusBoardNotification = productionStatusBoardNotification;
        }
    }
}