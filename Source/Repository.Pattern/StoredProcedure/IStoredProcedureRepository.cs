using ManufacturingInformationSystem.Entities.DTOModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManufacturingInformationSystem.Entities.Model;

namespace Repository.Pattern.Repositories
{
    public interface IStoredProcedureRepository
    {
        List<UserManagementDTO> UserManagement_ListOfUsers();
        List<ProjectImported> GetProjectFromBAAN(List<string> projectNumbers, out int totalCount, int rowStart, int rowEnd, DateTime? fromDate,DateTime? toDate);
        ProjectImported GetProjectByProjectNumberFromBAAN(string projectNumber);
        List<VariantOptionDTO> GetVariantOptionByProjectSheet(string projectSheetNumber);
        List<CBOMDTO> GetCBOMByProjectSheet(string projectSheetNumber);
        List<PickListDTO> GetPickListByProjectSheet(string projectSheetNumber);
        List<ProjectGoals> GetProjectSetAndOfflineGoals();
        List<MISImportDTO> ImportProjectFromBAAN(List<string> projectNumberList);
        List<AndOnReportDTO> GetReprtData(DateTime fromDate, DateTime toDate);
        int DeleteMISImportProjectNumber(string projectNumber);

        List<ReportColumnsInfo> GetSchemaForQualityFail();
        DataTable GetQualityModuleFailedReport(int skip, int maxResultCount, DateTime? fromDate, DateTime? toDate, string projectNUmber, string serialNumber, string modelFamily, string questionSet);
         
        List<ReportColumnsInfo> GetSchemaForQualitySummary();
        DataTable GetQualityModuleSummaryReport(int skip, int maxResultCount, DateTime? fromDate, DateTime? toDate, string modelFamily);

    }
}
