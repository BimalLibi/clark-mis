using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.UI.CustomAttribute;
using ManufacturingInformationSystem.UI.HubCollection;
using ManufacturingInformationSystem.UI.Models;
using Newtonsoft.Json;
using Quartz;
using Quartz.Impl;
using Repository.Pattern.Infrastructure.Core;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ManufacturingInformationSystem.UI.Controllers
{
    //[Authorize]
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
        //[CustomAuthorize(Module = "QAPicklistManagement")]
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

            return View();
        }

        [HttpGet]
        //[CustomAuthorize(Module = "TruckModel")]
        public JsonResult InitQualityModelReport()
        {
            var result = _qualityModuleReportService.GetInitQualityModuleReport();
             
            return Json(new
            {
                config = result
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public object GetQualityModelReport(DateTime? fromDate, DateTime? toDate, string projectNumber, string serialNumber, string truckmodelfamily, string qualitymodel, List<DataTableColumn> columns)
        {
            var skip = Convert.ToInt32(Request["start"]);
            var maxResultCount = Convert.ToInt32(Request["length"]);
            var echo = Request["sEcho"];

            var data = _qualityModuleReportService.GetQualityModuleReportData(skip, maxResultCount,fromDate, toDate, projectNumber, serialNumber, truckmodelfamily, qualitymodel, columns);


            //var result = JsonConvert.SerializeObject(data.TableData,
            //        Formatting.None,
            //        new JsonSerializerSettings()
            //        {
            //            ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
            //        });


            return Json(new
            {
                sEcho = "1",
                iTotalRecords = data.TotalDataCount,
                iTotalDisplayRecords = data.TotalDisplayRecord,
                aaData =data.TableData.ToString().Replace(' ', ' '), //!= null ? data.TableData.ToList() : new List<string>(),
            }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public ActionResult ExportQualityModelReport(DateTime? fromDate, DateTime? toDate, string projectNumber, string serialNumber, string truckmodelfamily, string qualitymodel, List<DataTableColumn> columns)
        {
            var skip = Convert.ToInt32(Request["start"]);
            var maxResultCount = Convert.ToInt32(Request["length"]);
            var echo = Request["sEcho"];

            var data = _qualityModuleReportService.GetQualityModuleReportDataTable(skip, maxResultCount, fromDate, toDate, projectNumber, serialNumber, truckmodelfamily, qualitymodel, columns);
             
            var grid = new GridView();
            grid.DataSource = data;
            grid.DataBind();
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment; filename=AndOnCommentLogReport.xls");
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
    }
}