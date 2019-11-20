using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    public class ProductionStatusBoardController : Controller
    {
        private readonly ITaktTimeService _taktTimeService;
        private readonly ILineStopGoalService _lineStopGoalService;
        public ProductionStatusBoardController(
            ITaktTimeService taktTimeService,
            ILineStopGoalService lineStopGoalService
            )
        {
            _taktTimeService = taktTimeService;
            _lineStopGoalService = lineStopGoalService;
        }
        // GET: ProductionStatusBoard
        public ActionResult Index(string line)
        {
            if (line != "hvline" && line != "lvline")
            {
                ViewBag.Message = "Invalid Request.";
                return View();
            }
            else
            {
                ViewBag.Line = line;
                ViewBag.TodayDate = DateTime.Today.ToString("MMMM dd, yyyy");
                return View();
            }
        }

        public JsonResult TodayGoal(string line)
        {
            if(line != "hvline" && line != "lvline")
            {
                return Json(new { success = false, Data = "", Message = "Invalid Request." }, JsonRequestBehavior.AllowGet);
            }
            return Json(new { success = true, Data = new { Goal = 1, RunRate = 0, Actual = 0 }, Message = "" }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult MonthGoal(string line)
        {
            if (line != "hvline" && line != "lvline")
            {
                return Json(new { success = false, Data = "", Message = "Invalid Request." }, JsonRequestBehavior.AllowGet);
            }
            return Json(new { success = true, Data = new { Goal = 21, RunRate = 6, MTDActual = 6 }, Message = "" }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult TaktTime(string line)
        {
            if (line != "hvline" && line != "lvline")
            {
                return Json(new { success = false, Data = "", Message = "Invalid Request." }, JsonRequestBehavior.AllowGet);
            }
            var lineType = (line == "hvline") ? "hv" : "lv";
            var thisMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var mthTarget = _taktTimeService.GetAllTaktTime().Where(t => DbFunctions.TruncateTime(t.TaktTimeDate) == thisMonth && t.AndOnLocation.Name == lineType).FirstOrDefault();
            var aveMTD = _taktTimeService.GetAllTaktTime().Where(t=> t.AndOnLocation.Name == lineType).Average(t => t.Target);
            return Json(new { success = true, Data = new {
                MthTarget = (mthTarget == null) ? "" : (mthTarget.Target.ToString() + " min"),
                Yesterday = "",
                AveMTD = (aveMTD == 0) ? "" : (aveMTD.ToString() + " min")
            }, Message = "" }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult LineStop(string line)
        {
            if (line != "hvline" && line != "lvline")
            {
                return Json(new { success = false, Data = "", Message = "Invalid Request." }, JsonRequestBehavior.AllowGet);
            }
            var lineType = (line == "hvline") ? "hv" : "lv";
            var dailyGoal = _lineStopGoalService.GetAllLineStopGoal().Where(t => DbFunctions.TruncateTime(t.TaktTimeDate) == DbFunctions.TruncateTime(DateTime.Now) && t.AndOnLocation.Name == lineType).FirstOrDefault();
            var aveMTD = _lineStopGoalService.GetAllLineStopGoal().Where(t => t.AndOnLocation.Name == lineType).Average(t => t.Target);
            return Json(new { success = true, Data = new {
                DailyGoal = (dailyGoal == null) ? "" : (dailyGoal.Target.ToString() + " min"),
                Yesterday = "",
                AveMTD = (aveMTD == 0) ? "" : (aveMTD.ToString() + " min")
            }, Message = "" }, JsonRequestBehavior.AllowGet);
        }
    }
}