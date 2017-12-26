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
    public class AndOnNotification
    {
        private readonly static Lazy<AndOnNotification> _instance = new Lazy<AndOnNotification>(
           () => new AndOnNotification(GlobalHost.ConnectionManager.GetHubContext<AndOnNotificationHub>().Clients));
        private AndOnNotification(IHubConnectionContext<dynamic> clients)
        {
            Clients = clients;
        }

        public static AndOnNotification Instance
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





        public void Test(srLocationMapDTO hello)
        {
            
            Clients.All.Test(hello);
        }
        public void AandonColorForIneractiveUI(srLocationMapDTO locationMapDTOInteractiveUI)
        {

            Clients.All.AandonColorForIneractiveUI(locationMapDTOInteractiveUI);
        }
        public void EndShiftTime(DateTime ? endShiftTime)
        {

            Clients.All.EndShiftTime(endShiftTime);
        }
        public void EndShiftTimeInteractiveUI(DateTime? endShiftTime)
        {

            Clients.All.EndShiftTimeInteractiveUI(endShiftTime);
        }

       
    }
}