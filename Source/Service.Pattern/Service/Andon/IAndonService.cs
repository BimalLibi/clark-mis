using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Identity;
using System.Web;
using ManufacturingInformationSystem.Entities.Enum;

namespace Service.Pattern.Service
{
    public interface IAndOnService
    {
        List<LocationMapDTO> GetAllAndOnStation();
        LocationMapDTO GetAllAndOnStationDataByLocationId(Guid locationId);
        List<LatestColorCodeDTO> GetColorCodeForBlink();
        AndOnDTO GetLatestStationStatus(Guid id);

        DateTime? GetEndShiftTime();
        SoundAlertLevelEnum GetActiveStationStatus();
        //string TimeFormat(Int64 timeelapsed);

    }
}
