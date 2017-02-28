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
    public interface ITruckModelService
    {
        IQueryable<TruckModel> GetAllTruckModel();
        TruckModel GetById(Guid id);
        ValidationDTO Edit(TruckModel entity);
        ValidationDTO Create(TruckModel entity);
        ValidationDTO Delete(Guid id);
    }
}
