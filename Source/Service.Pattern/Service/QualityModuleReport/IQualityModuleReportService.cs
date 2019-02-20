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
        QAModuleReportDTO GetQualityModuleSummaryReportData(int skip, int maxResultCount, DateTime? fromDate, DateTime? toDate, string modelFamily);
        DataTable GetQualityModuleSummaryReportDataTable(int skip, int maxResultCount, DateTime? fromDate, DateTime? toDate, string modelFamily);

    }
}
