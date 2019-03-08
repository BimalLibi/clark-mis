
using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service
{
    public interface IPickListTypeService
    {
        IQueryable<PickListType> GetAllPickListType();
        PickListType GetById(Guid id);
        ValidationDTO Create(PickListType entity);
        ValidationDTO Edit(PickListType entity);
        ValidationDTO Delete(Guid id);
    }
}
