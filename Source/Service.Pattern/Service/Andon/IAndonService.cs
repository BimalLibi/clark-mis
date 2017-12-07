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
        //Int64 Time(string Time);
        //string TimeFormat(Int64 timeelapsed);
      
    }
}
