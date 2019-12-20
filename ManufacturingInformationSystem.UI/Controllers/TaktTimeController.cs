using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Enum;
using ManufacturingInformationSystem.UI.CustomAttribute;
using ManufacturingInformationSystem.UI.HubCollection;
using ManufacturingInformationSystem.UI.Models;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    [Authorize]
    public class TaktTimeController : Controller
    {
        private readonly ITaktTimeService _taktTimeService;
        private MessageNotification msgnotificationService;
        public TaktTimeController(
            ITaktTimeService taktTimeService
            )
        {
            _taktTimeService = taktTimeService;
            this.msgnotificationService = MessageNotification.Instance;
        }

        [CustomAuthorize(Module = "ProductionStatusModule")]
        public ActionResult Index()
        {
            ViewBag.Title = "";
            var taktTimeYear = Convert.ToInt32(ConfigurationManager.AppSettings["TaktTimeYear"]);
            var yearList = new List<object>();
            for (int i = DateTime.Today.Year; i <= taktTimeYear; i++)
            {
                var year = new { value = i, text = i };
                yearList.Add(year);
            }

            var monthList = new List<MonthEnum>();
            ViewBag.Month = new SelectList(monthList, "value", "text");
            ViewBag.Year = new SelectList(yearList, "value", "text");
            return View();
        }

        [HttpGet]
        [CustomAuthorize(Module = "ProductionStatusModule")]
        public JsonResult GetAllTaktTime(jQueryDataTableParamModel param)
        {
            var taktTime = this._taktTimeService.GetAllTaktTime();
            IQueryable<ManufacturingInformationSystem.Entities.Model.TaktTime> filteredStation;
            if (!string.IsNullOrEmpty(param.sSearch))
            {
                filteredStation = taktTime.Where(c => c.Target.ToString().Contains(param.sSearch.ToLower())//|| 
                //c.TaktTimeDate.ToString("MMMM yyyy").ToLower().Contains(param.sSearch.ToLower())
                );
            }
            else
            {
                filteredStation = taktTime;

            }

            var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);

            Expression<Func<ManufacturingInformationSystem.Entities.Model.TaktTime, DateTime>> orderingFunction = (c =>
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
            List<TaktTimeListDTO> result = new List<TaktTimeListDTO>();
            foreach (var g in groupedResult)
            {
                var res = new TaktTimeListDTO
                {
                    MonthYearDateTime = g.FirstOrDefault().TaktTimeDate,
                    MonthYear = g.FirstOrDefault().TaktTimeDate.ToString("MMMM yyyy")
                };
                var HVTargetRow = g.Where(x => x.AndOnLocation.Name.ToLower() == "hv").FirstOrDefault();
                res.HVTaktTimeId = HVTargetRow == null ? Guid.Empty : HVTargetRow.Id;
                res.HVTarget = HVTargetRow == null ? 0 : HVTargetRow.Target;

                var LVTargetRow = g.Where(x => x.AndOnLocation.Name.ToLower() == "lv").FirstOrDefault();
                res.LVTaktTimeId = LVTargetRow == null ? Guid.Empty : LVTargetRow.Id;
                res.LVTarget = LVTargetRow == null ? 0 : LVTargetRow.Target;
                result.Add(res);
            }

            return Json(new
            {
                param.sEcho,
                iTotalDisplayRecords = result.Count(),
                aaData = result.ToList().OrderByDescending(x => x.MonthYearDateTime),
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [CustomAuthorize(Module = "ProductionStatusModule")]
        public JsonResult CreateTaktTime(TaktTimeCreateDTO model)
        {
            var result = new ValidationDTO();
            try
            {
                result = _taktTimeService.Create(model);
                if (result.Output)
                {
                    msgnotificationService.RefreshProductionStatusBoardData();
                }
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
        [CustomAuthorize(Module = "ProductionStatusModule")]
        public JsonResult UpdateTaktTime(TaktTimeEditDTO model)
        {
            var result = new ValidationDTO();
            try
            {
                result = _taktTimeService.Edit(model);
                if (result.Output)
                {
                    msgnotificationService.RefreshProductionStatusBoardData();
                }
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
        [CustomAuthorize(Module = "ProductionStatusModule")]
        public ActionResult Edit(Guid hvLineAndonLocationId, Guid lvLineAndonLocationId)
        {
            var hvLinequery = this._taktTimeService.GetById(hvLineAndonLocationId);
            var lvLinequery = this._taktTimeService.GetById(lvLineAndonLocationId);
            var taktTimeYear = Convert.ToInt32(ConfigurationManager.AppSettings["TaktTimeYear"]);
            var yearList = new List<SelectListItem>();
            for (int i = DateTime.Today.Year; i <= taktTimeYear; i++)
            {
                var year = new SelectListItem
                {
                    Value = i.ToString(),
                    Text = i.ToString(),
                    Selected = (i == hvLinequery.TaktTimeDate.Year) ? true : false
                };
                yearList.Add(year);
            }
            var Months = (Enum.GetValues(typeof(MonthEnum)).Cast<int>().Select(e => new SelectListItem() { Text = Enum.GetName(typeof(MonthEnum), e), Value = e.ToString(), Selected = (e == hvLinequery.TaktTimeDate.Month) ? true : false })).ToList();
            var result = new TaktTimeEditDTO
            {
                ShiftDuration = hvLinequery.ShiftDuration,
                ProductionDays = hvLinequery.ProductionDays,
                HVLineTaktTimeId = hvLinequery.Id,
                LVLineTaktTimeId = lvLinequery.Id,
                HVLineTarget = hvLinequery.Target,
                LVLineTarget = lvLinequery.Target,
                Month = hvLinequery.TaktTimeDate.Month,
                Year = hvLinequery.TaktTimeDate.Year,
                HVRate = hvLinequery.Rate,
                LVRate = lvLinequery.Rate,
                HVLineStopGoal = hvLinequery.LineStopGoal,
                LVLineStopGoal = lvLinequery.LineStopGoal,
                Months = Months,
                Years = yearList
            };
            return View("_editTaktTime", result);
        }

        [CustomAuthorize(Module = "ProductionStatusModule")]
        public JsonResult Delete(Guid hvTaktTimeid, Guid lvTaktTimeid)
        {
            try
            {
                var result = this._taktTimeService.Delete(hvTaktTimeid, lvTaktTimeid);
                if (result.Output)
                {
                    msgnotificationService.RefreshProductionStatusBoardData();
                }
                return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}