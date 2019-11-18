using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.UI.Models;
using Service.Pattern.Service.TaktTime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    public class TaktTimeController : Controller
    {
        private readonly ITaktTimeService _taktTimeService;
        public TaktTimeController(
            ITaktTimeService taktTimeService
            )
        {
            _taktTimeService = taktTimeService;
        }

        public ActionResult Index()
        {
            ViewBag.Title = "";
            var monthList = new List<object>
            {
                new {value=1,text=1},
                new {value=2,text=2},
                new {value=3,text=3},
                new {value=4,text=4},
                new {value=5,text=5},
                new {value=6,text=6},
                new {value=7,text=7},
                new {value=8,text=8},
                new {value=9,text=9},
                new {value=10,text=10},
                new {value=11,text=11},
                new {value=12,text=12}
            };
            var yearList = new List<object>
            {
                new {value=2019,text=2019},
                new {value=2019,text=2019},
                new {value=2019,text=2019},
                new {value=2019,text=2019},
                new {value=2019,text=2019},
                new {value=2019,text=2019},
                new {value=2019,text=2019},
                new {value=2019,text=2019},
                new {value=2019,text=2019},
                new {value=2019,text=2019}
            };
            ViewBag.Month = new SelectList(monthList, "value", "text");
            ViewBag.Year = new SelectList(yearList, "value", "text");
            return View();
        }
        [HttpGet]
        public JsonResult GetAllTaktTime(jQueryDataTableParamModel param)
        {
            var taktTime = this._taktTimeService.GetAllTaktTime();
            IQueryable<ManufacturingInformationSystem.Entities.Model.TaktTime> filteredStation;
            if (!string.IsNullOrEmpty(param.sSearch))
            {
                filteredStation = taktTime.Where(c => c.AndOnLocation.Name.ToLower().Contains(param.sSearch.ToLower()));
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
                    MonthYear = g.FirstOrDefault().TaktTimeDate.ToString("MMMM yyyy")
                };
                var HVTargetRow = g.Where(x => x.AndOnLocation.Name.ToLower() == "hv").FirstOrDefault();
                res.HVTaktTimeId = HVTargetRow==null? Guid.Empty: HVTargetRow.Id;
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
                aaData = result.ToList(),
            }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult Create(Guid id)
        {
            return View();
        }

    }
}