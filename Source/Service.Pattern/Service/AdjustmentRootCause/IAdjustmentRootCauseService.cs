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
    public interface IAdjustmentRootCauseService
    {
        IQueryable<AdjustmentRootCause> GetAllAdjustmentRootCause();
        AdjustmentRootCause GetById(Guid id);
        ValidationDTO Edit(AdjustmentRootCause entity);
        ValidationDTO Create(AdjustmentRootCause entity);
        ValidationDTO Delete(Guid id);
         ValidationDTO EditReorder(string[] entity);
    }
}
