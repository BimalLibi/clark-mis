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
    public class MasterController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IAndOnBulbService _andOnBulbService;
        private readonly ICommonService _commonService;

        public MasterController(IAuthenticationHelper authenticationHelper,
            IAndOnBulbService andOnBulbService, ICommonService commonService)
        {
            _authenticationHelper = authenticationHelper;
            _andOnBulbService = andOnBulbService;
            _commonService = commonService;
        }

        public ActionResult Index()
        {
            return View(_commonService.IsStartShift());
        }

        public JsonResult SynchronizeBulb()
        {
            var data = _andOnBulbService.TurnOffOnAllBulb(BulbAction.TurnOn);
            return Json(new { success = data }, JsonRequestBehavior.AllowGet);
        }
    }
}