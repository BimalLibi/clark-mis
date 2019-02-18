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
        QAModuleReportDTO GetInitQualityModuleReport();
        QAModuleReportDTO GetQualityModuleReportData(int skip, int maxResultCount, DateTime? fromDate, DateTime? toDate, string projectNUmber, string serialNumber, string modelFamily, string questionSet, List<DataTableColumn> columns);
        DataTable GetQualityModuleReportDataTable(int skip, int maxResultCount, DateTime? fromDate, DateTime? toDate, string projectNUmber, string serialNumber, string modelFamily, string questionSet, List<DataTableColumn> columns);
    }
}
