using ManufacturingInformationSystem.Entities.DTOModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service
{
    public interface IProcessSheetSubScheduleService
    {
        SubSchedulePickListStagesDTO ChangeSubSchedulePickListStatus(ChangeSubSchedulePickListStatusDTO pickListStatus, out bool? isAllComplete);
        string CheckPickListChangeStatus(ChangeSubSchedulePickListStatusDTO pickListStatus);
        ProcessSheetSubSchedulePickListDTO GetSubSchedulePicklistByProjectSheet(Guid projectSheetId);
        List<ProcessSheetSubSchedulesDTO> GetSubSchedules();
        bool SyncProjectSheetWithSubScheduleProcess();
        void UnScheduleFromSubSchedules(Guid projectSheetId, Guid userId);
    }
}
