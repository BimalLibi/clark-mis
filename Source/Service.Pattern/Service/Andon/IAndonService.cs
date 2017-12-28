using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Identity;
using System.Web;

namespace Service.Pattern.Service
{
    public interface IAndOnService
    {
        List<LocationMapDTO> GetAllAndOnStation();
        List<LatestColorCodeDTO> GetColorCodeForBlink();
        AndOnDTO GetLatestStationStatus(Guid id);

        DateTime? GetEndShiftTime();
        bool GetActiveStationStatus();
        //string TimeFormat(Int64 timeelapsed);

    }
}
