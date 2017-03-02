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
    public class StationController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IStationService _stationService;
        private readonly IProcessingStageService _processingStageService;

        public StationController(IAuthenticationHelper authenticationHelper,
            IStationService stationService,
            IProcessingStageService processingStageService)
        {
            _authenticationHelper = authenticationHelper;
            _stationService = stationService;
            _processingStageService = processingStageService;
        }
        //
        // GET: /Station/
        //[CustomAuthorize(Module = "StationManagement")]
        public ActionResult Index()
        {
            ViewBag.Title = "Station";
            return View();
        }

        [HttpGet]
        //[CustomAuthorize(Module = "StationManagement")]
        public JsonResult GetAllTruckModels(jQueryDataTableParamModel param)
        {
            var station = this._stationService.GetAllStation();
            IQueryable<Station> filteredStation;
            if (!string.IsNullOrEmpty(param.sSearch))
            {
                filteredStation = station.Where(c => c.Name.ToLower().Contains(param.sSearch.ToLower()) ||
                             c.Caption.ToLower().Contains(param.sSearch.ToLower())
                         );
            }
            else
            {
                filteredStation = station;
            }

            var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);

            Expression<Func<Station, string>> orderingFunction = (c =>
                sortColumnIndex == 1 ? c.Name : c.Caption
                );

            var sortDirection = Request["sSortDir_0"];

            if (sortDirection == "asc")
            {
                filteredStation = filteredStation.OrderBy(orderingFunction).AsQueryable();
            }
            else
            {
                filteredStation = filteredStation.OrderByDescending(orderingFunction).AsQueryable();
            }

            var displayedTruckModelList = filteredStation.Skip(param.iDisplayStart).Take(param.iDisplayLength == 0 ? 10 : param.iDisplayLength).ToList();

            var result = displayedTruckModelList.Select(c => new
            {
                Id = c.Id,
                Name = c.Name,
                Caption = c.Caption,
                IsActive = c.IsActive
            });
            return Json(new
            {
                param.sEcho,
                iTotalRecords = station.Count(),
                iTotalDisplayRecords = filteredStation.Count(),
                aaData = result,
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
       // [CustomAuthorize(Module = "StationManagement")]
        public ActionResult Create()
        {
            Station obj = new Station();
            ViewBag.ProcessingStage = new SelectList(_processingStageService.GetAllProcessingStage(), "Id", "Caption");
            ViewBag.Title = "Station";
            return View("Form", obj);
        }

        [HttpGet]
        //[CustomAuthorize(Module = "StationManagement")]
        public ActionResult Edit(Guid id)
        {
            var query = this._stationService.GetById(id);
            ViewBag.Title = "Edit Station";
            return View("Form", query);
        }

        [HttpPost]
        //[CustomAuthorize(Module = "StationManagement")]
        public JsonResult Save(Station model)
        {
            var result = new ValidationDTO();
            if (!ModelState.IsValid)
            {
                result.Message = "Please enter all the required(*) fields.";
                return Json(new { success = false, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            try
            {
                if (model.Id == Guid.Empty)
                {
                    result = _stationService.Create(model);
                }
                else
                {
                    result = _stationService.Edit(model);
                }
                return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }



        [CustomAuthorize(Module = "StationManagement")]
        public JsonResult Delete(Guid Id)
        {
            try
            {
                var result = _stationService.Delete(Id);
                return Json(new { success = true, message = "Delete successful" }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
	}
}