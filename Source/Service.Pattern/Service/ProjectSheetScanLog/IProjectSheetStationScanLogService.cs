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
    public interface IProjectSheetStationScanLogService
    {
        IQueryable<ProjectSheetStationScanLog> GetAllProjectSheetStationScanLog();
        List<ProjectSheetStationScanLogDTO> GetByProjectId(Guid id);
        bool AddComment(Guid projectScanLogId, string comment, List<Guid> reasondId);
        bool AddCommentFromEPS(Guid projectScanLogId, string comment, Guid? reasondId, Guid userId);
        ProjectSheetStationScanLog GetById(Guid id);
        ValidationDTO Edit(ProjectSheetStationScanLog entity);
        ValidationDTO Create(ProjectSheetStationScanLog entity);
        ValidationDTO Delete(Guid id);
    }
}
