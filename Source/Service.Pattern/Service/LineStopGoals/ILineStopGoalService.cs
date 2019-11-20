using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service.LineStopGoals
{
    public interface ILineStopGoalService
    {
        IQueryable<LineStopGoal> GetAllLineStopGoal();
        ValidationDTO Create(LineStopGoalCreateDTO entity, bool continueWithAnotherOperation = false);
        ValidationDTO Edit(LineStopGoalEditDTO entity);
        LineStopGoal GetById(Guid id);
        ValidationDTO Delete(Guid hvLineStopGoalId, Guid lvLineStopGoalId);
    }
}
