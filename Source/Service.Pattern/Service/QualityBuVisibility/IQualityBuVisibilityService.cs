using ManufacturingInformationSystem.Entities.DTOModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service.QualityBuVisibility
{
    public interface IQualityBuVisibilityService
    {
        List<OfflineCompletedDto> GetCompletedOfflineStation();
        List<OfflineCompletedDto> GetInitialScanAdjStation();
        List<OfflineCompletedDto> GetCompletedRecheckStation();
    }
}
