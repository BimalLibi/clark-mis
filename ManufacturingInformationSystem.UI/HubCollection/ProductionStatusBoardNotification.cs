using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Microsoft.AspNet.SignalR.Hubs;
using Microsoft.AspNet.SignalR;
using ManufacturingInformationSystem.Entities.Model;
using System.Linq;
using ManufacturingInformationSystem.Entities.DTOModel;

namespace ManufacturingInformationSystem.UI.HubCollection
{
    public class ProductionStatusBoardNotification
    {
        private readonly static Lazy<ProductionStatusBoardNotification> _instance = new Lazy<ProductionStatusBoardNotification>(
           () => new ProductionStatusBoardNotification(GlobalHost.ConnectionManager.GetHubContext<ProductionStatusBoardNotificationHub>().Clients));
        private ProductionStatusBoardNotification(IHubConnectionContext<dynamic> clients)
        {
            Clients = clients;
        }

        public static ProductionStatusBoardNotification Instance
        {
            get
            {
                return _instance.Value;
            }
        }
        private IHubConnectionContext<dynamic> Clients
        {
            get;
            set;
        }
        public void SyncronizeData(bool refreshData)
        {
            Clients.All.SyncronizeData(refreshData);
        }
    }
}