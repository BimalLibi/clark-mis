using ManufacturingInformationSystem.Entities.DTOModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Linq.Expressions;
using System.Dynamic;
using Newtonsoft.Json;
using System.Net.Http;
using Repository.Infrastructure.Extensions;
using Repository.Pattern.UnitOfWork;
using Repository.Pattern.Repositories;
using ManufacturingInformationSystem.Entities.Model;

namespace Service.Pattern.Service
{
    public class QualityModuleReportService : IQualityModuleReportService
    {
        #region Initialization
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IStoredProcedureRepository _storedProcedureRepository;
        private readonly IQAQuestionCategoryRepository _qAQuestionCategoryRepository;
        private readonly ITruckFamilyQuestionManagementRepository _truckFamilyQuestionManagementRepository;
        private readonly IProjectSheetQualityModuleDetailRepository _projectSheetQualityModuleDetailRepository;
        public QualityModuleReportService(
             IUnitOfWorkAsync unitOfWork,
             IStoredProcedureRepository storedProcedureRepository,
             IQAQuestionCategoryRepository qAQuestionCategoryRepository,
             ITruckFamilyQuestionManagementRepository truckFamilyQuestionManagementRepository,
             IProjectSheetQualityModuleDetailRepository projectSheetQualityModuleDetailRepository
            )
        {
            _unitOfWork = unitOfWork;
            _storedProcedureRepository = storedProcedureRepository;
            _qAQuestionCategoryRepository = qAQuestionCategoryRepository;
            _truckFamilyQuestionManagementRepository = truckFamilyQuestionManagementRepository;
            _projectSheetQualityModuleDetailRepository = projectSheetQualityModuleDetailRepository;
        }

        #endregion

        #region failed report
        public QAModuleReportDTO GetInitQualityModuleFailedReport()
        {
            var result = new QAModuleReportDTO();
            var reportColumns = GetReportColumnName();
            reportColumns.Reverse();
            reportColumns.Add(new DataTableColumn
            {
                mData = null,
                aTargets = new int[] { 0 },
                bSearchable = false,
                bSortable = false,
                title = "S.N."
            });
            reportColumns.Reverse();
            var htmlTable = new StringBuilder();
            foreach (var column in reportColumns)
            {
                htmlTable.Append("<th>" + column.mData + "</th>");
            }
            result.DataTableColumns = reportColumns;
            result.HTMLTable = htmlTable.ToString();
            return result;
        }

        public QAModuleReportDTO GetQualityModuleFailedReportData(int skip, int maxResultCount, DateTime? fromDate, DateTime? toDate, string projectNUmber, string serialNumber, string modelFamily, string questionSet)
        {
            var result = new QAModuleReportDTO();
            var reportDataTable = new System.Data.DataTable("reportTable");

            //perpare my result here
            var dataSet = _storedProcedureRepository.GetQualityModuleFailedReport(skip, maxResultCount, fromDate, toDate, projectNUmber, serialNumber, modelFamily, questionSet);

            var countRow = dataSet.Tables[0].AsEnumerable().Select(x => new
            {
                TotalCount = x.Field<Int32>("TotalRecordCount")
            }).FirstOrDefault();
            reportDataTable = dataSet.Tables[1];

            var json = JsonConvert.SerializeObject(reportDataTable.ToDynamicList(), Formatting.Indented);

            result.TotalDataCount = countRow.TotalCount;
            result.TableData = json.Replace("\r\n", "");
            result.TotalDisplayRecord = countRow.TotalCount;
            return result;


            #region Commented Codes

            //query
            //var res = reportDataTable.AsEnumerable()
            //        .Select(x => mappedRow(x, col_map));

            //var r = JsonConvert.DeserializeObject(json);

            //  var data = new[] {
            //    new { Product = "Product 1", Year = 2009, Sales = 1212 },
            //    new { Product = "Product 2", Year = 2009, Sales = 522 },
            //    new { Product = "Product 1", Year = 2010, Sales = 1337 },
            //    new { Product = "Product 2", Year = 2011, Sales = 711 },
            //    new { Product = "Product 2", Year = 2012, Sales = 2245 },
            //    new { Product = "Product 3", Year = 2012, Sales = 1000 }
            //};

            //  var pivotTable = data.ToPivotTable(
            //            item => item.Year,
            //            item => item.Product,
            //            items => items.Any() ? items.Sum(x => x.Sales) : 0);

            //var fields = new List<Field>();

            //foreach (var item in reportColumns)
            //{
            //    fields.Add(new Field(item.mData, typeof(string)));
            //}
            //Type constructed = new DynamicClass(fields).GetType();
            //Type generic = constructed.GetGenericTypeDefinition().ReflectedType;

            //var a = JsonConvert.SerializeObject(JsonConvert.DeserializeObject(json));  

            //var jsonresult = JsonConvert.DeserializeObject<List<object>>(json).Select(x => JsonConvert.SerializeObject(x)).ToList();

            //if (jsonresult != null)
            //{
            //    //var r = new RouteValueDictionary(jsonresult[3]);
            //    //foreach (var bulbs in r)
            //    //{
            //        //var value = JsonConvert.SerializeObject(bulbs.Value);//.Replace("{{", "{").Replace("}}", "}");
            //        //var a = JsonConvert.DeserializeObject<LightSettingDto>(value);
            //        //var u = new LightSettingDto
            //        //{
            //        //    id = Convert.ToInt32(bulbs.Key),
            //        //    name = a.name,
            //        //    state = a.state,
            //        //    manufacturername = a.manufacturername,
            //        //    modelid = a.modelid,
            //        //    productid = a.productid,
            //        //    productname = a.productname,
            //        //    swconfigid = a.swconfigid,
            //        //    swversion = a.swversion,
            //        //    type = a.type,
            //        //    uniqueid = a.uniqueid
            //        //};
            //        //result.Add(u);
            //    //}
            //}

            //var j = jsonresult.Select(x => JsonConvert.DeserializeObject<object>(x)).ToList();

            //var content = new StringContent(json, Encoding.UTF8, "application/json");


            #endregion

        }

        public DataTable GetQualityModuleFailedReportDataTable(int skip, int maxResultCount, DateTime? fromDate, DateTime? toDate, string projectNUmber, string serialNumber, string modelFamily, string questionSet)
        {
            var data = _storedProcedureRepository.GetQualityModuleFailedReport(skip, maxResultCount, fromDate, toDate, projectNUmber, serialNumber, modelFamily, questionSet, true);

            return data.Tables[1];
            #region Commented Codes
            // var reportColumns = GetReportColumnName(); // columns;
            //var reportDataTable = new System.Data.DataTable("reportTable");
            //reportDataTable.Columns.AddRange(reportColumns
            //    .Select(x => new System.Data.DataColumn
            //    {
            //        ColumnName = x.mData,
            //        DataType = typeof(string)
            //    }).ToArray());

            //reportDataTable = _storedProcedureRepository.GetQualityModuleFailedReport(skip, maxResultCount, fromDate, toDate, projectNUmber, serialNumber, modelFamily, questionSet);

            // DataRow dr = null; 
            //set all data to datatable read from database
            //foreach (var data in dataList)
            //{
            //    dr = reportDataTable.NewRow();
            //    foreach (var item in reportColumns)
            //    {
            //        var propertyInfo = data.GetType().GetProperty(item.mData);
            //        var value = propertyInfo.GetValue(data, null);
            //        dr[item.mData] = value;
            //    }
            //    reportDataTable.Rows.Add(dr);
            //} 
            //return reportDataTable;
            #endregion
        }


        private List<DataTableColumn> GetReportColumnName()
        {
            var result = _storedProcedureRepository.GetSchemaForQualityFail();

            return result.Select((x, index) => new DataTableColumn
            {
                mData = x.ColumnName.ChangeToCamelCase().RemoveAllSpecialCharacters(),//x.Caption.FirstCharToUpper(),
                aTargets = new int[] { index + 1 },
                title = x.Caption.ToCapitizeString(),
                //width = x.width
            }).ToList();

            #region Commented Codes 
            //Random random = new Random();
            //var result = new List<string>();
            //result.Add("Project");
            //result.Add("SerialNumber");
            //result.Add("TotalNumberActivequestionsforthemodel");
            //result.Add("QAFinalApprovalDate");
            //result.Add("WeeknumberofQAFinalApprovalDate");
            //result.Add("QAInspectors");
            //result.Add("RepairPersons");
            //result.Add("ElapsedtimeQuestionset1");
            //result.Add("ElapsedtimeQuestionset2");
            //result.Add("ElapsedTimeQAstartToFinalApproval");

            //var randomSeverity = random.Next(1, 6);
            //for (int i = 0; i < randomSeverity; i++)
            //{
            //    result.Add("Severity" + (i + 1));
            //}

            //var randomCategory = random.Next(1, 6);
            //for (int i = 0; i < randomCategory; i++)
            //{
            //    result.Add("Category" + (i + 1));
            //}

            //var randomAdjustment = random.Next(1, 6);
            //for (int i = 0; i < randomAdjustment; i++)
            //{
            //    result.Add("Adjustment" + (i + 1));
            //}

            //result.Add("QuestionRefNumberFailed");
            //result.Add("FailedValue");
            //result.Add("FailedComments");
            //result.Add("AdjustmentComments");
            //result.Add("AdjustmentRootCauseCode");

            #endregion
        }

        #endregion

        #region summary report

        public QAModuleReportDTO GetInitQualityModuleSummaryReport()
        {
            var result = new QAModuleReportDTO();
            var reportColumns = GetSummaryReportColumnName();
            reportColumns.Reverse();
            reportColumns.Add(new DataTableColumn
            {
                mData = null,
                aTargets = new int[] { 0 },
                bSearchable = false,
                bSortable = false,
                title = "S.N."
            });
            reportColumns.Reverse();
            var htmlTable = new StringBuilder();
            foreach (var column in reportColumns)
            {
                htmlTable.Append("<th>" + column.mData + "</th>");
            }
            result.DataTableColumns = reportColumns;
            result.HTMLTable = htmlTable.ToString();
            return result;
        }

        public QAModuleReportDTO GetQualityModuleSummaryReportData(DateTime? fromDate, DateTime? toDate, string modelFamily)
        {
            var result = new QAModuleReportDTO();
            var reportDataTable = new System.Data.DataTable("reportTable");

            //perpare my result here
            reportDataTable = _storedProcedureRepository.GetQualityModuleSummaryReport(fromDate, toDate, modelFamily);
            var json = JsonConvert.SerializeObject(reportDataTable.ToDynamicList(), Formatting.Indented);

            result.TotalDataCount = reportDataTable.Rows.Count;
            result.TableData = json.Replace("\r\n", "");
            result.TotalDisplayRecord = reportDataTable.Rows.Count;
            return result;
        }


        public DataTable GetQualityModuleSummaryReportDataTable(DateTime? fromDate, DateTime? toDate, string modelFamily)
        {
            return _storedProcedureRepository.GetQualityModuleSummaryReport(fromDate, toDate, modelFamily);
        }

        private List<DataTableColumn> GetSummaryReportColumnName()
        {
            var result = _storedProcedureRepository.GetSchemaForQualitySummary();

            return result.Select((x, index) => new DataTableColumn
            {
                mData = x.ColumnName.ChangeToCamelCase().RemoveAllSpecialCharacters(),//x.Caption.FirstCharToUpper(),
                aTargets = new int[] { index + 1 },
                title = x.Caption.ToCapitizeString(),
                //width = x.width
            }).ToList();

        }
        #endregion

        #region  report1

        public QAModuleReportDTO GetInitQualityModuleReport1()
        {
            int categoryCount = _qAQuestionCategoryRepository.TableAsNoTracking.Count(x => x.IsActive);
            var categoryRange = (new int[] { 5, categoryCount + 5 }).ToList();

            var result = new QAModuleReportDTO();
            var reportColumns = GetReport1ColumnName();
            reportColumns.Reverse();
            reportColumns.Add(new DataTableColumn
            {
                mData = null,
                aTargets = new int[] { 0 },
                bSearchable = false,
                bSortable = false,
                title = "S.N."
            });


            reportColumns.Reverse();
            var htmlTable = new StringBuilder();
            var borderClass = "";
            foreach (var column in reportColumns)
            {
                borderClass = (categoryRange.Contains(column.aTargets[0])) ? "apply-border" : string.Empty;
                htmlTable.Append($"<th class='{borderClass}'>{column.mData}</th>");
            }
            result.DataTableColumns = reportColumns.Select(x => new DataTableColumn
            {
                aTargets = x.aTargets,
                bSearchable = x.bSearchable,
                bSortable = x.bSortable,
                mData = x.mData,
                title = x.title,
                sClass = (categoryRange.Contains(x.aTargets[0])) ? "apply-border" : string.Empty
            });
            result.HTMLTable = htmlTable.ToString();
            return result;
        }

        public QAModuleReportDTO GetQualityModuleReport1Data(DateTime? fromDate, DateTime? toDate, string modelFamily, string severity, bool exporting = false)
        {
            var result = new QAModuleReportDTO();
            var reportDataTable = new System.Data.DataTable("reportTable");

            //perpare my result here
            var dataSet = _storedProcedureRepository.GetQualityModuleReport1Detail(fromDate, toDate, modelFamily, severity, exporting);

            reportDataTable = dataSet.Tables[0];

            var json = JsonConvert.SerializeObject(reportDataTable.ToDynamicList(), Formatting.Indented);
            result.TableData = json.Replace("\r\n", "");
            return result;
        }

        public DataTable GetQualityModuleReport1DataTable(DateTime? fromDate, DateTime? toDate, string modelFamily, string severity, bool exporting = false)
        {
            var data = _storedProcedureRepository.GetQualityModuleReport1Detail(fromDate, toDate, modelFamily, severity, exporting);
            return data.Tables[0];
        }

        private List<DataTableColumn> GetReport1ColumnName()
        {
            var result = _storedProcedureRepository.GetSchemaForQualityReport1();

            return result.Select((x, index) => new DataTableColumn
            {
                mData = x.ColumnName.ChangeToCamelCase().RemoveAllSpecialCharacters(),//x.Caption.FirstCharToUpper(),
                aTargets = new int[] { index + 1 },
                title = x.Caption.ToCapitizeString()
            }).ToList();
        }
        #endregion

        #region report 5
        public QAModuleReportDTO GetQualityModuleReport5Data(DateTime? fromDate, DateTime? toDate, string modelFamily, string severity, bool exporting = false)
        {
            var result = new QAModuleReportDTO();
            var reportDataTable = new System.Data.DataTable("reportTable");

            //perpare my result here
            var dataSet = _storedProcedureRepository.GetQualityModuleReport5Detail(fromDate, toDate, modelFamily, severity, exporting);

            reportDataTable = dataSet.Tables[0];

            var json = JsonConvert.SerializeObject(reportDataTable.ToDynamicList(), Formatting.Indented);
            result.TableData = json.Replace("\r\n", "");
            return result;
        }

        private List<DataTableColumn> GetReport5ColumnName()
        {
            var result = _storedProcedureRepository.GetSchemaForQualityReport5();

            return result.Select((x, index) => new DataTableColumn
            {
                mData = x.ColumnName.ChangeToCamelCase().RemoveAllSpecialCharacters(),//x.Caption.FirstCharToUpper(),
                aTargets = new int[] { index + 1 },
                title = x.Caption.ToCapitizeString()
            }).ToList();
        }

        public QAModuleReportDTO GetInitQualityModuleReport5()
        {
            int categoryCount = _qAQuestionCategoryRepository.TableAsNoTracking.Count(x => x.IsActive);
            var categoryRange = (new int[] { 2, categoryCount + 2 }).ToList();

            var result = new QAModuleReportDTO();
            var reportColumns = GetReport5ColumnName();
            reportColumns.Reverse();
            reportColumns.Add(new DataTableColumn
            {
                mData = null,
                aTargets = new int[] { 0 },
                bSearchable = false,
                bSortable = false,
                title = "S.N."
            });


            reportColumns.Reverse();
            var htmlTable = new StringBuilder();
            var borderClass = "";
            foreach (var column in reportColumns)
            {
                borderClass = (categoryRange.Contains(column.aTargets[0])) ? "apply-border" : string.Empty;
                htmlTable.Append($"<th class='{borderClass}'>{column.mData}</th>");
            }
            result.DataTableColumns = reportColumns.Select(x => new DataTableColumn
            {
                aTargets = x.aTargets,
                bSearchable = x.bSearchable,
                bSortable = x.bSortable,
                mData = x.mData,
                title = x.title,
                sClass = (categoryRange.Contains(x.aTargets[0])) ? "apply-border" : string.Empty
            });
            result.HTMLTable = htmlTable.ToString();
            return result;
        }

        public DataTable GetQualityModuleReport5DataTable(DateTime? fromDate, DateTime? toDate, string modelFamily, string severity, bool exporting = false)
        {
            var data = _storedProcedureRepository.GetQualityModuleReport5Detail(fromDate, toDate, modelFamily, severity, exporting);
            return data.Tables[0];
        }

        #endregion

        #region Report 2 & 3

        public QAModuleReportDTO GetInitQualityModuleReport2And3(string modelFamily, string categories, string severity, string qualitymodel, DateTime? fromDate, DateTime? toDate, string adjRootCause)
        {
            var result = new QAModuleReportDTO();
            //this return default list order
            //  var reportColumns = GetReport2And3ColumnName(modelFamily, categories, severity, qualitymodel);

            //if record found as per requested, reorder as highest to lowest sum 
            var sortedDynamicColumns = this.GetReport2And3SortedColumns(fromDate, toDate, modelFamily, categories, adjRootCause, severity, qualitymodel);

            var htmlTable = new StringBuilder();
            foreach (var column in sortedDynamicColumns)
            {
                htmlTable.Append("<th>" + column.mData + "</th>");
            }
            result.DataTableColumns = sortedDynamicColumns;
            result.HTMLTable = htmlTable.ToString();
            return result;
        }

        private List<DataTableColumn> GetReport2And3SortedColumns(DateTime? fromDate, DateTime? toDate, string truckmodelfamily, string categories, string adjRootCause, string severity, string qualitymodel)
        {
            var data = _storedProcedureRepository.GetQualityModuleReport2And3Detail(fromDate, toDate, truckmodelfamily, categories, adjRootCause, severity, qualitymodel, exporting: false);

            var reportDataTable = data.Tables[0];

            var qualityModuleReport2and3DTOs = this.GetQualityModuleReport2and3DTOList(reportDataTable);

            var sortedDataTableColumnLits = qualityModuleReport2and3DTOs.Select((qualityModuleReport2and3DTO, index) => new DataTableColumn
            {
                mData = qualityModuleReport2and3DTO.ColumnNameInID.ChangeToCamelCase(),//.RemoveAllSpecialCharacters(),
                aTargets = new int[] { index + 1 },
                title = qualityModuleReport2and3DTO.ColumnName
            }).ToList();

            // add s.n s
            sortedDataTableColumnLits.Reverse();
            sortedDataTableColumnLits.Add(new DataTableColumn
            {
                mData = null,
                aTargets = new int[] { 0 },
                bSearchable = false,
                bSortable = false,
                title = "S.N."
            });
            sortedDataTableColumnLits.Reverse();

            return sortedDataTableColumnLits;


        }

        public QAModuleReportDTO GetQualityModuleReport2And3Data(DateTime? fromDate, DateTime? toDate, string modelFamily, string categories, string adjRootCause, string severity, string qualitymodel, bool exporting = false)
        {
            var result = new QAModuleReportDTO();
            var reportDataTable = new System.Data.DataTable("reportTable");

            DataTable sortedReportTable = new DataTable();
            //perpare my result here
            var dataSet = _storedProcedureRepository.GetQualityModuleReport2And3Detail(fromDate, toDate, modelFamily, categories, adjRootCause, severity, qualitymodel, exporting);
            try
            {
                reportDataTable = dataSet.Tables[0];

                //Request for offline/final closedate and qaperson
                var qualityModuleReport2and3DTOs = this.GetQualityModuleReport2and3DTOList(reportDataTable);

                var projectNumbers = qualityModuleReport2and3DTOs[0].ColumnStringValues;
                if (projectNumbers.Any())
                {
                    for (int i = 0; i < projectNumbers.Count; i++)
                    {

                        var colseDateAndQAPersons = GetProjectColseDateAndQAPerson(projectNumbers[i], fromDate, toDate);

                        var offlineCloseDateAndQAPerson = colseDateAndQAPersons.FirstOrDefault(x => x.QualityModuleName.Equals("Quality Module1"));

                        if (offlineCloseDateAndQAPerson != null)
                        {
                            var offlineCloseDate = offlineCloseDateAndQAPerson.ProjectCloseDate?.ToString("mm/dd/yyyy") ?? "";
                            qualityModuleReport2and3DTOs[2].ColumnStringValues[i] = offlineCloseDate;

                            var offlineQAPerson = offlineCloseDateAndQAPerson?.QAPersonName ?? "";
                            qualityModuleReport2and3DTOs[3].ColumnStringValues[i] = offlineQAPerson;
                        }

                        var finalCloseDateAndQAPerson = colseDateAndQAPersons.FirstOrDefault(x => x.QualityModuleName.Equals("Quality Module2"));

                        if (finalCloseDateAndQAPerson != null)
                        {
                            var finalCloseDate = finalCloseDateAndQAPerson.ProjectCloseDate?.ToString("mm/dd/yyyy") ?? "";
                            qualityModuleReport2and3DTOs[4].ColumnStringValues[i] = finalCloseDate;

                            var finalQAPerson = offlineCloseDateAndQAPerson?.QAPersonName ?? "";
                            qualityModuleReport2and3DTOs[5].ColumnStringValues[i] = finalQAPerson;
                        }


                    }

                    for (int i = 0; i < reportDataTable.Rows.Count; i++)
                    {
                        var row = reportDataTable.Rows[i];
                        row["OfflineClosedDate"] = qualityModuleReport2and3DTOs[2].ColumnStringValues[i];
                        row[3] = qualityModuleReport2and3DTOs[3].ColumnStringValues[i];
                        row[4] = qualityModuleReport2and3DTOs[4].ColumnStringValues[i];
                        row[5] = qualityModuleReport2and3DTOs[5].ColumnStringValues[i];

                    }
                }               
               
               
            }
            catch (Exception)
            {
            }



            var json = JsonConvert.SerializeObject(reportDataTable.ToDynamicList(), Formatting.Indented);
            result.TableData = json.Replace("\r\n", "");
            return result;
        }

        private List<QualityModuleReport2and3ClosedateQAModelDTO> GetProjectColseDateAndQAPerson(string projectNumber, DateTime? fromdate, DateTime? todate)
        {
            var projectColseDateAndQAPersons = _projectSheetQualityModuleDetailRepository.TableAsNoTracking
                .Where(x => x.ProjectSheetQualityModule.ProjectSheet.ProjectNumber.Equals(projectNumber)
                && x.ProjectSheetQualityModule.FinalApprovalDoneBy != null
                && (x.ProjectSheetQualityModule.FinalApprovalDoneDateTime >= fromdate && x.ProjectSheetQualityModule.FinalApprovalDoneDateTime <= todate)
                )
                .Select(x => new QualityModuleReport2and3ClosedateQAModelDTO
                {
                    QAPersonName = x.QualityInspector.UserName,
                    ProjectCloseDate = x.ProjectSheetQualityModule.ProjectSheet.ProjectCloseDate,
                    QualityModuleName = x.ProjectSheetQualityModule.QualityModule.Name,
                }).Distinct().ToList();

            return projectColseDateAndQAPersons;
        }

        public Tuple<DataTable, List<QualityModuleReport2and3DTO>> GetQualityModuleReport2And3DataTableAndSortedList(DateTime? fromDate, DateTime? toDate, string modelFamily, string categories, string adjRootCause, string severity, string qualitymodel, bool exporting = false)
        {
            var data = _storedProcedureRepository.GetQualityModuleReport2And3Detail(fromDate, toDate, modelFamily, categories, adjRootCause, severity, qualitymodel, exporting);

            var reportDataTable = data.Tables[0];

            var qualityModuleReport2and3DTOs = this.GetQualityModuleReport2and3DTOList(reportDataTable);

            var dynamicColumnsResorted = qualityModuleReport2and3DTOs.Where(x => x.IsDynamicColumn).ToList();
            reportDataTable.ToSortHighestToLowestColumnList(dynamicColumnsResorted);



            return Tuple.Create(reportDataTable, qualityModuleReport2and3DTOs);
        }


        private List<QualityModuleReport2and3DTO> GetQualityModuleReport2and3DTOList(DataTable dt)
        {
            var nonDyanmicColumnNameForDisplay_Dictionary = new Dictionary<string, string>();
            nonDyanmicColumnNameForDisplay_Dictionary.Add("Project", "Project");
            nonDyanmicColumnNameForDisplay_Dictionary.Add("SerialNumber", "Serial Number");
            nonDyanmicColumnNameForDisplay_Dictionary.Add("OfflineClosedDate", "Offline Closed Date");
            nonDyanmicColumnNameForDisplay_Dictionary.Add("OfflineQAPerson", "Offline QA Person");
            nonDyanmicColumnNameForDisplay_Dictionary.Add("FinalClosedDate", "Final Closed Date");
            nonDyanmicColumnNameForDisplay_Dictionary.Add("FinalQAPerson", "Final QA Person");

            //define Total Column List in dictionary list

            var qualityModuleReport2and3DTOs = new List<QualityModuleReport2and3DTO>();

            var totalColumnsList_SP = dt.Columns.Cast<DataColumn>().ToList();
            foreach (var column_SP in totalColumnsList_SP)
            {
                // this is non-dynamic columns
                if (column_SP.Ordinal < 6)
                {
                    qualityModuleReport2and3DTOs.Add(new QualityModuleReport2and3DTO
                    {
                        IsDynamicColumn = false,
                        ColumnName = nonDyanmicColumnNameForDisplay_Dictionary[column_SP.ColumnName],
                        //ColumnName = column_SP.ColumnName,
                        ColumnNameInID = column_SP.ColumnName,
                        ColumnValueType = ColumnValueTypeEnum.String,
                        DefaultOrdinalIndex = column_SP.Ordinal,
                    });
                }
                else
                {
                    qualityModuleReport2and3DTOs.Add(new QualityModuleReport2and3DTO
                    {
                        IsDynamicColumn = true,
                        ColumnName = column_SP.ColumnName,
                        ColumnNameInID = column_SP.ColumnName,
                        ColumnValueType = ColumnValueTypeEnum.Interger,
                        DefaultOrdinalIndex = column_SP.Ordinal,

                    });
                }

            }


            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    foreach (DataColumn dtColumn in dt.Columns)
                    {
                        // to insert values from each rows

                        var objectData = row[dtColumn];
                        var stringValue = Convert.ToString(objectData);
                        var foundColumn = qualityModuleReport2and3DTOs.First(x => x.ColumnNameInID.Equals(dtColumn.ColumnName));

                        if (dtColumn.Ordinal < 6)
                        {
                            foundColumn.ColumnStringValues.Add(stringValue);
                        }
                        else
                        {
                            int numericValue = 0;
                            bool isNumeric = int.TryParse(stringValue, out numericValue);

                            foundColumn.ColumnIntergerValues.Add(numericValue);
                        }
                    }
                }

                // Calculate footer for each column and set 
                foreach (var item in qualityModuleReport2and3DTOs)
                {
                    if (item.IsDynamicColumn)
                    {
                        var footerValue = item.ColumnIntergerValues.Sum();
                        item.FooterValueInt = footerValue;
                        item.FooterValueString = footerValue.ToString();
                    }
                    else
                    {
                        if (item.DefaultOrdinalIndex == 0)
                        {
                            var footerValue = item.ColumnStringValues.Count();
                            item.FooterValueInt = footerValue;
                            item.FooterValueString = footerValue.ToString();
                        }

                    }
                }


                // recalulate  OrdinalIndex
                var non_DynamicCoulmnsList = qualityModuleReport2and3DTOs.Where(x => x.IsDynamicColumn == false).ToList();
                var dynamicCoulmnsList = qualityModuleReport2and3DTOs.Where(x => x.IsDynamicColumn).OrderByDescending(x => x.FooterValueInt).ToList();
                //combine both non-dynamic and resorted dynamic column
                var reSortedColumns = non_DynamicCoulmnsList.Union(dynamicCoulmnsList).ToList();

                //reorder ordinal index
                for (int i = 0; i < reSortedColumns.Count; i++)
                {
                    reSortedColumns[i].NewOrderedOrdinalIndex = (i + 1);
                }

                qualityModuleReport2and3DTOs = reSortedColumns;
            }


            var questionLookup = new List<Guid>();
            var dynamicColumnsList = qualityModuleReport2and3DTOs.Where(x => x.IsDynamicColumn).ToList();
            if (dynamicColumnsList.Count > 0)
            {
                foreach (var item in dynamicColumnsList)
                {
                    var questionIdStr = item.ColumnNameInID;
                    questionLookup.Add(Guid.Parse(questionIdStr.Replace("_", "-")));
                }
                var questions = this.GetTruckFamilyQualityModuleQuestions(questionLookup);

                foreach (var item in dynamicColumnsList)
                {
                    var questionIdStr = item.ColumnNameInID;
                    item.ColumnName = questions.Where(c => c.Id == Guid.Parse(questionIdStr.Replace("_", "-"))).First().Question;
                }
            }





            return qualityModuleReport2and3DTOs;
        }



        #endregion

        #region Report 4
        public QAModuleReportDTO GetInitQualityModuleReport4(string questions)
        {
            var result = new QAModuleReportDTO();
            var reportColumns = GetReport4ColumnName(questions);
            reportColumns.Reverse();
            reportColumns.Add(new DataTableColumn
            {
                mData = null,
                aTargets = new int[] { 0 },
                bSearchable = false,
                bSortable = false,
                title = "S.N."
            });
            reportColumns.Reverse();
            var htmlTable = new StringBuilder();
            foreach (var column in reportColumns)
            {
                htmlTable.Append("<th>" + column.mData + "</th>");
            }
            result.DataTableColumns = reportColumns;
            result.HTMLTable = htmlTable.ToString();
            return result;
        }

        public QAModuleReportDTO GetQualityModuleReport4Data(DateTime? fromDate, DateTime? toDate, string modelFamily, string qualityModuleIds, string questions, bool exporting = false)
        {
            var result = new QAModuleReportDTO();
            var reportDataTable = new System.Data.DataTable("reportTable");

            //perpare my result here
            var dataSet = _storedProcedureRepository.GetQualityModuleReport4Detail(fromDate, toDate, modelFamily, qualityModuleIds, questions, exporting);
            try
            {
                reportDataTable = dataSet.Tables[0];
            }
            catch (Exception)
            {

            }

            var json = JsonConvert.SerializeObject(reportDataTable.ToDynamicList(), Formatting.Indented);
            result.TableData = json.Replace("\r\n", "");
            return result;
        }

        public DataTable GetQualityModuleReport4DataTable(DateTime? fromDate, DateTime? toDate, string modelFamily, string qualityModuleIds, string questions, bool exporting = false)
        {
            var data = _storedProcedureRepository.GetQualityModuleReport4Detail(fromDate, toDate, modelFamily, qualityModuleIds, questions, exporting);
            return data.Tables[0];
        }

        private List<DataTableColumn> GetReport4ColumnName(string questions)
        {
            var result = _storedProcedureRepository.GetSchemaForQualityReport4(questions);

            return result.Select((x, index) => new DataTableColumn
            {
                mData = x.ColumnName.ChangeToCamelCase().RemoveAllSpecialCharacters(),//x.Caption.FirstCharToUpper(),
                aTargets = new int[] { index + 1 },
                title = x.Caption.ToCapitizeString()
            }).ToList();
        }

        public List<TruckFamilyQualityModuleQuestion> GetTruckFamilyQualityModuleQuestions(List<Guid> QuestionIds)
        {
            return this._truckFamilyQuestionManagementRepository.TableAsNoTracking.Where(c => QuestionIds.Contains(c.Id)).ToList();
        }

        #endregion

        #region  report7

        //public QAModuleReportDTO GetInitQualityModuleReport7()
        //{
        //    //int categoryCount = _qAQuestionCategoryRepository.TableAsNoTracking.Count(x => x.IsActive);
        //    //var categoryRange = (new int[] { 7, categoryCount + 7 }).ToList();

        //    var result = new QAModuleReportDTO();
        //    var reportColumns = new List<DataTableColumn>();

        //    var columnNamesArr = new List<string> { "S.N.", "Project", "Serial Number", "Closed Date", "Truck Family", "QA Person"
        //        //, "Comments from Question"
        //    };

        //    for (int i = 0; i < columnNamesArr.Count; i++)
        //    {
        //        if (i == 0)
        //        {
        //            reportColumns.Add(new DataTableColumn
        //            {
        //                mData = null,
        //                aTargets = new int[] { 0 },
        //                bSearchable = false,
        //                bSortable = false,
        //                title = "S.N."
        //            });
        //        }
        //        else
        //        {
        //            reportColumns.Add(new DataTableColumn
        //            {
        //                mData = columnNamesArr[i].ChangeToCamelCase().RemoveAllSpecialCharacters(),
        //                aTargets = new int[] { i },
        //                title = columnNamesArr[i]
        //            });
        //        }
        //    }

        //    var htmlTable = new StringBuilder();
        //    var borderClass = "";
        //    foreach (var column in reportColumns)
        //    {
        //        // borderClass = (categoryRange.Contains(column.aTargets[0])) ? "apply-border" : string.Empty;
        //        htmlTable.Append($"<th>{column.title}</th>");
        //    }
        //    result.DataTableColumns = reportColumns.Select(x => new DataTableColumn
        //    {
        //        aTargets = x.aTargets,
        //        bSearchable = x.bSearchable,
        //        bSortable = x.bSortable,
        //        mData = x.mData,
        //        title = x.title,
        //        //sClass = (categoryRange.Contains(x.aTargets[0])) ? "apply-border" : string.Empty
        //    });
        //    result.HTMLTable = htmlTable.ToString();
        //    return result;
        //}

        public QAModuleReportDTO GetQualityModuleReport7Data(DateTime? fromDate, DateTime? toDate,
            string questionIds, bool exporting = false)
        {
            var result = new QAModuleReportDTO();
            var reportDataTable = new System.Data.DataTable("reportTable");

            //perpare my result here
            var dataSet = _storedProcedureRepository.GetQualityModuleReport7QueryData(fromDate, toDate, questionIds, exporting);

            reportDataTable = dataSet.Tables[0];

            var reportDynamicList = new List<dynamic>();
            for (int i = 0; i < reportDataTable.Rows.Count; i++)
            {
                var row = reportDataTable.Rows[i];

                dynamic dyn = new ExpandoObject();
                reportDynamicList.Add(dyn);

                foreach (DataColumn column in reportDataTable.Columns)
                {
                    if (column.Ordinal <= 4)
                    {
                        var dic = (IDictionary<string, object>)dyn;
                        dic[column.ColumnName] = row[column];
                    }

                }
            }


            var json = JsonConvert.SerializeObject(reportDynamicList, Formatting.Indented);
            result.TableData = json.Replace("\r\n", "");
            return result;
        }

        public DataTable GetQualityModuleReport7ExportExcelData(DateTime? fromDate, DateTime? toDate, string questionIds, bool exporting = false)
        {
            var data = _storedProcedureRepository.GetQualityModuleReport7QueryData(fromDate, toDate, questionIds, true);
            return data.Tables[0];
        }

        //private List<DataTableColumn> GetReport7ColumnName()
        //{
        //    var result = _storedProcedureRepository.GetSchemaForQualityReport7();

        //    return result.Select((x, index) => new DataTableColumn
        //    {
        //        mData = x.ColumnName.ChangeToCamelCase().RemoveAllSpecialCharacters(),//x.Caption.FirstCharToUpper(),
        //        aTargets = new int[] { index + 1 },
        //        title = x.Caption.ToCapitizeString()
        //    }).ToList();
        //}
        #endregion 

    }

    public static class DataTableExtensions
    {
        public static void SetColumnsOrder(this DataTable table, params String[] columnNames)
        {
            int columnIndex = 0;
            foreach (var columnName in columnNames)
            {
                var data = table.Columns[columnName];

                table.Columns[columnName].SetOrdinal(columnIndex);
                columnIndex++;
            }
        }

        public static Dictionary<string, int> GetColumnValues(this DataTable table, params String[] columnNames)
        {
            var result = new Dictionary<string, int>();

            foreach (var columnName in columnNames)
            {
                string[] columnValue = table.AsEnumerable().Select(s => s.Field<string>(columnName)).ToArray<string>();
            }

            return result;
        }

        public static void ToSortHighestToLowestColumnList(this DataTable dt, List<QualityModuleReport2and3DTO> newSortedList)
        {

            int columnIndex = 4;
            foreach (var columnSorted in newSortedList)
            {
                var data = dt.Columns[columnSorted.ColumnNameInID];

                dt.Columns[columnSorted.ColumnNameInID].SetOrdinal(columnIndex);
                columnIndex++;
            }
        }


    }

}
