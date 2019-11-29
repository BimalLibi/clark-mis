using Newtonsoft.Json;
using Service.Pattern.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    public class LogBroadCastController : Controller
    {
        [HttpPost]
        public JsonResult AddLog(string from,string type,string project)
        {
            try
            {
                Log.Info("BroadCast: " + JsonConvert.SerializeObject(new { date = DateTime.Now, brodcastFrom = from, type = type, project = project }));
                //var path = Server.MapPath("~/logs/");
                //System.IO.File.WriteAllText(path + "BroadCast-" + DateTime.Now.Ticks + ".txt",JsonConvert.SerializeObject(new {date=DateTime.Now,brodcastFrom=from,type=type,project=project}));
                return Json(new { success = true });
            }
            catch (Exception e)
            {
                return Json(new { success = false });
            }
        }

        public JsonResult AddRefreshLog(string type,string timeout)
        {
            try
            {
                Log.Info("BrowserRefreshLog: " + JsonConvert.SerializeObject(new { type = type, refreshtime = DateTime.Now, timeout = timeout }));
                //var path = Server.MapPath("~/logs/");
                //System.IO.File.WriteAllText(path + "BrowserRefreshLog-" + DateTime.Now.Ticks + ".txt",JsonConvert.SerializeObject(new {type=type,refreshtime=DateTime.Now,timeout=timeout}) );
                return Json(new { success = true });
            }
            catch (Exception e)
            {
                return Json(new { success = false });
            }
        }
	}
}