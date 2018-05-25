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
    public interface IProjectSheetService
    {
        IQueryable<ProjectSheet> GetAllProjectSheet();
        ValidationDTO SetSequenceOrder(Guid id, int sequenceOrder);
        ProjectSheet GetById(Guid id);
        ValidationDTO Edit(ProjectSheet entity);
        ValidationDTO Create(ProjectSheet entity);
        ValidationDTO Delete(Guid id);
        ValidationDTO CreateProjectSheet(List<ProjectImported> entity);
        ValidationDTO DeleteProjectSheet(List<ProjectImported> entity);
        List<ProjectImported> GetProjectFromBAAN(out int totalCount, int displayStart, int take, DateTime? fromDate, DateTime? toDate);
        bool CheckProjectNumberExist(string barcode);
       // List<ProjectGoals> GetPlannedSetGoals();
       // List<ProjectGoals> GetPlannedOfflineGoals();
        List<MonthlyProjectGoals> GetMonthlySetGoals();
        List<MonthlyProjectGoals> GetMonthlyOfflineGoals();
        ProjectGoalsDTO GetGoalsByIds(List<Guid> ids);//, Guid processStageId);
        bool IsProjectClosed(Guid projectId);


        List<ProjectSetOfflineGoals> GetPlannedSetGoals();
        List<ProjectSetOfflineGoals> GetPlannedOfflineGoals();
        bool IsInProblematicState(Guid projectId, Guid currentStage);
        bool ImportProjectSheetDataFromExcel();
        ValidationDTO SyncProjectSheet(Guid projectId);

        ValidationDTO ImportProjectFromBAAN();
        IQueryable<MISImport> GetProjectsFromMISImport();
        List<MISImport> SyncMISImportProject(List<MISImport> _data);

        //ImportTimeStampAndDateFromLogAndComments
        ValidationDTO ImportTimeStampAndDateFromLogs();
        ValidationDTO SaveESQECO(ProjectSheet entity);
        ValidationDTO SaveProductionOrdersStatus(ProjectSheet entity);
        ValidationDTO SaveJobCard(ProjectSheet entity);
        ValidationDTO SavePlannedSetDate(ProjectSheet entity);
    }
}
