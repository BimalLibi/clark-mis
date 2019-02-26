using ManufacturingInformationSystem.UI.CustomAttribute;
using ManufacturingInformationSystem.UI.Models;
using Repository.Pattern.Infrastructure.Core;
using Service.Pattern.Service;
using System;
using System.IO;
using System.Linq;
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

        public QualityModuleReportController(
            IAuthenticationHelper authenticationHelper,
            IQualityModuleReportService qualityModuleReportService,
            ITruckFamilyService truckFamilyService,
            IQualityModuleService qualityModuleService)
        {
            _authenticationHelper = authenticationHelper;
            _qualityModuleReportService = qualityModuleReportService;
            _truckFamilyService = truckFamilyService;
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
            Response.AddHeader("content-disposition", "attachment; filename=Quality_Module_Report_1_" + DateTime.Now.Ticks + ".xls");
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
    }
}