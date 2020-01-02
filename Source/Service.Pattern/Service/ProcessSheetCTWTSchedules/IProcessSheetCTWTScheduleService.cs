using ManufacturingInformationSystem.Entities.DTOModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service
{
    public interface IProcessSheetCTWTScheduleService
    {
        CTWTSchedulePickListStagesDTO ChangeCTWTSchedulePickListStatus(ChangeCTWTSchedulePickListStatusDTO pickListStatus, out bool isAllComplete);
        string CheckCTWTPickListChangeStatus(ChangeCTWTSchedulePickListStatusDTO pickListStatus);
        ProcessSheetCTWTSchedulePickListDTO GetCTWTSchedulePicklistByProjectSheet(Guid projectSheetId);
        List<ProcessSheetCTWTSchedulesDTO> GetCTWTSchedules();
        bool SyncProjectSheetWithCTWTScheduleProcess(bool suppressUnitOfWork = false);
        void UnScheduleFromCTWTSchedules(Guid projectSheetId, Guid userId);
        void UpdateCTWTScheduleProcessingStage(Guid projectSheetId, Guid userId, string stageName, bool isDelete);
    }
}
