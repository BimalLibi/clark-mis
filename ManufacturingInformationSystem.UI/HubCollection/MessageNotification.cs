using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Microsoft.AspNet.SignalR.Hubs;
using Microsoft.AspNet.SignalR;
using ManufacturingInformationSystem.Entities.Model;
using System.Linq;
using ManufacturingInformationSystem.Entities.DTOModel;
using Service.Pattern.Service.MessageNotification;

namespace ManufacturingInformationSystem.UI.HubCollection
{
    public class MessageNotification : IMessageNotification
    {
        private readonly static Lazy<MessageNotification> _instance = new Lazy<MessageNotification>(
           () => new MessageNotification(GlobalHost.ConnectionManager.GetHubContext<MessageNotificationHub>().Clients));

        

        private MessageNotification(IHubConnectionContext<dynamic> clients)
        {
            Clients = clients;
           
        }
        public MessageNotification()
        {
            Clients = GlobalHost.ConnectionManager
                              .GetHubContext<MessageNotificationHub>()
                              .Clients;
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

        public void BroadcastSubSchedulePicklistChangeEvent(List<ProcessSheetSubSchedulesDTO> subScheduleList)
        {
            Clients.All.broadcastSubSchedulePicklistChangeEvent(subScheduleList);
        }

        public void BroadcastRemoveSubScheduleEvent(string projectNumber)
        {
            Clients.All.broadcastRemoveSubScheduleEvent(projectNumber);
        }

        public void BroadcastCTWTSchedulePicklistChangeEvent(List<ProcessSheetCTWTSchedulesDTO> ctwtScheduleList)
        {
            Clients.All.broadcastCTWTSchedulePicklistChangeEvent(ctwtScheduleList);
        }

        public void BroadcastRemoveCTWTScheduleEvent(string projectNumber)
        {
            Clients.All.broadcastRemoveCTWTScheduleEvent(projectNumber);
        }

        public void BroadcastMaterialsChangeEvent(List<ProcessSheetMaterialsDTO> materialsList)
        {
            Clients.All.broadcastMaterialsChangeEvent(materialsList);
        }

        public void BroadcastRemoveMaterialsEvent(string projectNumber)
        {
            Clients.All.broadcastRemoveMaterialsEvent(projectNumber);
        }

        public void BroadcastStationChangeEvent(List<ProjectGoals> setGoals, List<ProjectGoals> offlineGoals, List<MonthlyProjectGoals> mthOfflineGoals)
        {
            var _setGoals = setGoals.Select(x => new
            {
                name = x.name,
                classLine = x.classLine, //pss.ProjectSheet.TruckModel.TruckModelCategory.Caption.ToLower(),
                model = x.model,
                sequenceNumber = x.sequenceNumber,
                plannedDate = x.plannedDate.Value.ToString("MM/dd/yyyy") ?? null,
                currentStation = x.currentStation,
                projectNumber = x.projectNumber,
                isDisplayed = x.isDisplayed,
                x.isECO,
                actualSetDate = x.actualSetDate != null ? x.actualSetDate.Value.ToString("MM/dd/yyyy") : null,
                actualOfflineDate = x.actualOfflineDate != null ? x.actualOfflineDate.Value.ToString("MM/dd/yyyy") : null,
                isProjectCritical = x.isProjectCritical || false,
                isProjectPastPromiseDate = x.isProjectPastPromiseDate || false,
                stations = x.stations,
                repairCount = x.repairCount,
                zeroDefectTruck = x.zeroDefectTruck,
                x.hasCheckAtFinal,
                x.showX,
                x.returnToAdjustCount
            }).ToList();
            var _offlineGoals = offlineGoals.Select(x => new
            {
                name = x.name,
                classLine = x.classLine, //pss.ProjectSheet.TruckModel.TruckModelCategory.Caption.ToLower(),
                model = x.model,
                sequenceNumber = x.sequenceNumber,
                plannedDate = x.plannedDate.Value.ToString("MM/dd/yyyy") ?? null,
                currentStation = x.currentStation,
                projectNumber = x.projectNumber,
                isDisplayed = x.isDisplayed,
                x.isECO,
                actualSetDate = x.actualSetDate != null ? x.actualSetDate.Value.ToString("MM/dd/yyyy") : null,
                actualOfflineDate = x.actualOfflineDate != null ? x.actualOfflineDate.Value.ToString("MM/dd/yyyy") : null,
                isProjectCritical = x.isProjectCritical || false,
                isProjectPastPromiseDate = x.isProjectPastPromiseDate || false,
                stations = x.stations,
                repairCount = x.repairCount,
                zeroDefectTruck = x.zeroDefectTruck,
                x.hasCheckAtFinal,
                x.showX,
                x.returnToAdjustCount
            }).ToList();

            Clients.All.broadcastStationChangeEvent(_setGoals, _offlineGoals, mthOfflineGoals);
        }

        public void broadcastProjectUnScheduled(string stationName, string projectNumber, List<MonthlyProjectGoals> mthOfflineGoals)
        {
            Clients.All.broadcastProjectUnScheduled(stationName, projectNumber, mthOfflineGoals);
        }

        public void BroadcastProjectScheduled(List<ProjectGoals> setGoals, List<ProjectGoals> offlineGoals, List<MonthlyProjectGoals> mthOfflineGoals)
        {
            var _setGoals = setGoals.Select(x => new
            {
                name = x.name,
                classLine = x.classLine, //pss.ProjectSheet.TruckModel.TruckModelCategory.Caption.ToLower(),
                model = x.model,
                sequenceNumber = x.sequenceNumber,
                plannedDate = x.plannedDate.Value.ToString("MM/dd/yyyy") ?? null,
                currentStation = x.currentStation,
                projectNumber = x.projectNumber,
                isDisplayed = x.isDisplayed,
                x.isECO,
                actualSetDate = x.actualSetDate != null ? x.actualSetDate.Value.ToString("MM/dd/yyyy") : null,
                actualOfflineDate = x.actualOfflineDate != null ? x.actualOfflineDate.Value.ToString("MM/dd/yyyy") : null,
                stations = x.stations
            }).ToList();
            var _offlineGoals = offlineGoals.Select(x => new
            {
                name = x.name,
                classLine = x.classLine, //pss.ProjectSheet.TruckModel.TruckModelCategory.Caption.ToLower(),
                model = x.model,
                sequenceNumber = x.sequenceNumber,
                plannedDate = x.plannedDate.Value.ToString("MM/dd/yyyy") ?? null,
                currentStation = x.currentStation,
                projectNumber = x.projectNumber,
                isDisplayed = x.isDisplayed,
                x.isECO,
                actualSetDate = x.actualSetDate != null ? x.actualSetDate.Value.ToString("MM/dd/yyyy") : null,
                actualOfflineDate = x.actualOfflineDate != null ? x.actualOfflineDate.Value.ToString("MM/dd/yyyy") : null,
                stations = x.stations
            }).ToList();

            Clients.All.broadcastProjectScheduled(_setGoals, _offlineGoals, mthOfflineGoals);
        }


        public void BlinkColor(List<LatestColorCodeDTO> srLocationMapDTO)
        {

            Clients.All.BlinkColor(srLocationMapDTO);
        }

        public void RefreshProductionStatusBoardData()
        {
            Clients.All.RefreshProductionStatusBoardData();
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