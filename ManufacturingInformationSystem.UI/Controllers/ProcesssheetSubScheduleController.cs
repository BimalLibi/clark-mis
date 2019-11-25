using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    public class ProcessSheetSubScheduleController : Controller
    {
        // GET: SubSchedule
        public ActionResult Index()
        {
            ViewBag.Title = "SubSchedule";
            return View();
        }

        public JsonResult GetSubSchedules()
        {
            try
            {
                var result = "";
                return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                var path = Server.MapPath("~/logs/");
                System.IO.File.WriteAllText(path + "SubSchedules-" + DateTime.Now.Ticks + ".txt", ex.ToString());
                return Json(new { success = false, message = "The process cannot be continued because of error." }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}