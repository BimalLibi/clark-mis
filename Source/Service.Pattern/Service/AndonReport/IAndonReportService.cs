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
    public interface IAndonReportService
    {
        ReportDTO GetAllAndOnStationReport(DateTime startDate, DateTime endDate, Guid? issueLevelId);
        ChartData GetAllAndOnStationReportForChart(DateTime startDate, DateTime endDate, Guid? issueLevelId);
        IQueryable<AndOnEventDTO> GetAllCommentLogEvent(DateTime startDate, DateTime endDate, Guid? issueLevelId, Guid? categoryId);
        ValidationDTO UpdateCommentLogEvent(Guid id, string comment);
        AndOnEvent GetById(Guid id);
        ValidationDTO UpdateAndOnComment(AndOnEvent entity);
    }
}
