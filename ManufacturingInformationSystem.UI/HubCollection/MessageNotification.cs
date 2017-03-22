using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Microsoft.AspNet.SignalR.Hubs;
using Microsoft.AspNet.SignalR;
using ManufacturingInformationSystem.Entities.Model;

namespace ManufacturingInformationSystem.UI.HubCollection
{
    public class MessageNotification
    {
        private readonly static Lazy<MessageNotification> _instance = new Lazy<MessageNotification>(
           () => new MessageNotification(GlobalHost.ConnectionManager.GetHubContext<MessageNotificationHub>().Clients));
        private MessageNotification(IHubConnectionContext<dynamic> clients)
        {
            Clients = clients;
        }

        public static MessageNotification Instance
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

        public void BroadcastStationChangeEvent(List<ProjectGoals> setGoals, List<ProjectGoals> offlineGoals, List<MonthlyProjectGoals> mthSetGoals, List<MonthlyProjectGoals> mthOfflineGoals)
        {
            Clients.All.broadcastStationChangeEvent(setGoals,offlineGoals, mthSetGoals, mthOfflineGoals);
        }

        public void broadcastProjectUnScheduled(string stationName, string projectNumber, List<MonthlyProjectGoals> mthSetGoals, List<MonthlyProjectGoals> mthOfflineGoals)
        {
            Clients.All.broadcastProjectUnScheduled(stationName, projectNumber, mthSetGoals, mthOfflineGoals);
        }



        //public void SendNotification(List<NotificationUserDTO> recipients)
        //{
        //    foreach (var item in recipients)
        //    {
        //        Clients.User(item.UserID.ToString()).sendNotification(item.Message.ToString(), item.NotificationLogID);
        //    }
        //}

        //public void SendInvitation(List<NewInvitationDTO> invitationRecipient)
        //{
        //    foreach (var item in invitationRecipient)
        //    {
        //        Clients.User(item.UserID.ToString()).SendInvitation();
        //    }
        //}
    }
}