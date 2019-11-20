using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.UI.Models;
using Service.Pattern.Service.LineStopGoals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    public class LineStopGoalController : Controller
    {
        private readonly ILineStopGoalService _lineStopGoalService;
        public LineStopGoalController(
            ILineStopGoalService lineStopGoalService
            )
        {
            _lineStopGoalService = lineStopGoalService;
        }

        public ActionResult Index()
        {
            ViewBag.Title = "";
            //var taktTimeYear = Convert.ToInt32(ConfigurationManager.AppSettings["TaktTimeYear"]);
            //var yearList = new List<object>();
            //for (int i = DateTime.Today.Year; i <= taktTimeYear; i++)
            //{
            //    var year = new { value = i, text = i };
            //    yearList.Add(year);
            //}

            //var monthList = new List<MonthEnum>();
            //ViewBag.Month = new SelectList(monthList, "value", "text");
            //ViewBag.Year = new SelectList(yearList, "value", "text");
            return View();
        }

        [HttpGet]
        public JsonResult GetAllLineStopGoal(jQueryDataTableParamModel param)
        {
            var lineStopGoal = this._lineStopGoalService.GetAllLineStopGoal();
            IQueryable<LineStopGoal> filteredStation;
            if (!string.IsNullOrEmpty(param.sSearch))
            {
                filteredStation = lineStopGoal.Where(c => c.Target.ToString().Contains(param.sSearch.ToLower())//|| 
                //c.TaktTimeDate.ToString("MMMM yyyy").ToLower().Contains(param.sSearch.ToLower())
                );
            }
            else
            {
                filteredStation = lineStopGoal;

            }

            var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);

            Expression<Func<LineStopGoal, DateTime>> orderingFunction = (c =>
                sortColumnIndex == 1 ? c.TaktTimeDate : c.TaktTimeDate
                );

            var sortDirection = Request["sSortDir_0"];

            if (sortDirection == "asc")
            {
                filteredStation = filteredStation.OrderBy(orderingFunction).AsQueryable();
            }
            else
            {
                filteredStation = filteredStation.OrderByDescending(orderingFunction).AsQueryable();
            }

            var groupedResult = (from f in filteredStation.ToList()
                                 group f by f.TaktTimeDate);
            List<LineStopGoalListDTO> result = new List<LineStopGoalListDTO>();
            foreach (var g in groupedResult)
            {
                var res = new LineStopGoalListDTO
                {
                    TaktTimeDate = g.FirstOrDefault().TaktTimeDate.ToString("dd MMMM, yyyy")
                };
                var HVTargetRow = g.Where(x => x.AndOnLocation.Name.ToLower() == "hv").FirstOrDefault();
                res.HVLineStopGoalId = HVTargetRow == null ? Guid.Empty : HVTargetRow.Id;
                res.HVTarget = HVTargetRow == null ? 0 : HVTargetRow.Target;

                var LVTargetRow = g.Where(x => x.AndOnLocation.Name.ToLower() == "lv").FirstOrDefault();
                res.LVLineStopGoalId = LVTargetRow == null ? Guid.Empty : LVTargetRow.Id;
                res.LVTarget = LVTargetRow == null ? 0 : LVTargetRow.Target;
                result.Add(res);
            }

            return Json(new
            {
                param.sEcho,
                iTotalDisplayRecords = result.Count(),
                aaData = result.ToList().OrderByDescending(x => x.TaktTimeDate),
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult CreateLineStopGoal(LineStopGoalCreateDTO model)
        {
            var result = new ValidationDTO();
            try
            {
                result = _lineStopGoalService.Create(model);
                return Json(new
                {
                    success = result.Output,
                    message = result.Message,
                    mode = result.AdditionalMessage,
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult UpdateLineStopGoal(LineStopGoalEditDTO model)
        {
            var result = new ValidationDTO();
            try
            {
                result = _lineStopGoalService.Edit(model);
                return Json(new
                {
                    success = result.Output,
                    message = result.Message,
                    mode = result.AdditionalMessage,
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult Edit(Guid hvLineAndonLocationId, Guid lvLineAndonLocationId)
        {
            var hvLinequery = this._lineStopGoalService.GetById(hvLineAndonLocationId);
            var lvLinequery = this._lineStopGoalService.GetById(lvLineAndonLocationId);
            var result = new LineStopGoalEditDTO
            {
                HVLineStopGoalId = hvLinequery.Id,
                LVLineStopGoalId = lvLinequery.Id,
                HVLineTarget = hvLinequery.Target,
                LVLineTarget = lvLinequery.Target,
                TaktTimeDate = hvLinequery.TaktTimeDate.ToString("MM/dd/yyyy")
            };
            //var taktTimeYear = Convert.ToInt32(ConfigurationManager.AppSettings["TaktTimeYear"]);
            //var yearList = new List<object>();
            //for (int i = DateTime.Today.Year; i <= taktTimeYear; i++)
            //{
            //    var year = new { value = i, text = i };
            //    yearList.Add(year);
            //}

            //var monthList = new List<MonthEnum>();
            //ViewBag.Month = new SelectList(monthList, "value", "text");
            //ViewBag.Year = new SelectList(yearList, "value", "text");
            return View("_editLineStopGoal", result);
        }

        public JsonResult Delete(Guid hvLineStopGoalId, Guid lvLineStopGoalId)
        {
            try
            {
                var result = this._lineStopGoalService.Delete(hvLineStopGoalId, lvLineStopGoalId);
                return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}