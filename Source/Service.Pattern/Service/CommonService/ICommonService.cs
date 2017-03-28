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
    public interface ICommonService
    {
        IQueryable<ProductionOrdersStatus> GetAllProductionOrderStatus();
        IQueryable<JobCard> GetAllJobCard();
        IQueryable<Reason> GetAllReason();
        IQueryable<ConfigurationNumberOfDays> GetNumberOfDays();
        List<string> GetHolidayList();
        ValidationDTO UpdateConfigNumberOfDays(int day);
    }
}
