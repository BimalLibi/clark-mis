using ManufacturingInformationSystem.Entities.DTOModel;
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
        ValidationDTO Create(TaktTimeCreateDTO entity, bool continueWithAnotherOperation = false);
        ValidationDTO Edit(TaktTimeEditDTO entity);
        ManufacturingInformationSystem.Entities.Model.TaktTime GetById(Guid id);
        ValidationDTO Delete(Guid hvTaktTimeid, Guid lvTaktTimeid);


    }
}
