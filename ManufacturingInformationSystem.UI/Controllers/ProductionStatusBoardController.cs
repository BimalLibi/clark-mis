using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    public class ProductionStatusBoardController : Controller
    {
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
            return Json(new { success = true, Data = new { MthTarget = "215 min", Yesterday = "322 min", AveMTD = "305 min" }, Message = "" }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult LineStop(string line)
        {
            if (line != "hvline" && line != "lvline")
            {
                return Json(new { success = false, Data = "", Message = "Invalid Request." }, JsonRequestBehavior.AllowGet);
            }
            return Json(new { success = true, Data = new { DailyGoal = "<30 min", Yesterday = "19 min", AveMTD = "4.1 min" }, Message = "" }, JsonRequestBehavior.AllowGet);
        }
    }
}