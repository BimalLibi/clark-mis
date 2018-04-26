using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.UI.CustomAttribute;
using ManufacturingInformationSystem.UI.Models;
using Repository.Pattern.Infrastructure.Core;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    [Authorize]
    public class SequenceMigrationController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly ISequenceMigrationService _sequenceMigrationService;

        public SequenceMigrationController(
            IAuthenticationHelper authenticationHelper,
            ISequenceMigrationService sequenceMigrationService
        )
        {
            _authenticationHelper = authenticationHelper;
            this._sequenceMigrationService = sequenceMigrationService;
        }

        public ActionResult ConfirmResequence()
        {
            return View();
        }

        public JsonResult Resequence()
        {
            var result = new ValidationDTO();
            var model = new SequenceMigration
            {
                Id = Guid.NewGuid(),
                MigrationDoneBy = this._authenticationHelper.LoggedInUserID,
                MigrationDoneDate = DateTime.Now,
                MigrationForYear = DateTime.Now.Date
            };
            result = _sequenceMigrationService.Resequence(model);
            //return View(result);
            return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);

            #region Sequence Migration Check for Current Year
            //if(!_sequenceMigrationService.CheckSequenceMigrationExist())
            //{
            //    var model = new SequenceMigration
            //    {
            //        Id = Guid.NewGuid(),
            //        MigrationDoneBy = this._authenticationHelper.LoggedInUserID,
            //        MigrationDoneDate = DateTime.Now,
            //        MigrationForYear = DateTime.Now.Date
            //    };
            //    result = _sequenceMigrationService.Resequence(model);
            //    return View(result);
            //    //return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
            //} 
            //else
            //{
            //    result.Output = false;
            //    result.Message = "Sequence Migration has already been applied for current year.";
            //    return View(result);
            //    //return Json(new { success = false, message = "Sequence Migration has already been applied for current year." }, JsonRequestBehavior.AllowGet);
            //}
            #endregion Sequence Migration Check for Current Year
        }

    }
}