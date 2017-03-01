
using ManufacturingInformationSystem.Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service
{
    public interface ITruckModelCategoryService
    {
        IQueryable<TruckModelCategory> GetAllCategory();
    }
}
