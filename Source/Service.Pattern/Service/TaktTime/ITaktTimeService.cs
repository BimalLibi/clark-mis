using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service.TaktTime
{
    public interface ITaktTimeService
    {
        IQueryable<ManufacturingInformationSystem.Entities.Model.TaktTime> GetAllTaktTime();
    }
}
