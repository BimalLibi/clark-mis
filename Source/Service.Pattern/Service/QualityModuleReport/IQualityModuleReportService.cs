using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Identity;
using System.Web;
using System.Data;

namespace Service.Pattern.Service
{
    public interface IQualityModuleReportService
    {
        QAModuleReportDTO GetInitQualityModuleFailedReport();
        QAModuleReportDTO GetQualityModuleFailedReportData(int skip, int maxResultCount, DateTime? fromDate, DateTime? toDate, string projectNUmber, string serialNumber, string modelFamily, string questionSet);
        DataTable GetQualityModuleFailedReportDataTable(int skip, int maxResultCount, DateTime? fromDate, DateTime? toDate, string projectNUmber, string serialNumber, string modelFamily, string questionSet);

        QAModuleReportDTO GetInitQualityModuleSummaryReport();
        QAModuleReportDTO GetQualityModuleSummaryReportData(DateTime? fromDate, DateTime? toDate, string modelFamily);
        DataTable GetQualityModuleSummaryReportDataTable(DateTime? fromDate, DateTime? toDate, string modelFamily);

        QAModuleReportDTO GetInitQualityModuleReport1();
        QAModuleReportDTO GetQualityModuleReport1Data(DateTime? fromDate, DateTime? toDate, string modelFamily, string severity, bool exporting = false);
        DataTable GetQualityModuleReport1DataTable(DateTime? fromDate, DateTime? toDate, string modelFamily, string severity, bool exporting = false);

        QAModuleReportDTO GetInitQualityModuleReport5();
        QAModuleReportDTO GetQualityModuleReport5Data(DateTime? fromDate, DateTime? toDate, string modelFamily, string severity, bool exporting = false);
        DataTable GetQualityModuleReport5DataTable(DateTime? fromDate, DateTime? toDate, string modelFamily, string severity, bool exporting = false);

        QAModuleReportDTO GetInitQualityModuleReport2And3(string modelFamily, string categories, string severity, string qualitymodel, DateTime? fromDate, DateTime? toDate, string adjRootCause);
        QAModuleReportDTO GetQualityModuleReport2And3Data(DateTime? fromDate, DateTime? toDate, string modelFamily, string categories, string adjRootCause, string severity, string qualitymodel, bool exporting = false);
        Tuple<DataTable,List<QualityModuleReport2and3DTO>> GetQualityModuleReport2And3DataTableAndSortedList(DateTime? fromDate, DateTime? toDate, string modelFamily, string categories, string adjRootCause, string severity, string qualitymodel, bool exporting = false);

        QAModuleReportDTO GetInitQualityModuleReport4(string questions);
        QAModuleReportDTO GetQualityModuleReport4Data(DateTime? fromDate, DateTime? toDate, string modelFamily, string qualityModuleIds, string questions, bool exporting = false);
        DataTable GetQualityModuleReport4DataTable(DateTime? fromDate, DateTime? toDate, string modelFamily, string qualityModuleIds, string questions, bool exporting = false);

        List<TruckFamilyQualityModuleQuestion> GetTruckFamilyQualityModuleQuestions(List<Guid> QuestionIds);

        QAModuleReportDTO GetInitQualityModuleReport7();
        QAModuleReportDTO GetQualityModuleReport7Data(DateTime? fromDate, DateTime? toDate, string modelFamily, string severity, string questionId, bool exporting = false);
        DataTable GetQualityModuleReport7ExportExcelData(DateTime? fromDate, DateTime? toDate, string modelFamily, string severity, string questionId, bool exporting = false);
    }
}
