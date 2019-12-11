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
        ProcessSheetCTWTSchedulePickListDTO GetCTWTSchedulePicklistByProjectSheet(Guid projectSheetId);
        List<ProcessSheetCTWTSchedulesDTO> GetCTWTSchedules();
        bool SyncProjectSheetWithCTWTScheduleProcess(bool suppressUnitOfWork = false);
    }
}
