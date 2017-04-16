using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    [Authorize]
    public class ExcelMigrationController : Controller
    {
        #region Initialization

        private readonly IProjectSheetService _projectSheetService;
        public ExcelMigrationController(IProjectSheetService projectSheetService)
        {
            this._projectSheetService = projectSheetService;
        }
        #endregion
        //
        // GET: /ExcelMigration/
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult InitiateMigration()
        {
            try
            {
                var result = _projectSheetService.ImportProjectSheetDataFromExcel();
                if (result)
                {
                    return Json(new { success = true, message = "Project migrated successfully" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, message = "Migration Failed" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = true, message = ex.ToString() }, JsonRequestBehavior.AllowGet);

            }
        }

    }
}