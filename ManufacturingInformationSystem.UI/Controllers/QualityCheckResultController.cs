using ManufacturingInformationSystem.UI.CustomAttribute;
using ManufacturingInformationSystem.UI.Models;
using ManufacturingInformationSystem.Entities.DTOModel;
using Repository.Identity;
using Repository.Pattern.Infrastructure.Core;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using ManufacturingInformationSystem.Entities.Model;

namespace ManufacturingInformationSystem.UI.Controllers
{
    //[Authorize]
    public class QualityCheckResultController : Controller
    {
        private readonly ICommonService _commonService;

        public QualityCheckResultController(
            ICommonService commonService)
        {
            _commonService = commonService;
        }

        [HttpGet]
        public JsonResult GetQualityCheckResults()
        {

            var result = this._commonService.GetQualityCheckResults().ToList();
            //return qualityResultChecklists;

            //return this._commonService.GetQualityCheckResults().ToList();

            return Json(new
            {
                data = result,
            }, JsonRequestBehavior.AllowGet);
        }

    }
}