using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.UI.CustomAttribute;
using ManufacturingInformationSystem.UI.Models;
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
            var category = _commonService.GetAllAndOnCategories().Where(q => q.IsActive == true).ToList();
            ViewBag.Category = new SelectList(category, "Id", "Category");
            return View(ViewBag);
        }
        //public ActionResult Category()
        //{
        //    var category = _commonService.GetAllAndOnCategories().Where(q => q.IsActive == true).ToList();
        //    ViewBag.Category = new SelectList(category, "Id", "Category");
        //    return View(Category);
        //}

        [HttpGet]
        public ActionResult GetAllReportData(DateTime startDate, DateTime endDate, Guid? issueLevelId)
        {
            var result = _andOnReportService.GetAllAndOnStationReport(startDate, endDate, issueLevelId);
            result.CategoryList = _commonService.GetAllAndOnCategories().ToList();

            return View("ReportData", result);
        }

        public ActionResult ExportReportData(DateTime startDate, DateTime endDate, Guid? issueLevelId)
        {
            var result = _andOnReportService.GetAllAndOnStationReport(startDate, endDate, issueLevelId);
            result.CategoryList = _commonService.GetAllAndOnCategories().ToList();
            //Response.AddHeader("content-disposition", "attachment; filename=AndOnReport.xls");
            //Response.ContentType = "application/ms-excel";
            //TempData["Report"] = result;
            //return View("ReportData", result);
            var data = result.Report;
            var products = new System.Data.DataTable("andonreport");
            products.Columns.Add("Station");
            foreach (var cat in result.CategoryList)
            {
                products.Columns.Add(cat.Category, typeof(string));
                products.Columns.Add();
                products.Columns.Add();
            }
            products.Columns.Add("Total");
            products.Columns.Add();
            products.Columns.Add();
            products.Rows.Add("Occurance", "Duration(min)", "Response Time(min)", "Occurance", "Duration(min)", "Response Time(min)", "Occurance", "Duration(min)", "Response Time(min)", "Occurance", "Duration(min)", "Response Time(min)", "Occurance", "Duration(min)", "Response Time(min)", "Occurance", "Duration(min)", "Response Time(min)");
            string stationCode = string.Empty;
            int a = result.CategoryList.Count();
            List<String> rowsData = new List<String>();
            foreach (var item in result.LocationList)
            {
                var stationIdList = item.StationList.Select(q => q.Id).ToList();
                if (item.StationList.Count() > 1)
                {
                    foreach (var station in item.StationList)
                    {
                        rowsData = new List<String>();
                        stationCode = station.Code;
                        foreach (var cat in result.CategoryList)
                        {
                            var reportData = data.Where(q => q.StationId == station.Id && q.CategoryId == cat.Id);
                            if (reportData.Any())
                            {
                                var eventReport = reportData;
                                var duration = eventReport.Sum(q => q.Duration);
                                var t = TimeSpan.FromMilliseconds(duration);
                                var time = t.TotalMinutes.ToString("#.##");
                                var responseTime = TimeSpan.FromMilliseconds(reportData.Sum(q => q.ResponseTime)).TotalMinutes.ToString("#.##");
                                rowsData.Add(eventReport.Sum(q => q.Count).ToString());
                                rowsData.Add(time);
                                rowsData.Add(responseTime);
                            }
                            else
                            {
                                rowsData.Add("");
                                rowsData.Add("");
                                rowsData.Add("");
                            }
                        }
                        var reportDataTotalStationData = data.Where(q => q.StationId == station.Id);
                        if (reportDataTotalStationData.Any())
                        {
                            var duration = reportDataTotalStationData.Sum(q => q.Duration);
                            var t = TimeSpan.FromMilliseconds(duration);
                            var time = t.TotalMinutes.ToString("#.##");
                            var responseTime = TimeSpan.FromMilliseconds(reportDataTotalStationData.Sum(q => q.ResponseTime)).TotalMinutes.ToString("#.##");
                            rowsData.Add(reportDataTotalStationData.Sum(q => q.Count).ToString());
                            rowsData.Add(time);
                            rowsData.Add(responseTime);
                        }
                        else
                        {
                            rowsData.Add("");
                            rowsData.Add("");
                            rowsData.Add("");
                        }

                        products.Rows.Add(stationCode, rowsData[0], rowsData[1], rowsData[2], rowsData[3], rowsData[4], rowsData[5], rowsData[6], rowsData[7], rowsData[8], rowsData[9], rowsData[10], rowsData[11], rowsData[12], rowsData[13], rowsData[14], rowsData[15], rowsData[16], rowsData[17]);
                    }
                }

                string locationName = item.LocationName.ToUpper() + " TOTAL";
                rowsData = new List<String>();
                foreach (var cat in result.CategoryList)
                {
                    var reportData = data.Where(q => stationIdList.Contains(q.StationId) && q.CategoryId == cat.Id);
                    if (reportData.Any())
                    {
                        var duration = reportData.Sum(q => q.Duration);
                        var t = TimeSpan.FromMilliseconds(duration);
                        var time = t.TotalMinutes.ToString("#.##");
                        var responseTime = TimeSpan.FromMilliseconds(reportData.Sum(q => q.ResponseTime)).TotalMinutes.ToString("#.##");
                        rowsData.Add(reportData.Sum(q=>q.Count).ToString());
                        rowsData.Add(time);
                        rowsData.Add(responseTime);
                    }
                    else
                    {
                        rowsData.Add("");
                        rowsData.Add("");
                        rowsData.Add("");
                    }
                }
                var reportDataTotal = data.Where(q => stationIdList.Contains(q.StationId));
                if (reportDataTotal.Any())
                {
                    var duration = reportDataTotal.Sum(q => q.Duration);
                    var t = TimeSpan.FromMilliseconds(duration);
                    var time = t.TotalMinutes.ToString("#.##");
                    var responseTime = TimeSpan.FromMilliseconds(reportDataTotal.Sum(q => q.ResponseTime)).TotalMinutes.ToString("#.##");
                    rowsData.Add(reportDataTotal.Sum(q=>q.Count).ToString());
                    rowsData.Add(time);
                    rowsData.Add(responseTime);
                }
                else
                {
                    rowsData.Add("");
                    rowsData.Add("");
                    rowsData.Add("");
                }
                products.Rows.Add(locationName, rowsData[0], rowsData[1], rowsData[2], rowsData[3], rowsData[4], rowsData[5], rowsData[6], rowsData[7], rowsData[8], rowsData[9], rowsData[10], rowsData[11], rowsData[12], rowsData[13], rowsData[14], rowsData[15], rowsData[16], rowsData[17]);
            }
            rowsData = new List<String>();
            foreach (var cat in result.CategoryList)
            {
                var reportData = data.Where(q => q.CategoryId == cat.Id);
                if (reportData.Any())
                {
                    var duration = reportData.Sum(q => q.Duration);
                    var t = TimeSpan.FromMilliseconds(duration);
                    var time = t.TotalMinutes.ToString("#.##");
                    var responseTime = TimeSpan.FromMilliseconds(reportData.Sum(q => q.ResponseTime)).TotalMinutes.ToString("#.##");
                    rowsData.Add(reportData.Sum(q => q.Count).ToString());
                    rowsData.Add(time);
                    rowsData.Add(responseTime);
                }
                else
                {
                    rowsData.Add("");
                    rowsData.Add("");
                    rowsData.Add("");
                }
            }
            
            if (data.Any())
            {
                var duration = data.Sum(q => q.Duration);
                //var hour = duration / (60 * 60);
                var t = TimeSpan.FromMilliseconds(duration);
                var time = t.TotalMinutes.ToString("#.##");
                var responseTime = TimeSpan.FromMilliseconds(data.Sum(q => q.ResponseTime)).TotalMinutes.ToString("#.##");
                rowsData.Add(data.Sum(q =>q.Count).ToString());
                rowsData.Add(time);
                rowsData.Add(responseTime);
            }
            else
            {
                rowsData.Add("");
                rowsData.Add("");
                rowsData.Add("");
            }
            products.Rows.Add("Grand Total", rowsData[0], rowsData[1], rowsData[2], rowsData[3], rowsData[4], rowsData[5], rowsData[6], rowsData[7], rowsData[8], rowsData[9], rowsData[10], rowsData[11], rowsData[12], rowsData[13], rowsData[14], rowsData[15], rowsData[16], rowsData[17]);
            var grid = new GridView();

            grid.DataSource = products;
            grid.DataBind();
            grid.HeaderRow.Cells[0].RowSpan = 2;
            int index = 1;
            for (int i = 1; i <= result.CategoryList.Count() + 1; i++)
            {
                grid.HeaderRow.Cells[index].ColumnSpan = 3;
                index = index + 3;
            }

            grid.HeaderRow.Cells[2].Visible = false;
            grid.HeaderRow.Cells[3].Visible = false;

            grid.HeaderRow.Cells[5].Visible = false;
            grid.HeaderRow.Cells[6].Visible = false;

            grid.HeaderRow.Cells[8].Visible = false;
            grid.HeaderRow.Cells[9].Visible = false;

            grid.HeaderRow.Cells[11].Visible = false;
            grid.HeaderRow.Cells[12].Visible = false;

            grid.HeaderRow.Cells[14].Visible = false;
            grid.HeaderRow.Cells[15].Visible = false;

            grid.HeaderRow.Cells[17].Visible = false;
            grid.HeaderRow.Cells[18].Visible = false;

            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment; filename=AndOnReport.xls");
            Response.ContentType = "application/ms-excel";

            Response.Charset = "";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);

            grid.RenderControl(htw);

            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
            TempData["Report"] = result;
            return View("ReportData", result);
        }

        public JsonResult AndonReportChartData(DateTime startDate, DateTime endDate, Guid? issueLevelId)
        {
            var andonReportData = _andOnReportService.GetAllAndOnStationReportForChart(startDate, endDate, issueLevelId);// _dealerPerformancePerMarketPlanService.GetDealerPerformanceReportForTrucks(dealerList, selectedYears, selectedMonths, selectedQuarters);
            return Json(new { success = true, data = andonReportData }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult AndonReportCommentLog(jQueryDataTableParamModel param, DateTime fromDate, DateTime toDate, Guid? issueLevelId, Guid? categoryId)
        {

            var result = _andOnReportService.GetAllCommentLogEvent(fromDate, toDate, issueLevelId, categoryId);
            IQueryable<AndOnEventDTO> filteredEventList;
            if (!string.IsNullOrEmpty(param.sSearch))
            {
                filteredEventList = result.Where(c => c.AndOnCategory.ToLower().Contains(param.sSearch.ToLower()) ||
                             c.AndOnIssueLevel.ToLower().Contains(param.sSearch.ToLower()) ||
                             c.AndOnStation.ToLower().Contains(param.sSearch.ToLower()) 
                            

                         );
            }
            else
            {
                filteredEventList = result;
            }

            var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);

            Expression<Func<AndOnEventDTO, string>> orderingFunction = (c =>
                sortColumnIndex == 1 ? c.AndOnStation :
                sortColumnIndex == 2 ? c.AndOnStation :
                sortColumnIndex == 5 ? c.AndOnCategory :
                sortColumnIndex == 6 ? c.AndOnIssueLevel : c.Comments
                );

            var sortDirection = Request["sSortDir_0"];

            if (sortDirection == "asc")
            {
                filteredEventList = filteredEventList.OrderBy(orderingFunction).AsQueryable();
            }
            else
            {
                filteredEventList = filteredEventList.OrderByDescending(orderingFunction).AsQueryable();
            }

            if(sortColumnIndex == 2)
            {
                if (sortDirection == "asc")
                {
                    filteredEventList = filteredEventList.OrderBy(s=>s.IssueStartTime).AsQueryable();
                }
                else
                {
                    filteredEventList = filteredEventList.OrderByDescending(s => s.IssueStartTime).AsQueryable();
                }
            }
            //if (sortColumnIndex == 3)
            //{
            //    if (sortDirection == "asc")
            //    {
            //        filteredEventList = filteredEventList.OrderBy(s => s.Duration).AsQueryable();
            //    }
            //    else
            //    {
            //        filteredEventList = filteredEventList.OrderByDescending(s => s.Duration).AsQueryable();
            //    }
            //}

            var displayedEventList = filteredEventList.Skip(param.iDisplayStart).Take(param.iDisplayLength == 0 ? 10 : param.iDisplayLength).ToList();

            var data = displayedEventList.Select(c => new
            {
                Id = c.Id,
                AndOnCategory = c.AndOnCategory,
                AndOnStation = c.AndOnStation,
                Comments = c.Comments,
                IssueStartTimeString = c.IssueStartTime.Value.ToString("MM/dd/yyyy HH:mm:ss"),
                AndOnIssueLevel = c.AndOnIssueLevel,             
                Duartion = TimeSpan.FromMilliseconds(c.Duration).TotalMinutes.ToString("#.##"),
                ResponseTime = TimeSpan.FromMilliseconds(c.ResponseTime).TotalMinutes.ToString("#.##"),
                IsEditable = c.IsEditable
            });
            return Json(new
            {
                param.sEcho,
                iTotalRecords = data.Count(),
                iTotalDisplayRecords = filteredEventList.Count(),
                aaData = data,
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ExportAndonReportCommentLog(DateTime startDate, DateTime endDate, Guid? issueLevel, Guid? category)
        {
            var result = _andOnReportService.GetAllCommentLogEvent(startDate, endDate, issueLevel, category);
            var grid = new GridView();

            var list = result.Select(q => new
            {
                AndonStation = q.AndOnStation,
                IssueStartTime = q.IssueStartTime,
                IssueEndTime = q.IssueEndTime,
                AndonCategory = q.AndOnCategory,
                AndonIssueLevel = q.AndOnIssueLevel,
                Duration = TimeSpan.FromMilliseconds(q.Duration).TotalMinutes.ToString("#.##"),
                ResponseTime = TimeSpan.FromMilliseconds(q.ResponseTime).TotalMinutes.ToString("#.##"),
                Comment = q.Comments
            }).ToList();
            var products = new System.Data.DataTable("AndOnCommentLogReport");
            products.Columns.Add("Station");
            products.Columns.Add("Issue Start date");
            products.Columns.Add("Issue End date");
            products.Columns.Add("Down Time");
            products.Columns.Add("Response Time");
            products.Columns.Add("Category");
            products.Columns.Add("Issue Level");
            products.Columns.Add("Comment");
            foreach(var item in list)
            {
                products.Rows.Add(item.AndonStation, item.IssueStartTime, item.IssueEndTime, item.Duration, item.ResponseTime, item.AndonCategory, item.AndonIssueLevel, item.Comment);
                //products.Rows.Add(item.AndonStation, item.IssueStartTime, item.IssueEndTime, (item.IssueEndTime - item.IssueStartTime).Value.TotalMinutes.ToString("#.##"), item.AndonCategory, item.AndonIssueLevel, item.Comment);
            }
            grid.DataSource = products;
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
            return View("CommentLog", result);
        }

        public ActionResult GetAndonComment(Guid id)
        {
            var model = _andOnReportService.GetById(id);

            var issueLevels = _commonService.GetAllAndOnColor().Where(q => q.IssueLevelOrder != 1).ToList();

            ViewBag.color = _commonService.GetAllAndOnColor().ToList();

            ViewBag.AndOnIssueLevelId = new SelectList(issueLevels, "Id", "IssueLevelName", model.AndOnIssueLevelId);//.OrderBy(o => o.Text);

            ViewBag.AndOnCategoryId = new SelectList(_commonService.GetAllAndOnCategories().ToList(), "Id", "Name", model.AndOnCategoryId).OrderBy(o => o.Text);

            return View("_GetAndOnComment", model);
        }

        public JsonResult EditAndOnComment(AndOnEvent entity)
        {
            if (String.IsNullOrEmpty(entity.Comments))
            {
                return Json(new { success = false, data = "Andon Comment is required" }, JsonRequestBehavior.AllowGet);
            }

            if(entity.AndOnCategoryId == null || entity.AndOnCategoryId==Guid.Empty)
            {
                return Json(new { success = false, data = "Andon Category is required" }, JsonRequestBehavior.AllowGet);
            }

            if (entity.AndOnIssueLevelId == null || entity.AndOnCategoryId == Guid.Empty)
            {
                return Json(new { success = false, data = "Andon Issue Level is required" }, JsonRequestBehavior.AllowGet);
            }

            var result = _andOnReportService.UpdateAndOnComment(entity);
            return Json(new { success = true, data = result.Message }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult EditCommentLog(Guid id, string comment)
        {
            var result = _andOnReportService.UpdateCommentLogEvent(id, comment);
            //return View("CommentLog", result);
            return Json(new { success = true, data = result.Message }, JsonRequestBehavior.AllowGet);
        }

    }
}