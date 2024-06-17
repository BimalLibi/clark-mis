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
        DataSet GetQualityModuleFailedReport(int skip, int maxResultCount, DateTime? fromDate, DateTime? toDate, string projectNUmber, string serialNumber, string modelFamily, string questionSet, bool skipPagination = false);
         
        List<ReportColumnsInfo> GetSchemaForQualitySummary();
        DataTable GetQualityModuleSummaryReport( DateTime? fromDate, DateTime? toDate, string modelFamily);

        List<ReportColumnsInfo> GetSchemaForQualityReport1();
        DataSet GetQualityModuleReport1Detail(DateTime? fromDate, DateTime? toDate, string modelFamily, string severity, bool exporting = false);

        List<ReportColumnsInfo> GetSchemaForQualityReport5();
        DataSet GetQualityModuleReport5Detail(DateTime? fromDate, DateTime? toDate, string modelFamily, string severity, bool exporting = false);
        List<QAFailedQuestionsReportDTO> GetQAFailedQuestionsReportDetails(DateTime? fromDate, DateTime? toDate, string truckCatIds, string severity);

        List<ReportColumnsInfo> GetSchemaForQualityReport2And3(string modelFamily, string categories, string severity, string qualitymodel);
        DataSet GetQualityModuleReport2And3Detail(DateTime? fromDate, DateTime? toDate, string modelFamily, string categories, string adjRootCause, string severity, string qualitymodel, bool exporting = false);

        List<ReportColumnsInfo> GetSchemaForQualityReport4(string questions);
        DataSet GetQualityModuleReport4Detail(DateTime? fromDate, DateTime? toDate, string modelFamily, string qualityModuleIds, string questions, bool exporting = false);
        
        List<GetSubSchedulesDTO> QueueSubScheduleData();
        List<SubSchedulePickListItemDTO> GetWLD_PNT_PickList(string projectSheetNumber);
        List<ProcessSheetSubSchedulesDTO> GetSubSchedules();
        List<ProcessSheetCTWTSchedulesDTO> GetCTWTSchedules();
        List<GetCTWTSchedulesDTO> QueueCTWTScheduleData();
        List<SubSchedulePickListPrintDTO> GetSubSchedulesPickListPrintByProjectSheet(Guid projectSheetId);
        List<CTWTSchedulePickListPrintDTO> GetCTWTSchedulesPickListPrintByProjectSheet(Guid projectSheetId);
        List<ProcessSheetMaterialsDTO> GetMaterials();
        List<GetMaterialsDTO> QueueMaterialsData();
        List<QualityModuleReport7DTO> GetQualityModuleReport7QueryData(DateTime? fromDate, DateTime? toDate, string questionIds, bool exporting = false);
    }
}
