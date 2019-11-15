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
            //var question = this._taktTimeService.GetAllTaktTime()
            //    .Where(c => c.TruckFamilyQualityModuleQuestionSetId == taktTimeId);

            //IQueryable<object> filteredStation;
            //if (!string.IsNullOrEmpty(param.sSearch))
            //{
            //    filteredStation = question.Where(c => c.Question.ToLower().Contains(param.sSearch.ToLower()));
            //}
            //else
            //{
            //    filteredStation = question;

            //}

            //var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);

            //Expression<Func<object, int>> orderingFunction = (c =>
            //    sortColumnIndex == 1 ? c.SequenceNumber : c.SequenceNumber
            //    );

            //var sortDirection = Request["sSortDir_0"];

            //if (sortDirection == "asc")
            //{
            //    filteredStation = filteredStation.OrderBy(orderingFunction).AsQueryable();
            //}
            //else
            //{
            //    filteredStation = filteredStation.OrderByDescending(orderingFunction).AsQueryable();
            //}

            ////var displayedTruckModelList = filteredStation.Skip(param.iDisplayStart).Take(param.iDisplayLength == 0 ? 10 : param.iDisplayLength).ToList();

            //var result = filteredStation.Select(c => new
            //{
            //    Id = c.Id,
            //    Question = c.Question,
            //    HasBeenReferenced = c.ProjectSheetQualityModuleDetails.Any(),
            //    IsActive = c.IsActive,
            //    Sequence = c.SequenceNumber

            //});
            var result = new List<object>()
            {
                new { Id = 1, MonthYear = DateTime.Now.ToString("MMMM yyyy"), HVTarget = 1, LVTarget = 2 },
                new { Id = 1, MonthYear = DateTime.Now.ToString("MMMM yyyy"), HVTarget = 1, LVTarget = 2 },
                new { Id = 1, MonthYear = DateTime.Now.ToString("MMMM yyyy"), HVTarget = 1, LVTarget = 2 },
                new { Id = 1, MonthYear = DateTime.Now.ToString("MMMM yyyy"), HVTarget = 1, LVTarget = 2 },
                new { Id = 1, MonthYear = DateTime.Now.ToString("MMMM yyyy"), HVTarget = 1, LVTarget = 2 }
            };
            return Json(new
            {
                param.sEcho,
                //iTotalRecords = station.Count(),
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