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

namespace Service.Pattern.Service
{
    public class QualityModuleReportService : IQualityModuleReportService
    {
        //private IQualityModuleRepository _qualityModuleRepository;

        #region Initialization
        public QualityModuleReportService(
            //IQualityModuleRepository qualityModuleRepository
            )
        {
            //this._qualityModuleRepository = qualityModuleRepository;
        }

        #endregion

        public QAModuleReportDTO GetInitQualityModuleReport()
        {
            var result = new QAModuleReportDTO();
            var reportColumns = GetReportColumnName();
            reportColumns.Reverse();
            reportColumns.Add(new DataTableColumn {
                mData = null,
                aTargets = new int[] { 0 },
                bSearchable = false,
                bSortable = false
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

        public QAModuleReportDTO GetQualityModuleReportData(int skip, int maxResultCount, DateTime? fromDate, DateTime? toDate, string projectNUmber, string serialNumber, string modelFamily, string questionSet, List<DataTableColumn> columns)
        {
            var result = new QAModuleReportDTO();
            var reportColumns = GetReportColumnName(); // columns;
            var reportDataTable = new System.Data.DataTable("reportTable");
            reportDataTable.Columns.AddRange(reportColumns
                .Select(x => new System.Data.DataColumn
                {
                    ColumnName = x.mData,
                    DataType = typeof(string)
                }).ToArray());

            //perpare my result here
            DataRow dr = null;
            Random random = new Random();
            var itemCount = random.Next(10, 20);
            for (int i = 0; i < itemCount; i++)
            {
                dr = reportDataTable.NewRow();
                foreach (var item in reportColumns)
                {
                    dr[item.mData] = item.mData + "_" + random.Next(0, 100);
                }
                reportDataTable.Rows.Add(dr);
            }

            // datatable for map fields
            DataTable map = new DataTable();
            map.Columns.Add(new DataColumn("Target", typeof(string)));
            map.Columns.Add(new DataColumn("Source", typeof(string)));

            foreach (var item in reportColumns)
            {
                map.Rows.Add(new object[] { item.mData, item.mData });
            }
            //Dictionary object to get KeyValuePair<string, string>
            //this object will be used to "translate" one name of column into second
            Dictionary<string, string> col_map = map.AsEnumerable().ToDictionary(x => x.Field<string>("Source"), x => x.Field<string>("Target"));
            //delegate to change the names of columns
            Func<DataRow, Dictionary<string, string>, DataRow> mappedRow = delegate (DataRow row, Dictionary<string, string> mapp)
            {
                foreach (DataColumn c in row.Table.Columns)
                {
                    try
                    {
                        c.ColumnName = mapp[c.ColumnName];
                    }
                    catch (KeyNotFoundException ex)
                    {
                        //ignore error and continue for loop
                        continue;
                    }
                }
                return row;
            };

            var dt = new DataTable();
            dt = reportDataTable.Clone();
            foreach (var item in reportDataTable.AsEnumerable().Skip(skip).Take(maxResultCount))
            {
                dt.ImportRow(item);
            } 
            var r =    reportDataTable.AsEnumerable().Skip(skip).Take(maxResultCount); 
            var json =JsonConvert.SerializeObject(dt.ToDynamicList(), Formatting.Indented);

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

            result.TotalDataCount = itemCount;
            result.TableData =json.Replace("\r\n", ""); //JsonConvert.DeserializeObject<Activator.CreateInstance(typeof(DynamicClass(fields)))>(json) ;
            result.TotalDisplayRecord = dt.Rows.Count;
            return result;
        }

        public DataTable GetQualityModuleReportDataTable(int skip, int maxResultCount, DateTime? fromDate, DateTime? toDate, string projectNUmber, string serialNumber, string modelFamily, string questionSet, List<DataTableColumn> columns)
        { 
            var reportColumns = GetReportColumnName(); // columns;
            var reportDataTable = new System.Data.DataTable("reportTable");
            reportDataTable.Columns.AddRange(reportColumns
                .Select(x => new System.Data.DataColumn
                {
                    ColumnName = x.mData,
                    DataType = typeof(string)
                }).ToArray());

            //perpare my result here
            DataRow dr = null;
            for (int i = 0; i < 10; i++)
            {
                dr = reportDataTable.NewRow();
                foreach (var item in reportColumns)
                {
                    dr[item.mData] = item.mData + "_" + i;
                }
                reportDataTable.Rows.Add(dr);
            }
            return reportDataTable;
        }


        private List<DataTableColumn> GetReportColumnName()
        {
            Random random = new Random();
            var result = new List<string>();
            result.Add("Project");
            result.Add("SerialNumber");
            result.Add("TotalNumberActivequestionsforthemodel");
            result.Add("QAFinalApprovalDate");
            result.Add("WeeknumberofQAFinalApprovalDate");
            result.Add("QAInspectors");
            result.Add("RepairPersons");
            result.Add("ElapsedtimeQuestionset1");
            result.Add("ElapsedtimeQuestionset2");
            result.Add("ElapsedTimeQAstartToFinalApproval");

            var randomSeverity = random.Next(1, 6);
            for (int i = 0; i < randomSeverity; i++)
            {
                result.Add("Severity" + (i + 1));
            }

            var randomCategory = random.Next(1, 6);
            for (int i = 0; i < randomCategory; i++)
            {
                result.Add("Category" + (i + 1));
            }

            var randomAdjustment = random.Next(1, 6);
            for (int i = 0; i < randomAdjustment; i++)
            {
                result.Add("Adjustment" + (i + 1));
            }

            result.Add("QuestionRefNumberFailed");
            result.Add("FailedValue");
            result.Add("FailedComments");
            result.Add("AdjustmentComments");
            result.Add("AdjustmentRootCauseCode");
            return result.Select((x, index) => new DataTableColumn
            {
                mData = x,
                aTargets = new int[] { index + 1 }
            }).ToList();
        }
        //#region

        //public IQueryable<QualityModule> GetAll()
        //{
        //    return _qualityModuleRepository.TableAsNoTracking;
        //}
        //public QualityModule GetById(Guid Id)
        //{
        //    return this._qualityModuleRepository.Find(Id);
        //}

        //public QualityModule GetByName(string moduleName)
        //{
        //    return this._qualityModuleRepository
        //        .TableAsNoTracking
        //        .Where(x => x.Name.Equals(moduleName)).FirstOrDefault();
        //}
        //#endregion


    }

    public static class Extensions
    {
        public static List<dynamic> ToDynamicList(this DataTable dt)
        {
            var list = new List<dynamic>();
            foreach (DataRow row in dt.Rows)
            {
                dynamic dyn = new ExpandoObject();
                list.Add(dyn);
                foreach (DataColumn column in dt.Columns)
                {
                    var dic = (IDictionary<string, object>)dyn;
                    dic[column.ColumnName] = row[column];
                }
            }
            return list;
        }

        public static dynamic[] ToPivotArray<T, TColumn, TRow, TData>(
                                                    this IEnumerable<T> source,
                                                    Func<T, TColumn> columnSelector,
                                                    Expression<Func<T, TRow>> rowSelector,
                                                    Func<IEnumerable<T>, TData> dataSelector)
        {

            var arr = new List<object>();
            var cols = new List<string>();
            String rowName = ((MemberExpression)rowSelector.Body).Member.Name;
            var columns = source.Select(columnSelector).Distinct();

            cols = (new[] { rowName }).Concat(columns.Select(x => x.ToString())).ToList();


            var rows = source.GroupBy(rowSelector.Compile())
                             .Select(rowGroup => new
                             {
                                 Key = rowGroup.Key,
                                 Values = columns.GroupJoin(
                                     rowGroup,
                                     c => c,
                                     r => columnSelector(r),
                                     (c, columnGroup) => dataSelector(columnGroup))
                             }).ToArray();


            foreach (var row in rows)
            {
                var items = row.Values.Cast<object>().ToList();
                items.Insert(0, row.Key);
                var obj = GetAnonymousObject(cols, items);
                arr.Add(obj);
            }
            return arr.ToArray();
        }

        private static dynamic GetAnonymousObject(IEnumerable<string> columns, IEnumerable<object> values)
        {
            IDictionary<string, object> eo = new ExpandoObject() as IDictionary<string, object>;
            int i;
            for (i = 0; i < columns.Count(); i++)
            {
                eo.Add(columns.ElementAt<string>(i), values.ElementAt<object>(i));
            }
            return eo;
        }

        public static DataTable ToPivotTable<T, TColumn, TRow, TData>(
                                            this IEnumerable<T> source,
                                            Func<T, TColumn> columnSelector,
                                            Expression<Func<T, TRow>> rowSelector,
                                            Func<IEnumerable<T>, TData> dataSelector)
        {
            DataTable table = new DataTable();
            var rowName = ((MemberExpression)rowSelector.Body).Member.Name;
            table.Columns.Add(new DataColumn(rowName));
            var columns = source.Select(columnSelector).Distinct();

            foreach (var column in columns)
                table.Columns.Add(new DataColumn(column.ToString()));

            var rows = source.GroupBy(rowSelector.Compile())
                             .Select(rowGroup => new
                             {
                                 Key = rowGroup.Key,
                                 Values = columns.GroupJoin(
                                     rowGroup,
                                     c => c,
                                     r => columnSelector(r),
                                     (c, columnGroup) => dataSelector(columnGroup))
                             });

            foreach (var row in rows)
            {
                var dataRow = table.NewRow();
                var items = row.Values.Cast<object>().ToList();
                items.Insert(0, row.Key);
                dataRow.ItemArray = items.ToArray();
                table.Rows.Add(dataRow);
            }

            return table;
        }
    }

    public class DynamicClass : DynamicObject
    {
        private Dictionary<string, KeyValuePair<Type, object>> _fields;

        public DynamicClass(List<Field> fields)
        {
            _fields = new Dictionary<string, KeyValuePair<Type, object>>();
            fields.ForEach(x => _fields.Add(x.FieldName,
                new KeyValuePair<Type, object>(x.FieldType, null)));
        }

        public override bool TrySetMember(SetMemberBinder binder, object value)
        {
            if (_fields.ContainsKey(binder.Name))
            {
                var type = _fields[binder.Name].Key;
                if (value.GetType() == type)
                {
                    _fields[binder.Name] = new KeyValuePair<Type, object>(type, value);
                    return true;
                }
                else throw new Exception("Value " + value + " is not of type " + type.Name);
            }
            return false;
        }

        public override bool TryGetMember(GetMemberBinder binder, out object result)
        {
            result = _fields[binder.Name].Value;
            return true;
        }
    }
    public class Field
    {
        public Field(string name, Type type)
        {
            this.FieldName = name;
            this.FieldType = type;
        }

        public string FieldName;

        public Type FieldType;
    }
}
