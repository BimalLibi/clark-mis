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
    public interface ICommonService
    {
        IQueryable<ProductionOrdersStatus> GetAllProductionOrderStatus();
        IQueryable<JobCard> GetAllJobCard();
        IQueryable<Reason> GetAllReason();
        IQueryable<ApplicationConfig> GetAllConfiguration();
        List<string> GetHolidayList();
        ValidationDTO UpdateConfigOfflineNumberOfDays(string keySystemName, int day);
        ValidationDTO UpdateConfigNumberOfDays(int day);
        IQueryable<AndOnCategory> GetAllAndOnCategories();
        IQueryable<AndOnIssueLevel> GetAllAndOnColor();
        IQueryable<AndOnLocation> GetAllAndOnLocation();
        IQueryable<CellProvider> GetAllCellProvider();

        ValidationDTO ReportAndOnIssue(AndOnIssueLevelDTO model);

        ValidationDTO StartEndShift(bool isStartShift);
        bool IsStartShift();
        List<UserNotificationMatrixDTO> GetUserNotificationMatrix(Guid issueId, Guid? categoryId, Guid lineId);
        ValidationDTO StartShiftSchedular();
        ValidationDTO EndShiftSchedular();

        IQueryable<QualityCheckResult> GetQualityCheckResults();
        ValidationDTO RespondAndOnIssue(Guid andOnStationId);
        ValidationDTO UpdateConfigSubScheduleDays(string keySystemName, int day);
        DateTime AddDaysToGetEndWorkingDate(int days, DateTime _date);
    }
}
