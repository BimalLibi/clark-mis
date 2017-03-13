using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    public class ProcessSheetSnapShotController : Controller
    {
        //
        // GET: /ProcessSheetSnapShot/
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Velocity()
        {
            return View("VelocityVue");
        }

        public ActionResult VelocityIndex()
        {
            return View("VelocityIndex");
        }
	}
}