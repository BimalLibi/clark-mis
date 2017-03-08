using ManufacturingInformationSystem.Entities.Model;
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
    public class ProjectSheetScheduleController : Controller
    {

        #region Initialization


        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IProjectSheetScheduleService _projectSheetScheduleService;
        private readonly IProjectSheetService _projectSheetService;


        public ProjectSheetScheduleController(IAuthenticationHelper authenticationHelper,
            IProjectSheetScheduleService projectSheetScheduleService,
            IProjectSheetService projectSheetService)
        {
            this._authenticationHelper = authenticationHelper;
            this._projectSheetScheduleService = projectSheetScheduleService;
            this._projectSheetService = projectSheetService;
        }

        #endregion
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult GetAllProjectsForSchedule(jQueryDataTableParamModel param)
        {
            var projectSheet = this._projectSheetService.GetAllProjectSheet().Where(x => x.SequenceNumber > 0 && x.CurrentStation.ProcessingStage.Name != "Completion Station");
            IQueryable<ProjectSheet> filteredProjectSheet=projectSheet;
            var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);
            Expression<Func<ProjectSheet, string>> orderingFunction = (c =>
                sortColumnIndex == 1 ? c.ProjectNumber.ToString() : c.ProjectNumber.ToString()
                );

            var sortDirection = Request["sSortDir_0"];

            if (sortDirection == "asc")
            {
                filteredProjectSheet = filteredProjectSheet.OrderBy(orderingFunction).AsQueryable();
            }
            else
            {
                filteredProjectSheet = filteredProjectSheet.OrderByDescending(orderingFunction).AsQueryable();
            }

            var displayedProjectSheetList = filteredProjectSheet.Skip(param.iDisplayStart).Take(param.iDisplayLength == 0 ? 10 : param.iDisplayLength).ToList();

            var result = displayedProjectSheetList.Select(c => new
            {
                Id = c.Id,
                SequenceNumber = c.SequenceNumber,
                c.ProjectNumber,
                c.PlannedSetDate,
                c.PlannedOfflineDate
            });
            return Json(new
            {
                param.sEcho,
                iTotalRecords = projectSheet.Count(),
                iTotalDisplayRecords = filteredProjectSheet.Count(),
                aaData = result,
            }, JsonRequestBehavior.AllowGet);
            return View();
        }
    }
}