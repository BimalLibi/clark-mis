//using Microsoft.Analytics.Interfaces;
//using Microsoft.Analytics.Types.Sql;
using ManufacturingInformationSystem.UI.CustomAttribute;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using System.Web.UI;
using Service.Pattern.Service.QAFailedQuestionsReport;
using Repository.Pattern.Ef6;
using System.Threading.Tasks;
using Repository.Pattern.Repositories;
using DocumentFormat.OpenXml.Office2010.Excel;
using ManufacturingInformationSystem.Entities.DTOModel;
using System.Net;
using DocumentFormat.OpenXml.Drawing.Charts;

namespace ManufacturingInformationSystem.UI.Controllers
{
    [Authorize]
    public class QAFailedQuestionsReportController : Controller
    {
        private readonly IQAQuestionSeverityService _qAQuestionSeverityService;
        public readonly ITruckFamilyService _truckFamilyService;
        public readonly IQAFailedQuestionsReportService _qAFailedQuestionsReportService;
        private readonly ITruckModelCategoryService _truckModelCategoryService;

        public QAFailedQuestionsReportController(IQAQuestionSeverityService qAQuestionSeverityService,
            ITruckFamilyService truckFamilyService,
            IQAFailedQuestionsReportService qAFailedQuestionsReportService,
            ITruckModelCategoryService truckModelCategoryService)
        {
            this._qAQuestionSeverityService = qAQuestionSeverityService;
            this._truckFamilyService = truckFamilyService;
            this._qAFailedQuestionsReportService = qAFailedQuestionsReportService;
            this._truckModelCategoryService = truckModelCategoryService;
        }
        [CustomAuthorize(Module = "QAFailedQuestionsReport")]
        public ActionResult Index()
        {
            ViewBag.TruckModelCategorySelectList = new SelectList(_truckModelCategoryService.GetAllCategory().OrderBy(r => r.DisplayOrderNumber).Select(c => new
            {
                Id = c.Id,
                Name = c.Caption,
            }).AsEnumerable().Select(c => new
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
            ViewBag.Title = "QA Failed Questions Report";
            return View("QAFailedQuestionsReport");
        }
        [HttpGet]
        public async Task<ActionResult> ExportQAFailedQuestionsReport(DateTime? fromDate, DateTime? toDate, string truckCatIds, string severity)
        {
            if (fromDate == null || toDate == null)
            {
                return Json(new { success = false, message = "Please enter all the required(*) fields." }, JsonRequestBehavior.AllowGet);
            }
            var result = await _qAFailedQuestionsReportService.GetQAFailedQuestionsReportData(fromDate, toDate, truckCatIds, severity);

            if (result.Count == 0)
            {
                return Json(new { success = false, message = "No data found for the selected criteria." }, JsonRequestBehavior.AllowGet);
            }
            var columnNameForDisplay_Dictionary = new Dictionary<string, string>
                {
                    { "ScannedDate", "QA Station Scan Date" },
                    { "TruckFamilyName", "Model Family" },
                    { "ProjectNumber", "Project Number" },
                    { "SerialNumber", "Serial Number" },
                    { "Question", "Failed Question Text" },
                    { "Comment", "Comment" },
                    { "PickList", "Picklist" },
                    { "Category", "Category" },
                    { "Severity", "Severity" },
                    { "AdjustCategory", "Adjust Category" }
                };

            var dataSource = result.Select(x => new ExportQAFailedQuestionsReportDto
            {
                ScannedDate = x.ScannedDate,
                ProjectNumber = x.ProjectNumber,
                SerialNumber = x.SerialNumber,
                Question = x.Question,
                Category = x.Category,
                Severity = x.Severity,
                Comment = x.Comment,
                PickList = x.PickList,
                TruckFamilyName = x.TruckFamilyName
            }).ToList();
            var grid = new GridView();
            grid.DataSource = dataSource;
            grid.DataBind();

            var gridHeaderRow = grid.HeaderRow;
            if (gridHeaderRow != null)
            {
                var columnLength = gridHeaderRow.Cells.Count;
                for (int index = 0; index < columnLength; index++)
                {
                    var cellText = gridHeaderRow.Cells[index].Text;
                    if (columnNameForDisplay_Dictionary.ContainsKey(cellText))
                    {
                        var header = columnNameForDisplay_Dictionary[cellText];
                        gridHeaderRow.Cells[index].Text = header;
                    }
                    else
                    {
                        gridHeaderRow.Cells[index].Text = "Unknown Header";
                    }
                }
            }


            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment; filename=qa_failed_questions_report_" + DateTime.Now.Ticks + ".xls");
            Response.ContentType = "application/ms-excel";
            Response.Charset = "";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);

            grid.RenderControl(htw);

            var renderedGridView = sw.ToString();
            // Ensure the HTML is properly encoded and well-formed
            var cleanHtml = "<html><head><meta charset=\"UTF-8\"></head><body>" + renderedGridView + "</body></html>";

            Response.Output.Write(cleanHtml);
            Response.Flush();
            Response.End();
            return Json(new
            {
                success = true,
                aaData = dataSource
            }, JsonRequestBehavior.AllowGet);
        }
    }
}