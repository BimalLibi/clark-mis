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
    public interface IProjectSheetScheduleService
    {
        ValidationDTO SaveProjectScheduleList(List<ProjectSheetSchedule> entity);
        ValidationDTO SaveProjectSchedule(ProjectSheetSchedule entity, bool suppressUnitOfWork = false);
        IQueryable<ProjectSheetSchedule> GetAllProjectSheetSchedule();
        ValidationDTO UndoSchedule(Guid projectSheetId, Guid processStageId);
    }
}
