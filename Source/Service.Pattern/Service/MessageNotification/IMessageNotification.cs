using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service.MessageNotification
{
    public interface IMessageNotification
    {
        void BlinkColor(List<LatestColorCodeDTO> srLocationMapDTO);
        void BroadcastCTWTSchedulePicklistChangeEvent(List<ProcessSheetCTWTSchedulesDTO> ctwtScheduleList);
        void BroadcastMaterialsChangeEvent(List<ProcessSheetMaterialsDTO> materialsList);
        void BroadcastProjectScheduled(List<ProjectGoals> setGoals, List<ProjectGoals> offlineGoals, List<MonthlyProjectGoals> mthOfflineGoals);
        void broadcastProjectUnScheduled(string stationName, string projectNumber, List<MonthlyProjectGoals> mthOfflineGoals);
        void BroadcastRemoveCTWTScheduleEvent(string projectNumber);
        void BroadcastRemoveMaterialsEvent(string projectNumber);
        void BroadcastRemoveSubScheduleEvent(string projectNumber);
        void BroadcastStationChangeEvent(List<ProjectGoals> setGoals, List<ProjectGoals> offlineGoals, List<MonthlyProjectGoals> mthOfflineGoals);
        void BroadcastSubSchedulePicklistChangeEvent(List<ProcessSheetSubSchedulesDTO> subScheduleList);
        void RefreshProductionStatusBoardData();
    }
}
