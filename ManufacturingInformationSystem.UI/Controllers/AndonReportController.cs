using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.UI.CustomAttribute;
using ManufacturingInformationSystem.UI.Models;
using Repository.Pattern.Infrastructure.Core;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    [Authorize]
    public class AndonReportController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IAndonReportService _andOnReportService;
        private readonly ICommonService _commonService;

        public AndonReportController(IAuthenticationHelper authenticationHelper,
            IAndonReportService andOnReportService, ICommonService commonService)
        {
            _authenticationHelper = authenticationHelper;
            _andOnReportService = andOnReportService;
            _commonService = commonService;
        }
        
        public ActionResult Index()
        {
            var issueLevel = _commonService.GetAllAndOnColor().Where(q => q.IssueLevelOrder != 1).OrderBy(q => q.IssueLevelName).ToList();
            ViewBag.IssueLevel = new SelectList(issueLevel, "Id", "IssueLevelName");
            return View(issueLevel);
        }

        [HttpGet]
        public ActionResult GetAllReportData(DateTime startDate, DateTime endDate, Guid? issueLevelId)
        {
            var result = _andOnReportService.GetAllAndOnStationReport(startDate, endDate, issueLevelId);
            result.CategoryList = _commonService.GetAllAndOnCategories().ToList();

            return View("ReportData",result);
        }

        public ActionResult ExportReportData(DateTime startDate, DateTime endDate, Guid? issueLevelId)
        {
            var result = _andOnReportService.GetAllAndOnStationReport(startDate, endDate, issueLevelId);
            result.CategoryList = _commonService.GetAllAndOnCategories().ToList();
            Response.AddHeader("content-disposition", "attachment; filename=AndOnReport.xls");
            Response.ContentType = "application/ms-excel";
            TempData["Report"] = result;
            return View("ReportData", result);
        }

        public JsonResult AndonReportChartData(DateTime startDate, DateTime endDate, Guid? issueLevelId)
        {
            var andonReportData = _andOnReportService.GetAllAndOnStationReportForChart(startDate, endDate, issueLevelId);// _dealerPerformancePerMarketPlanService.GetDealerPerformanceReportForTrucks(dealerList, selectedYears, selectedMonths, selectedQuarters);
            return Json(new { success = true, data = andonReportData }, JsonRequestBehavior.AllowGet);
        }
        
    }
}