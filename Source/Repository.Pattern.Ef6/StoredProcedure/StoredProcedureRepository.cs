using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Pattern.DataContext;
using Repository.Pattern.Repositories;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Pattern.Ef6.Repositories
{
    public class StoredProcedureRepository : IStoredProcedureRepository
    {
        private readonly IDataContextAsync _context;
        public StoredProcedureRepository(IDataContextAsync context)
        {
            this._context = context;
        }
        public List<UserProfileDTO> GetUserProfile(Guid UserId)
        {
            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandText = "GetUserProfile";
            cmd.CommandTimeout = 300;

            var parameters = new List<SqlParameter>();

            parameters.Add(new SqlParameter()
            {
                ParameterName = "UserId",
                Value = UserId
            });

            cmd.Parameters.AddRange(parameters.ToArray());

            dbContext.Database.Connection.Open();
            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<UserProfileDTO>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }

        }

        public List<UserManagementDTO> UserManagement_ListOfUsers()
        {

            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandText = "UserManagement_ListOfUsers";
            cmd.CommandTimeout = 300;

            var parameters = new List<SqlParameter>();

            DataTable _dtDealerCode = new DataTable() { Columns = { "StringValue" } };

            //parameters.Add(new SqlParameter()
            //{
            //    ParameterName = "userId",
            //    Value = userId
            //});

            cmd.Parameters.AddRange(parameters.ToArray());

            dbContext.Database.Connection.Open();
            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<UserManagementDTO>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }

        public List<VariantOptionDTO> GetVariantOptionByProjectSheet(string projectSheetNumber)
        {

            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandText = "spGetVariantOptionByProjectSheet";
            cmd.CommandTimeout = 300;

            var parameters = new List<SqlParameter>();

            DataTable _dtDealerCode = new DataTable() { Columns = { "StringValue" } };

            parameters.Add(new SqlParameter()
            {
                ParameterName = "projectSheetNumber",
                Value = projectSheetNumber
            });

            cmd.Parameters.AddRange(parameters.ToArray());

            dbContext.Database.Connection.Open();
            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<VariantOptionDTO>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }

        public List<CBOMDTO> GetCBOMByProjectSheet(string projectSheetNumber)
        {

            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandText = "spGetCBOMByProjectSheet";
            cmd.CommandTimeout = 300;

            var parameters = new List<SqlParameter>();

            DataTable _dtDealerCode = new DataTable() { Columns = { "StringValue" } };

            parameters.Add(new SqlParameter()
            {
                ParameterName = "projectSheetNumber",
                Value = projectSheetNumber
            });

            cmd.Parameters.AddRange(parameters.ToArray());

            dbContext.Database.Connection.Open();
            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<CBOMDTO>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }

        public List<PickListDTO> GetPickListByProjectSheet(string projectSheetNumber)
        {

            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandText = "spGetPickListByProjectSheet";
            cmd.CommandTimeout = 300;

            var parameters = new List<SqlParameter>();

            DataTable _dtDealerCode = new DataTable() { Columns = { "StringValue" } };

            parameters.Add(new SqlParameter()
            {
                ParameterName = "projectSheetNumber",
                Value = projectSheetNumber
            });

            cmd.Parameters.AddRange(parameters.ToArray());

            dbContext.Database.Connection.Open();
            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<PickListDTO>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }

        public List<ProjectImported> GetProjectFromBAAN(List<string> projectNumberList, out int totalCount, int rowStart, int rowEnd, DateTime? fromDate, DateTime? toDate)
        {
            totalCount = 0;
            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandText = "Sp_GetProjectFromBAAN";
            cmd.CommandTimeout = 300;

            var parameters = new List<SqlParameter>();

            DataTable _projectNumberList = new DataTable() { Columns = { "StringValue" } };

            if (projectNumberList != null && projectNumberList.Count > 0)
            {
                projectNumberList.ForEach(value => _projectNumberList.Rows.Add(value));
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "projectNumberList",
                    Value = _projectNumberList
                });
            }

            parameters.Add(new SqlParameter()
            {
                ParameterName = "fromDate",
                Value = fromDate
            });
            parameters.Add(new SqlParameter()
            {
                ParameterName = "toDate",
                Value = toDate
            });
            parameters.Add(new SqlParameter()
            {
                ParameterName = "rowStart",
                Value = rowStart
            });
            parameters.Add(new SqlParameter()
            {
                ParameterName = "rowEnd",
                Value = rowEnd
            });
            var totalCountParameter = new SqlParameter()
            {
                ParameterName = "totalCount",
                Value = totalCount,
                Direction = ParameterDirection.Output
            };
            parameters.Add(totalCountParameter);
            cmd.Parameters.AddRange(parameters.ToArray());
            dbContext.Database.Connection.Open();
            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<ProjectImported>(reader).ToList();
                dbContext.Database.Connection.Close();
                totalCount = Convert.ToInt32(totalCountParameter.Value);
                return result;
            }
        }

        public List<MISImportDTO> ImportProjectFromBAAN(List<string> projectNumberList)
        {
            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandText = "Sp_ImportProjectFromBAAN";
            cmd.CommandTimeout = 300;

            var parameters = new List<SqlParameter>();

            DataTable _projectNumberList = new DataTable() { Columns = { "StringValue" } };

            if (projectNumberList != null && projectNumberList.Count > 0)
            {
                projectNumberList.ForEach(value => _projectNumberList.Rows.Add(value));
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "projectNumberList",
                    Value = _projectNumberList
                });
            }

            cmd.Parameters.AddRange(parameters.ToArray());
            dbContext.Database.Connection.Open();
            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<MISImportDTO>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }
        public ProjectImported GetProjectByProjectNumberFromBAAN(string projectNumber)
        {

            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandText = "Sp_GetProjectByProjectNumberFROMBAAN";
            cmd.CommandTimeout = 300;

            var parameters = new List<SqlParameter>();
            parameters.Add(new SqlParameter()
            {
                ParameterName = "projectNumber",
                Value = projectNumber
            });

            cmd.Parameters.AddRange(parameters.ToArray());
            dbContext.Database.Connection.Open();
            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<ProjectImported>(reader).FirstOrDefault();
                dbContext.Database.Connection.Close();
                return result;
            }
        }

        public List<ProjectGoals> GetProjectSetAndOfflineGoals()
        {
            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandText = "Sp_GetPlannedSetAndOfflineDate";
            cmd.CommandTimeout = 300;

            dbContext.Database.Connection.Open();
            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<ProjectGoals>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }


        public List<AndOnReportDTO> GetReprtData(DateTime fromDate, DateTime toDate)
        {
            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandText = "AndOnReport";
            cmd.CommandTimeout = 300;

            var parameters = new List<SqlParameter>();

            parameters.Add(new SqlParameter()
            {
                ParameterName = "fromDate",
                Value = fromDate
            });
            parameters.Add(new SqlParameter()
            {
                ParameterName = "toDate",
                Value = toDate
            });
            cmd.Parameters.AddRange(parameters.ToArray());
            dbContext.Database.Connection.Open();
            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<AndOnReportDTO>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }

        public int DeleteMISImportProjectNumber(string projectNumber)
        {
            var dbContext = this._context as DbContext;
            return dbContext.Database.ExecuteSqlCommand("exec Sp_DeleteProjectNumberFromMISImport @ProjectNumber", new SqlParameter("ProjectNumber", projectNumber));
        }

        public List<ReportColumnsInfo> GetSchemaForQualityFail()
        {
            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandText = "GetSchemaForQualityFail";
            cmd.CommandTimeout = 300;
            dbContext.Database.Connection.Open();
            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<ReportColumnsInfo>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }

        public DataSet GetQualityModuleFailedReport(int skip, int maxResultCount, DateTime? fromDate, DateTime? toDate, string projectNumber, string serialNumber, string modelFamily, string questionSet, bool skipPagination = false)
        {
            DataSet ds = new DataSet();

            var connectionString = ConfigurationManager.ConnectionStrings["ApplicationContext"].ConnectionString;
            using (var con = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("ReportQualityModuleFailedReport", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var parameters = new List<SqlParameter>();
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "skip",
                    Value = skip
                });
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "take",
                    Value = maxResultCount
                });
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "fromDate",
                    Value = !fromDate.HasValue ? null : fromDate
                });
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "toDate",
                    Value = !toDate.HasValue ? null : toDate
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "serialNumber",
                    Value = string.IsNullOrEmpty(serialNumber) ? null : serialNumber
                });
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "projectNumber",
                    Value = string.IsNullOrEmpty(projectNumber) ? null : projectNumber
                });
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "modelFamily",
                    Value = string.IsNullOrEmpty(modelFamily) ? null : modelFamily
                });
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "qaQuestionSet",
                    Value = string.IsNullOrEmpty(questionSet) ? null : questionSet
                });

                if (skipPagination)
                {
                    parameters.Add(new SqlParameter()
                    {
                        ParameterName = "skipPagination",
                        Value = 1
                    });
                }

                cmd.Parameters.AddRange(parameters.ToArray());
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 300;
                try
                {
                    da.Fill(ds);
                }
                catch (Exception)
                {
                    return ds;
                }

            }

            return ds;

            //var dbContext = this._context as DbContext;
            //var cmd = dbContext.Database.Connection.CreateCommand();
            //cmd.CommandType = System.Data.CommandType.StoredProcedure;
            //cmd.CommandText = "ReportQualityModuleFailedReport";

            //var parameters = new List<SqlParameter>();

            //parameters.Add(new SqlParameter()
            //{
            //    ParameterName = "fromDate",
            //    Value = fromDate
            //});
            //parameters.Add(new SqlParameter()
            //{
            //    ParameterName = "toDate",
            //    Value = toDate
            //});
            //cmd.Parameters.AddRange(parameters.ToArray());
            //dbContext.Database.Connection.Open();
            //using (var reader = cmd.ExecuteReader())
            //{
            //    var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<dynamic>(reader).ToList();
            //    dbContext.Database.Connection.Close();
            //    return result;
            //}
        }

        public List<ReportColumnsInfo> GetSchemaForQualitySummary()
        {
            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandText = "GetSchemaForQualitySummary";
            cmd.CommandTimeout = 300;
            dbContext.Database.Connection.Open();
            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<ReportColumnsInfo>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }

        public DataTable GetQualityModuleSummaryReport(DateTime? fromDate, DateTime? toDate, string modelFamily)
        {
            DataTable table = new DataTable();

            var connectionString = ConfigurationManager.ConnectionStrings["ApplicationContext"].ConnectionString;
            using (var con = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("ReportQualityModuleSummaryReport", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var parameters = new List<SqlParameter>();
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "fromDate",
                    Value = !fromDate.HasValue ? null : fromDate
                });
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "toDate",
                    Value = !toDate.HasValue ? null : toDate
                });
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "modelFamily",
                    Value = string.IsNullOrEmpty(modelFamily) ? null : modelFamily
                });

                cmd.Parameters.AddRange(parameters.ToArray());
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 300;
                da.Fill(table);
            }

            return table;
        }

        public List<ReportColumnsInfo> GetSchemaForQualityReport1()
        {
            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandText = "GetSchemaForReport1";
            cmd.CommandTimeout = 300;
            dbContext.Database.Connection.Open();
            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<ReportColumnsInfo>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }

        public DataSet GetQualityModuleReport1Detail(DateTime? fromDate, DateTime? toDate, string modelFamily, string severity, bool exporting = false)
        {
            DataSet ds = new DataSet();

            var connectionString = ConfigurationManager.ConnectionStrings["ApplicationContext"].ConnectionString;
            using (var con = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("GetQualityModuleReport1Details", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var parameters = new List<SqlParameter>();

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "fromDate",
                    Value = !fromDate.HasValue ? null : fromDate
                });
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "toDate",
                    Value = !toDate.HasValue ? null : toDate
                });
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "modelFamily",
                    Value = string.IsNullOrEmpty(modelFamily) ? null : modelFamily
                });
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "severity",
                    Value = string.IsNullOrEmpty(severity) ? null : severity
                });

                if (exporting)
                {
                    parameters.Add(new SqlParameter()
                    {
                        ParameterName = "exporting",
                        Value = 1
                    });
                }

                cmd.Parameters.AddRange(parameters.ToArray());
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 300;
                try
                {
                    da.Fill(ds);
                }
                catch (Exception e)
                {
                    return ds;
                }
            }

            return ds;
        }

        public List<ReportColumnsInfo> GetSchemaForQualityReport5()
        {
            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandText = "GetSchemaForReport5";
            cmd.CommandTimeout = 300;
            dbContext.Database.Connection.Open();
            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<ReportColumnsInfo>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }

        public DataSet GetQualityModuleReport5Detail(DateTime? fromDate, DateTime? toDate, string modelFamily, string severity, bool exporting = false)
        {
            DataSet ds = new DataSet();

            var connectionString = ConfigurationManager.ConnectionStrings["ApplicationContext"].ConnectionString;
            using (var con = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("GetQualityModuleReport5Details", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var parameters = new List<SqlParameter>();

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "fromDate",
                    Value = !fromDate.HasValue ? null : fromDate
                });
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "toDate",
                    Value = !toDate.HasValue ? null : toDate
                });
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "modelFamily",
                    Value = string.IsNullOrEmpty(modelFamily) ? null : modelFamily
                });
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "severity",
                    Value = string.IsNullOrEmpty(severity) ? null : severity
                });

                if (exporting)
                {
                    parameters.Add(new SqlParameter()
                    {
                        ParameterName = "exporting",
                        Value = 1
                    });
                }

                cmd.Parameters.AddRange(parameters.ToArray());
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 300;
                try
                {
                    da.Fill(ds);
                }
                catch (Exception)
                {
                    return ds;
                }
            }
            return ds;
        }

        public async Task<List<QAFailedQuestionsReportDto>> GetQAFailedQuestionsReportDetails(DateTime? fromDate, DateTime? toDate, string truckCatIds, string severity)
        {
            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandText = "[SP_QAFailedQuestionsReport]";

            var parameters = new List<SqlParameter>();

            parameters.Add(new SqlParameter()
            {
                ParameterName = "@fromDate",
                SqlDbType = SqlDbType.DateTime,
                Value = (object)fromDate ?? DBNull.Value
            });
            parameters.Add(new SqlParameter()
            {
                ParameterName = "@toDate",
                SqlDbType = SqlDbType.DateTime,
                Value = (object)toDate ?? DBNull.Value
            });
            parameters.Add(new SqlParameter()
            {
                ParameterName = "@truckCatIds",
                SqlDbType = SqlDbType.NVarChar,
                Value = string.IsNullOrEmpty(truckCatIds) ? null : truckCatIds
            });
            parameters.Add(new SqlParameter()
            {
                ParameterName = "@severity",
                SqlDbType = SqlDbType.NVarChar,
                Value = string.IsNullOrEmpty(severity) ? null : severity
            });

            cmd.Parameters.AddRange(parameters.ToArray());

            dbContext.Database.Connection.Open();
            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<QAFailedQuestionsReportDto>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }


        public List<ReportColumnsInfo> GetSchemaForQualityReport2And3(string modelFamily, string categories, string severity, string qualitymodel)
        {
            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandText = "GetSchemaForReport2And3";
            cmd.CommandTimeout = 300;

            var parameters = new List<SqlParameter>();

            parameters.Add(new SqlParameter()
            {
                ParameterName = "modelFamily",
                Value = string.IsNullOrEmpty(modelFamily) ? null : modelFamily
            });
            parameters.Add(new SqlParameter()
            {
                ParameterName = "categories",
                Value = string.IsNullOrEmpty(categories) ? null : categories
            });
            parameters.Add(new SqlParameter()
            {
                ParameterName = "severity",
                Value = string.IsNullOrEmpty(severity) ? null : severity
            });

            parameters.Add(new SqlParameter()
            {
                ParameterName = "qualitymodel",
                Value = string.IsNullOrEmpty(qualitymodel) ? null : qualitymodel
            });

            cmd.Parameters.AddRange(parameters.ToArray());

            dbContext.Database.Connection.Open();
            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<ReportColumnsInfo>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }

        public DataSet GetQualityModuleReport2And3Detail(DateTime? fromDate, DateTime? toDate, string modelFamily, string categories, string adjRootCause, string severity, string qualitymodel, bool exporting = false)
        {
            DataSet ds = new DataSet();

            var connectionString = ConfigurationManager.ConnectionStrings["ApplicationContext"].ConnectionString;
            using (var con = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("GetQualityModuleReport2And3Details", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var parameters = new List<SqlParameter>();

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "fromDate",
                    Value = !fromDate.HasValue ? null : fromDate
                });
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "toDate",
                    Value = !toDate.HasValue ? null : toDate
                });
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "modelFamily",
                    Value = string.IsNullOrEmpty(modelFamily) ? null : modelFamily
                });
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "categories",
                    Value = string.IsNullOrEmpty(categories) ? null : categories
                });
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "adjRootCause",
                    Value = string.IsNullOrEmpty(adjRootCause) ? null : adjRootCause
                });
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "severity",
                    Value = string.IsNullOrEmpty(severity) ? null : severity
                });

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "qualitymodel",
                    Value = string.IsNullOrEmpty(qualitymodel) ? null : qualitymodel
                });

                if (exporting)
                {
                    parameters.Add(new SqlParameter()
                    {
                        ParameterName = "exporting",
                        Value = 1
                    });
                }

                cmd.Parameters.AddRange(parameters.ToArray());
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 300;
                try
                {
                    da.Fill(ds);
                }
                catch (Exception)
                {
                    return ds;
                }
            }

            return ds;
        }

        public List<ReportColumnsInfo> GetSchemaForQualityReport4(string questions)
        {
            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandText = "GetSchemaForReport4";
            cmd.CommandTimeout = 300;

            var parameters = new List<SqlParameter>();

            //parameters.Add(new SqlParameter()
            //{
            //    ParameterName = "modelFamily",
            //    Value = string.IsNullOrEmpty(modelFamily) ? null : modelFamily
            //});
            //parameters.Add(new SqlParameter()
            //{
            //    ParameterName = "qualityModuleIds",
            //    Value = string.IsNullOrEmpty(qualityModuleIds) ? null : qualityModuleIds
            //});

            parameters.Add(new SqlParameter()
            {
                ParameterName = "questions",
                Value = string.IsNullOrEmpty(questions) ? null : questions
            });

            cmd.Parameters.AddRange(parameters.ToArray());

            dbContext.Database.Connection.Open();
            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<ReportColumnsInfo>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }

        public DataSet GetQualityModuleReport4Detail(DateTime? fromDate, DateTime? toDate, string modelFamily, string qualityModuleIds, string questions, bool exporting = false)
        {
            DataSet ds = new DataSet();

            var connectionString = ConfigurationManager.ConnectionStrings["ApplicationContext"].ConnectionString;
            using (var con = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("GetQualityModuleReport4Details", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var parameters = new List<SqlParameter>();

                parameters.Add(new SqlParameter()
                {
                    ParameterName = "fromDate",
                    Value = !fromDate.HasValue ? null : fromDate
                });
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "toDate",
                    Value = !toDate.HasValue ? null : toDate
                });
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "modelFamily",
                    Value = string.IsNullOrEmpty(modelFamily) ? null : modelFamily
                });
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "qualityModuleIds",
                    Value = string.IsNullOrEmpty(qualityModuleIds) ? null : qualityModuleIds
                });
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "questions",
                    Value = string.IsNullOrEmpty(questions) ? null : questions
                });

                if (exporting)
                {
                    parameters.Add(new SqlParameter()
                    {
                        ParameterName = "exporting",
                        Value = 1
                    });
                }

                cmd.Parameters.AddRange(parameters.ToArray());
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 300;
                try
                {
                    da.Fill(ds);
                }
                catch (Exception)
                {
                    return ds;
                }
            }

            return ds;
        }

        public List<GetSubSchedulesDTO> QueueSubScheduleData()
        {
            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "SP_QueueSubSchedulesFromProjectSheet";

            dbContext.Database.Connection.Open();

            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<GetSubSchedulesDTO>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }

        public List<GetCTWTSchedulesDTO> QueueCTWTScheduleData()
        {
            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "SP_QueueCTWTSchedulesFromProjectSheet";

            dbContext.Database.Connection.Open();

            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<GetCTWTSchedulesDTO>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }

        public List<GetMaterialsDTO> QueueMaterialsData()
        {
            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "SP_QueueMaterialsFromProjectSheet";

            dbContext.Database.Connection.Open();

            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<GetMaterialsDTO>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }

        public List<ProcessSheetSubSchedulesDTO> GetSubSchedules()
        {
            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "SP_GetSubSchedules";

            if (dbContext.Database.Connection.State == ConnectionState.Closed)
            {
                dbContext.Database.Connection.Open();
            }

            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<ProcessSheetSubSchedulesDTO>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }

        public List<ProcessSheetCTWTSchedulesDTO> GetCTWTSchedules()
        {
            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "SP_GetCTWTSchedules";

            if (dbContext.Database.Connection.State == ConnectionState.Closed)
            {
                dbContext.Database.Connection.Open();
            }

            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<ProcessSheetCTWTSchedulesDTO>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }

        public List<ProcessSheetMaterialsDTO> GetMaterials()
        {
            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "SP_GetMaterials";

            if (dbContext.Database.Connection.State == ConnectionState.Closed)
            {
                dbContext.Database.Connection.Open();
            }

            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<ProcessSheetMaterialsDTO>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }

        public List<SubSchedulePickListItemDTO> GetWLD_PNT_PickList(string projectSheetNumber)
        {
            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "spGetWLD_PNT_PickListByProject";

            var parameter = new SqlParameter("@projectSheetNumber", projectSheetNumber);
            cmd.Parameters.Add(parameter);

            dbContext.Database.Connection.Open();

            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<SubSchedulePickListItemDTO>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }

        public List<SubSchedulePickListPrintDTO> GetSubSchedulesPickListPrintByProjectSheet(Guid projectSheetId)
        {
            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandText = "SP_GetSubSchedulesPickListPrintByProjectSheet";

            var parameters = new List<SqlParameter>();

            parameters.Add(new SqlParameter()
            {
                ParameterName = "projectSheetId",
                Value = projectSheetId
            });

            cmd.Parameters.AddRange(parameters.ToArray());

            dbContext.Database.Connection.Open();
            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<SubSchedulePickListPrintDTO>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }

        public List<CTWTSchedulePickListPrintDTO> GetCTWTSchedulesPickListPrintByProjectSheet(Guid projectSheetId)
        {
            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandText = "SP_GetCTWTSchedulesPickListPrintByProjectSheet";

            var parameters = new List<SqlParameter>();

            parameters.Add(new SqlParameter()
            {
                ParameterName = "projectSheetId",
                Value = projectSheetId
            });

            cmd.Parameters.AddRange(parameters.ToArray());

            dbContext.Database.Connection.Open();
            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<CTWTSchedulePickListPrintDTO>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }

        #region Report7

        public List<QualityModuleReport7DTO> GetQualityModuleReport7QueryData(DateTime? fromDate, DateTime? toDate, string questionIds, bool exporting = false)
        {
            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandText = "[GetQualityModuleReport7Details]";

            var parameters = new List<SqlParameter>();

            parameters.Add(new SqlParameter()
            {
                ParameterName = "fromDate",
                Value = !fromDate.HasValue ? null : fromDate
            });
            parameters.Add(new SqlParameter()
            {
                ParameterName = "toDate",
                Value = !toDate.HasValue ? null : toDate
            });
            parameters.Add(new SqlParameter()
            {
                ParameterName = "questionId",
                Value = string.IsNullOrEmpty(questionIds) ? null : questionIds
            });

            if (exporting)
            {
                parameters.Add(new SqlParameter()
                {
                    ParameterName = "exporting",
                    Value = 1
                });
            }

            cmd.Parameters.AddRange(parameters.ToArray());

            dbContext.Database.Connection.Open();
            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<QualityModuleReport7DTO>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }


        #endregion
    }
}
