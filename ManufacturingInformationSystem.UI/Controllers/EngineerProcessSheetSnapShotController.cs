using Repository.Pattern.Infrastructure.Core;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    public class EngineerProcessSheetSnapShotController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IEngineerProjectSheetDetailService _engineerProjectSheetDetailService;
        private readonly IProjectSheetService _projectSheetService;
        public EngineerProcessSheetSnapShotController(IAuthenticationHelper authenticationHelper,
            IEngineerProjectSheetDetailService engineerProjectSheetDetailService,
            IProjectSheetService projectSheetService)
        {
            _authenticationHelper = authenticationHelper;
            _engineerProjectSheetDetailService = engineerProjectSheetDetailService;
            _projectSheetService = projectSheetService;
        }
        //
        // GET: /EngineerProcessSheetSnapShot/
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult GetVariantOptionsByProjectSheet(string projectSheetId)
        {
            var data = _engineerProjectSheetDetailService.GetRelevantVariantOptionByProjectSheet(projectSheetId);
            return View("_VariantOptions", data);
        }
        public ActionResult GetCBOMByProjectSheet(string projectSheetId)
        {
            var data = _engineerProjectSheetDetailService.GetRelevantCBOMByProjectSheet(projectSheetId);
            return View("_CBOM", data);
        }
        public ActionResult GetPickListByProjectSheet(string projectSheetId)
        {
            var data = _engineerProjectSheetDetailService.GetRelevantPickListByProjectSheet(projectSheetId);
            return View("_PickList", data);
        }

        public ActionResult GetDataByProjectNumber(string projectNumber)
        {
            var data = _projectSheetService.GetAllProjectSheet().Where(q => q.ProjectNumber == projectNumber).ToList();

            return View("_SearchData", data);
        }
	}
}