using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.UI.CustomAttribute;
using ManufacturingInformationSystem.UI.Models;
using Newtonsoft.Json;
using Repository.Infrastructure.Extensions;
using Repository.Pattern.Infrastructure.Core;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ManufacturingInformationSystem.UI.Controllers
{
    [CustomAuthorize(Module = "QualityModuleReport")]
    public class QualityModuleReportController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IQualityModuleReportService _qualityModuleReportService;
        public readonly ITruckFamilyService _truckFamilyService;
        public readonly IQualityModuleService _qualityModuleService;
        private readonly IQAQuestionCategoryService _qAQuestionCategoryService;
        public readonly IAdjustmentRootCauseService _adjustmentRootCauseService;
        private readonly IQAQuestionSeverityService _qAQuestionSeverityService;
        private readonly ITruckFamilyQuestionManagementService _truckFamilyQuestionManagementService;

        public QualityModuleReportController(
            IAuthenticationHelper authenticationHelper,
            IQualityModuleReportService qualityModuleReportService,
            ITruckFamilyService truckFamilyService,
            IQAQuestionSeverityService qAQuestionSeverityService,
            IQAQuestionCategoryService qAQuestionCategoryService,
            IAdjustmentRootCauseService adjustmentRootCauseService,
            ITruckFamilyQuestionManagementService truckFamilyQuestionManagementService,
            IQualityModuleService qualityModuleService)
        {
            _authenticationHelper = authenticationHelper;
            _qualityModuleReportService = qualityModuleReportService;
            _truckFamilyService = truckFamilyService;
            _qAQuestionSeverityService = qAQuestionSeverityService;
            _qAQuestionCategoryService = qAQuestionCategoryService;
            _adjustmentRootCauseService = adjustmentRootCauseService;
            _truckFamilyQuestionManagementService = truckFamilyQuestionManagementService;
            _qualityModuleService = qualityModuleService;
        }


        // GET:  
        //[CustomAuthorize(Module = "QualityModuleReport")]
        [Route("QualityModuleReport/failedreport")]
        [Route("QualityModuleReport")]
        public ActionResult Index()
        {
            ViewBag.TruckFamiliesSelectList = new SelectList(this._truckFamilyService.GetTruckFamily().Select(c => new
            {
                Name = c
            }), "Name", "Name");

            ViewBag.QualityModel = new SelectList(this._qualityModuleService.GetAll().Select(c => new
            {
                Id = c.Id,
                Name = c.Caption
            }), "Id", "Name");
            return View("QualityModuleFailedReport");
        }

        #region Quality Module Failed Report
        [HttpGet]
        //[CustomAuthorize(Module = "QualityModuleReport")]
        public JsonResult InitQualityModelFailedReport()
        {
            var result = _qualityModuleReportService.GetInitQualityModuleFailedReport();
            return Json(new
            {
                config = result
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        //[CustomAuthorize(Module = "QualityModuleReport")]
        public JsonResult GetQualityModelFailedReport(jQueryDataTableParamModel param, DateTime? fromDate, DateTime? toDate, string projectNumber, string serialNumber, string truckmodelfamily, string qualitymodel)
        {
            var skip = Convert.ToInt32(Request["start"]);
            var maxResultCount = Convert.ToInt32(Request["length"]);
            var draw = Convert.ToInt32(Request["draw"]);

            var data = _qualityModuleReportService.GetQualityModuleFailedReportData(skip, maxResultCount, fromDate, toDate, projectNumber, serialNumber, truckmodelfamily, qualitymodel);

            return Json(new
            {
                sEcho = draw,
                //draw = draw,
                iTotalRecords = data.TotalDataCount,
                iTotalDisplayRecords = data.TotalDisplayRecord,
                aaData = data.TableData.ToString(), //;.Replace(' ', ' '), //!= null ? data.TableData.ToList() : new List<string>(),
            }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        //[CustomAuthorize(Module = "QualityModuleReport")]
        public ActionResult ExportQualityModelFailedReport(DateTime? fromDate, DateTime? toDate, string projectNumber, string serialNumber, string truckmodelfamily, string qualitymodel)
        {
            var skip = 0; //Convert.ToInt32(Request["start"]);
            var maxResultCount = 10; //Convert.ToInt32(Request["length"]);
            var data = _qualityModuleReportService.GetQualityModuleFailedReportDataTable(skip, maxResultCount, fromDate, toDate, projectNumber, serialNumber, truckmodelfamily, qualitymodel);

            var grid = new GridView();
            grid.DataSource = data;
            grid.DataBind();
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment; filename=Quality_Module_Fail_Report_" + DateTime.Now.Ticks + ".xls");
            Response.ContentType = "application/ms-excel";
            Response.Charset = "";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);

            grid.RenderControl(htw);

            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
            return View(); //add your view here
        }

        #endregion

        [Route("QualityModuleReport/summaryreport")]
        //[CustomAuthorize(Module = "QualityModuleReport")]
        public ActionResult SummaryReport()
        {
            ViewBag.TruckFamiliesSelectList = new SelectList(this._truckFamilyService.GetTruckFamily().Select(c => new
            {
                Name = c
            }), "Name", "Name");

            return View("QualityModuleSummaryReport");
        }

        #region Quality Module Summary Report

        [HttpGet]
        //[CustomAuthorize(Module = "QualityModuleReport")]
        public JsonResult InitQualityModelSummaryReport()
        {
            var result = _qualityModuleReportService.GetInitQualityModuleSummaryReport();
            return Json(new
            {
                config = result
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [CustomAuthorize(Module = "QualityModuleReport")]
        public JsonResult GetQualityModelSummaryReport(jQueryDataTableParamModel param, DateTime? fromDate, DateTime? toDate, string truckmodelfamily)
        {
            var draw = Convert.ToInt32(Request["draw"]);
            var data = _qualityModuleReportService.GetQualityModuleSummaryReportData(fromDate, toDate, truckmodelfamily);

            return Json(new
            {
                sEcho = draw,
                iTotalRecords = data.TotalDataCount,
                iTotalDisplayRecords = data.TotalDisplayRecord,
                aaData = data.TableData.ToString()  //;.Replace(' ', ' '), //!= null ? data.TableData.ToList() : new List<string>()  
            }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public ActionResult ExportQualityModelSummaryReport(DateTime? fromDate, DateTime? toDate, string truckmodelfamily)
        {
            var data = _qualityModuleReportService.GetQualityModuleSummaryReportDataTable(fromDate, toDate, truckmodelfamily);

            var grid = new GridView();
            grid.DataSource = data;
            grid.DataBind();
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment; filename=Quality_Module_Report_2_" + DateTime.Now.Ticks + ".xls");
            Response.ContentType = "application/ms-excel";
            Response.Charset = "";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);

            grid.RenderControl(htw);

            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
            return View(); //add your view here
        }


        #endregion

        [Route("QualityModuleReport/report1")]
        //[CustomAuthorize(Module = "QualityModuleReport")]
        public ActionResult Report1()
        {
            ViewBag.TruckFamiliesSelectList = new SelectList(this._truckFamilyService.GetTruckFamily().Select(c => new
            {
                Name = c
            }), "Name", "Name");

            ViewBag.QAQuestionSeveritySelectList = new SelectList(this._qAQuestionSeverityService.GetAllQAQuestionSeverity()
                .OrderBy(x => x.DisplayOrder)
                .Select(c => new
                {
                    Id = c.Id,
                    Name = c.Name
                }), "Id", "Name");

            return View("QualityModuleReport1");
        }

        #region Inspection summary report

        [HttpGet]
        //[CustomAuthorize(Module = "QualityModuleReport")]
        public JsonResult InitQualityModelReport1()
        {
            var result = _qualityModuleReportService.GetInitQualityModuleReport1();
            return Json(new
            {
                config = result
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        //[CustomAuthorize(Module = "QualityModuleReport")]
        public JsonResult GetQualityModelReport1(jQueryDataTableParamModel param, DateTime? fromDate, DateTime? toDate, string truckmodelfamily, string severity)
        {
            var draw = Convert.ToInt32(Request["draw"]);
            var data = _qualityModuleReportService.GetQualityModuleReport1Data(fromDate, toDate, truckmodelfamily, severity, false);

            return Json(new
            {
                sEcho = draw,
                iTotalRecords = data.TotalDataCount,
                iTotalDisplayRecords = data.TotalDisplayRecord,
                aaData = data.TableData.ToString(), //;.Replace(' ', ' '), //!= null ? data.TableData.ToList() : new List<string>(),
            }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        //[CustomAuthorize(Module = "QualityModuleReport")]
        public ActionResult ExportQualityModelReport1(DateTime? fromDate, DateTime? toDate, string truckmodelfamily, string severity)
        {
            var data = _qualityModuleReportService.GetQualityModuleReport1DataTable(fromDate, toDate, truckmodelfamily, severity, true);

            var grid = new GridView();
            grid.DataSource = data;
            grid.DataBind();
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment; filename=Inspection_summary_report_" + DateTime.Now.Ticks + ".xls");
            Response.ContentType = "application/ms-excel";
            Response.Charset = "";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);

            grid.RenderControl(htw);

            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
            return View(); //add your view here
        }

        #endregion

        #region Inspection summary report WIP

        public ActionResult Report5()
        {
            ViewBag.TruckFamiliesSelectList = new SelectList(this._truckFamilyService.GetTruckFamily().Select(c => new
            {
                Name = c
            }), "Name", "Name");

            ViewBag.QAQuestionSeveritySelectList = new SelectList(this._qAQuestionSeverityService.GetAllQAQuestionSeverity()
                .OrderBy(x => x.DisplayOrder)
                .Select(c => new
                {
                    Id = c.Id,
                    Name = c.Name
                }), "Id", "Name");

            return View("QualityModuleReport5");
        }

        [HttpGet]
        public JsonResult InitQualityModelReport5()
        {
            var result = _qualityModuleReportService.GetInitQualityModuleReport5();
            return Json(new
            {
                config = result
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetQualityModelReport5(jQueryDataTableParamModel param, DateTime? fromDate, DateTime? toDate, string truckmodelfamily, string severity)
        {
            var draw = Convert.ToInt32(Request["draw"]);
            var data = _qualityModuleReportService.GetQualityModuleReport5Data(fromDate, toDate, truckmodelfamily, severity, false);

            return Json(new
            {
                sEcho = draw,
                iTotalRecords = data.TotalDataCount,
                iTotalDisplayRecords = data.TotalDisplayRecord,
                aaData = data.TableData.ToString(), //;.Replace(' ', ' '), //!= null ? data.TableData.ToList() : new List<string>(),
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult ExportQualityModelReport5(DateTime? fromDate, DateTime? toDate, string truckmodelfamily, string severity)
        {
            var data = _qualityModuleReportService.GetQualityModuleReport5DataTable(fromDate, toDate, truckmodelfamily, severity, true);

            var grid = new GridView();
            grid.DataSource = data;
            grid.DataBind();
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment; filename=Inspection_summary_report_wip_" + DateTime.Now.Ticks + ".xls");
            Response.ContentType = "application/ms-excel";
            Response.Charset = "";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);

            grid.RenderControl(htw);

            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
            return View(); //add your view here
        }

        #endregion

        [Route("QualityModuleReport/report2and3")]
        //[CustomAuthorize(Module = "QualityModuleReport")]
        public ActionResult Report2And3()
        {
            ViewBag.TruckFamiliesSelectList = new SelectList(this._truckFamilyService.GetTruckFamily().OrderBy(c => c).Select(c => new
            {
                Name = c
            }), "Name", "Name");

            ViewBag.QAQuestionCategorySelectList = new SelectList(this._qAQuestionCategoryService.GetAllQAQuestionCategory().OrderBy(c => c.Name).Where(x => x.IsActive).Select(c => new
            {
                Id = c.Id,
                Name = c.Name
            }), "Id", "Name");

            ViewBag.AdjRootCauseSelectList = new SelectList(this._adjustmentRootCauseService.GetAllAdjustmentRootCause().OrderBy(c => c.Name).Where(x => x.IsActive).Select(c => new
            {
                Id = c.Id,
                Name = c.Name
            }), "Id", "Name");

            ViewBag.QAQuestionSeveritySelectList = new SelectList(this._qAQuestionSeverityService.GetAllQAQuestionSeverity()
                .OrderBy(x => x.DisplayOrder)
                .Select(c => new
                {
                    Id = c.Id,
                    Name = c.Name
                }), "Id", "Name");

            ViewBag.QualityModel = new SelectList(this._qualityModuleService.GetAll().Select(c => new
            {
                Id = c.Id,
                Name = c.Caption
            }), "Id", "Name");

            return View("QualityModuleReport2And3");
        }


        #region Quality Module Report 2 And 3

        [HttpGet]
        //[CustomAuthorize(Module = "QualityModuleReport")]
        public JsonResult InitQualityModelReport2And3(string modelFamily, string categories, string severity, string qualitymodel, DateTime? fromDate, DateTime? toDate, string adjRootCause)
        {
            var result = _qualityModuleReportService.GetInitQualityModuleReport2And3(modelFamily, categories, severity, qualitymodel, fromDate, toDate, adjRootCause);
            return Json(new
            {
                config = result
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        //[CustomAuthorize(Module = "QualityModuleReport")]
        public JsonResult GetQualityModelReport2And3(jQueryDataTableParamModel param, DateTime? fromDate, DateTime? toDate, string truckmodelfamily, string categories, string adjRootCause, string severity, string qualitymodel)
        {
            var draw = Convert.ToInt32(Request["draw"]);
            var data = _qualityModuleReportService.GetQualityModuleReport2And3Data(fromDate, toDate, truckmodelfamily, categories, adjRootCause, severity, qualitymodel, false);

            //var requestRecordFound = JsonConvert.DeserializeObject<List<object>>(Convert.ToString(data.TableData));
            //QAModuleReportDTO reorderColumn = null;

            //if (requestRecordFound.Count > 0)
            //{
            //    reorderColumn = this.GetReport2And3SortedColumnName(fromDate, toDate, truckmodelfamily, categories, adjRootCause, severity, qualitymodel);
            //}

            return Json(new
            {
                sEcho = draw,
                iTotalRecords = data.TotalDataCount,
                iTotalDisplayRecords = data.TotalDisplayRecord,
                aaData = data.TableData.ToString(), //;.Replace(' ', ' '), //!= null ? data.TableData.ToList() : new List<string>(),
                                                    // columnReorder = reorderColumn,
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        //[CustomAuthorize(Module = "QualityModuleReport")]
        public ActionResult ExportQualityModelReport2And3(DateTime? fromDate, DateTime? toDate, string truckmodelfamily, string categories, string adjRootCause, string severity, string qualitymodel)
        {
            var data = _qualityModuleReportService.GetQualityModuleReport2And3DataTableAndSortedList(fromDate, toDate, truckmodelfamily, categories, adjRootCause, severity, qualitymodel, true);

            var dataTable = data.Item1;
            var sortedColumnList = data.Item2;

            // columns name is primary key GUID of question which needs to be replaced by question title in final output
            var columnLength = dataTable.Columns.Count;
            var questionLookup = new List<Guid>();
            for (int index = 4; index < columnLength; index++)
            {
                questionLookup.Add(Guid.Parse(dataTable.Columns[index].ColumnName.Replace("_", "-")));
            }
            var questions = _qualityModuleReportService.GetTruckFamilyQualityModuleQuestions(questionLookup);

            var grid = new GridView();
            grid.DataSource = dataTable;
            grid.DataBind();

            var gridHeaderRow = grid.HeaderRow;
            if (gridHeaderRow != null)
            {
                columnLength = gridHeaderRow.Cells.Count;

                gridHeaderRow.Cells[1].Text = "Serial Number";
                gridHeaderRow.Cells[2].Text = "Closed Date";
                gridHeaderRow.Cells[3].Text = "QA Person";

                // replace column header having primary key by question title
                for (int index = 4; index < columnLength; index++)
                {
                    gridHeaderRow.Cells[index].Text = questions.Where(c => c.Id == Guid.Parse(gridHeaderRow.Cells[index].Text.Replace("_", "-"))).First().Question;
                }

                // for footer             
                for (int i = 0; i < sortedColumnList.Count; i++)
                {
                    var item = sortedColumnList[i];
                    grid.FooterRow.Cells[i].Text = item.FooterValueString;

                    if (string.IsNullOrEmpty(item.FooterValueString) == false)
                    {
                        grid.FooterRow.Cells[i].Font.Bold = true;
                        grid.FooterRow.BackColor = System.Drawing.Color.Beige;
                        //grid.FooterRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
                    }

                }

                // Tip: this make footer visible in excel file
                grid.FooterRow.Visible = true;
            }

            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment; filename=Summary_by_category_report_" + DateTime.Now.Ticks + ".xls");
            Response.ContentType = "application/ms-excel";
            Response.Charset = "";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);

            grid.RenderControl(htw);

            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
            return View(); //add your view here
        }

        #endregion


        [Route("QualityModuleReport/report4")]
        //[CustomAuthorize(Module = "QualityModuleReport")]
        public ActionResult Report4()
        {
            ViewBag.TruckFamiliesSelectList = new SelectList(this._truckFamilyService.GetTruckFamily().Select(c => new
            {
                Name = c
            }), "Name", "Name");

            ViewBag.QualityModelSelectList = new SelectList(this._qualityModuleService.GetAll().Select(c => new
            {
                Id = c.Id,
                Name = c.Caption
            }), "Id", "Name");

            return View("QualityModuleReport4");
        }


        #region Report 4

        [HttpGet]
        //[CustomAuthorize(Module = "QualityModuleReport")]
        public JsonResult InitQualityModelReport4(string questions)
        {
            var result = _qualityModuleReportService.GetInitQualityModuleReport4(questions);
            return Json(new
            {
                config = result
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        //[CustomAuthorize(Module = "QualityModuleReport")]
        public JsonResult GetQualityModelReport4(jQueryDataTableParamModel param, DateTime? fromDate, DateTime? toDate, string modelFamily, string qualityModuleIds, string questions)
        {
            var draw = Convert.ToInt32(Request["draw"]);
            var data = _qualityModuleReportService.GetQualityModuleReport4Data(fromDate, toDate, modelFamily, qualityModuleIds, questions, false);

            return Json(new
            {
                sEcho = draw,
                iTotalRecords = data.TotalDataCount,
                iTotalDisplayRecords = data.TotalDisplayRecord,
                aaData = data.TableData.ToString(), //;.Replace(' ', ' '), //!= null ? data.TableData.ToList() : new List<string>(),
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        //[CustomAuthorize(Module = "QualityModuleReport")]
        public ActionResult ExportQualityModelReport4(DateTime? fromDate, DateTime? toDate, string modelFamily, string qualityModuleIds, string questions)
        {
            var data = _qualityModuleReportService.GetQualityModuleReport4DataTable(fromDate, toDate, modelFamily, qualityModuleIds, questions, true);

            var grid = new GridView();
            grid.DataSource = data;
            grid.DataBind();
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment; filename=Summary_by_pick_list_report_" + DateTime.Now.Ticks + ".xls");
            Response.ContentType = "application/ms-excel";
            Response.Charset = "";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);

            grid.RenderControl(htw);

            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
            return View(); //add your view here
        }


        #endregion

        public JsonResult GetQuestionsByQualityModuleAndModelFamily(string qualityModule, string modelFamily)
        {
            try
            {
                var question = this._truckFamilyQuestionManagementService.GetQuestionsByQualityModuleAndModelFamily(qualityModule, modelFamily);
                return Json(new { success = true, message = "success", data = question.ToList() }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }

        }

        [Route("QualityModuleReport/report7")]
        //[CustomAuthorize(Module = "QualityModuleReport")]
        public ActionResult Report7()
        {
            ViewBag.TruckFamiliesSelectList = new SelectList(this._truckFamilyService.GetTruckFamily().Select(c => new
            {
                Name = c
            }), "Name", "Name");

            ViewBag.QAQuestionSeveritySelectList = new SelectList(this._qAQuestionSeverityService.GetAllQAQuestionSeverity()
                .OrderBy(x => x.DisplayOrder)
                .Select(c => new
                {
                    Id = c.Id,
                    Name = c.Name
                }), "Id", "Name");

            ViewBag.QualityModelSelectList = new SelectList(this._qualityModuleService.GetAll().Select(c => new
            {
                Id = c.Id,
                Name = c.Caption
            }), "Id", "Name");


            return View("QualityModuleReport7");
        }

        #region Comment summary by model question Report

        //public JsonResult GetQuestionsByReport7Filter(string qualityModule, string modelFamily)
        //{
        //    try
        //    {
        //        var question = this._truckFamilyQuestionManagementService.GetQuestionsByQualityModuleAndModelFamily(qualityModule, modelFamily);
        //        return Json(new { success = true, message = "success", data = question.ToList() }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {

        //        return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
        //    }

        //}


        [HttpGet]
        //[CustomAuthorize(Module = "QualityModuleReport")]
        public JsonResult GetQuestionsByReport7Filter(string families, string severities, string qualitymodules)
        {
            var result = _truckFamilyQuestionManagementService.GetQuestionsByQualityModuleAndModelFamilyAndSeverities(qualitymodules, families, severities);
            return Json(new
            {
                success = true,
                questions = result

            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        //[CustomAuthorize(Module = "QualityModuleReport")]
        public JsonResult GetQualityModelReport7(DateTime? fromDate, DateTime? toDate, string questionIds, bool isActive)
        {
            //var draw = Convert.ToInt32(Request["draw"]);
            var hadIssue = "";
            List<QualityModuleReport7DTO> data = new List<QualityModuleReport7DTO>();
            if (isActive)
            {
                data = _qualityModuleReportService.GetQualityModuleReport7Data(fromDate, toDate, questionIds, false);
            }
            else
            {
                hadIssue = "1";
                data = _qualityModuleReportService.GetQualityModuleReport7Data(fromDate, toDate, questionIds, false).Where(x=>x.HadIssue == hadIssue).ToList();
            }
            //var data = _qualityModuleReportService.GetQualityModuleReport7Data(fromDate, toDate, questionIds, false);

            return Json(new
            {
                //sEcho = 0,
                //iTotalRecords = data.TotalDataCount,
                //iTotalDisplayRecords = data.TotalDisplayRecord,
                success = true,
                aaData = data
            }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        //[CustomAuthorize(Module = "QualityModuleReport")]
        public ActionResult ExportQualityModelReport7(DateTime? fromDate, DateTime? toDate, string questionIds)
        {
            var data = _qualityModuleReportService.GetQualityModuleReport7Data(fromDate, toDate, questionIds, false);
           
            var dataSource2 = data.Select(x => new QualityModuleReport7ExportDTO
            {
                Project = x.Project,
                Comment = x.Comment,
                ProjectCloseDate = x.ProjectCloseDate,
                QAPerson = x.QAPerson,
                SerialNumber = x.SerialNumber,
                TruckFamily = x.TruckFamily,
            }).ToList();

            var columnNameForDisplay_Dictionary = new Dictionary<string, string>();
            columnNameForDisplay_Dictionary.Add("Project", "Project");
            columnNameForDisplay_Dictionary.Add("SerialNumber", "Serial Number");
            columnNameForDisplay_Dictionary.Add("ProjectCloseDate", "Closed Date");
            columnNameForDisplay_Dictionary.Add("TruckFamily", "Truck Family");
            columnNameForDisplay_Dictionary.Add("QAPerson", "QA Person");
            columnNameForDisplay_Dictionary.Add("Comment", "Comment");


            var grid = new GridView();
            grid.DataSource = dataSource2;
            grid.DataBind();

            var gridHeaderRow = grid.HeaderRow;
            if (gridHeaderRow != null)
            {
                var columnLength = gridHeaderRow.Cells.Count;

                // replace column header having primary key by question title
                for (int index = 0; index < columnLength; index++)
                {
                    var header = columnNameForDisplay_Dictionary[gridHeaderRow.Cells[index].Text];
                    gridHeaderRow.Cells[index].Text = header;
                }
            }

            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment; filename=Comment_summary_by_model_question_" + DateTime.Now.Ticks + ".xls");
            Response.ContentType = "application/ms-excel";
            Response.Charset = "";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);

            grid.RenderControl(htw);

            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
            return View(); //add your view here
        }

        #endregion Comment summary by model question Report
    }
}