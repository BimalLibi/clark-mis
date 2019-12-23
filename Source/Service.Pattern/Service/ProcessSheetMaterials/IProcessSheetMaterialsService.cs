using ManufacturingInformationSystem.Entities.DTOModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service
{
    public interface IProcessSheetMaterialsService
    {
        List<ProcessSheetMaterialsDTO> GetMaterials();
        bool SyncProjectSheetWithMaterials(bool suppressUnitOfWork = false);
        void UnScheduleFromMaterials(Guid projectSheetId, Guid userId);
        void UpdateMaterialsProcessingStage(Guid projectSheetId, Guid userId, string stageName, bool isDelete);
    }
}
