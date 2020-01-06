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
        string CheckMaterialsChangeStatus(MaterialsProcessStageDTO pickListStatus);
        List<ProcessSheetMaterialsDTO> GetMaterials();
        MaterialsProcessStageDTO GetMaterialStageStatus(MaterialsProcessStageDTO materialStatus);
        void UnShcheduleFromMaterials(Guid projectSheetId, Guid userId);
        bool SyncProjectSheetWithMaterials(bool suppressUnitOfWork = false);
        void UpdateMaterialsProcessingStage(Guid projectSheetId, Guid userId, string stageName, bool isDelete, bool isNotRequired = false);
        MaterialsProcessStageDTO UpdateMaterialsProcessingStage(MaterialsProcessStageDTO materialStatus);
    }
}
