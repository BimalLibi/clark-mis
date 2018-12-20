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
    public class TruckFamilyQuestionManagementController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IStationService _stationService;
        private readonly IProcessingStageService _processingStageService;
        private readonly IQAQuestionCategoryService _qaQuestionCategoryService;
        private readonly IQAQuestionSeverityService _qaQuestionSeverityService;
        private readonly IQuestionTypeService _questionTypeService;
        private readonly IPickListTypeService _pickListType;
        private readonly ITruckFamilyQuestionManagementService _truckFamilyQuestionManagementService;
        public TruckFamilyQuestionManagementController(IAuthenticationHelper authenticationHelper,
            IStationService stationService,
            IQAQuestionCategoryService qaQuestionCategoryService,
            IQAQuestionSeverityService qaQuestionSeverityService,
            IQuestionTypeService questionTypeService,
            IPickListTypeService pickListType,
            ITruckFamilyQuestionManagementService truckFamilyQuestionManagementService,
            IProcessingStageService processingStageService)
        {
            _authenticationHelper = authenticationHelper;
            _stationService = stationService;
            _processingStageService = processingStageService;
            _qaQuestionCategoryService = qaQuestionCategoryService;
            _qaQuestionSeverityService = qaQuestionSeverityService;
            _questionTypeService = questionTypeService;
            _truckFamilyQuestionManagementService = truckFamilyQuestionManagementService;
            _pickListType = pickListType;
        }
        //
        // GET: /Station/
        [CustomAuthorize(Module = "StationManagement")]
        public ActionResult Index()
        {
            ViewBag.Title = "Station";
            return View();
        }

        [HttpGet]
        [CustomAuthorize(Module = "StationManagement")]
        public JsonResult GetAllStation(jQueryDataTableParamModel param)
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
                sortColumnIndex == 1 ? c.Name : c.Name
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
                IsActive = c.IsActive,
                Barcode=c.BarCode,
                MainStation=c.ProcessingStage.Caption
            });
            return Json(new
            {
                param.sEcho,
                iTotalRecords = station.Count(),
                iTotalDisplayRecords = filteredStation.Count(),
                aaData = result.ToList(),
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        [CustomAuthorize(Module = "StationManagement")]
        public ActionResult Create(Guid id)
        {
            TruckFamilyQualityModuleQuestion obj = new TruckFamilyQualityModuleQuestion();
            ViewBag.QuestionSetId = id;
            ViewBag.QuestionCategory = new SelectList(_qaQuestionCategoryService.GetAllQAQuestionCategory().OrderBy(x => x.Name), "Id", "Name");
            ViewBag.QuestionSeverity = new SelectList(_qaQuestionSeverityService.GetAllQAQuestionSeverity().OrderBy(x => x.Name), "Id", "Name");
            ViewBag.questionType = new SelectList(_questionTypeService.GetAllQAQuestionType().OrderBy(x => x.Name), "Id", "Name");
            ViewBag.picklistType = new SelectList(_pickListType.GetAllCategory().OrderBy(x => x.Name), "Id", "Name");
            return View("Form",obj);
        }

        [HttpGet]
        [CustomAuthorize(Module = "StationManagement")]
        public ActionResult Edit(Guid id)
        {
            var query = this._stationService.GetById(id);
            ViewBag.ProcessingStage = new SelectList(_processingStageService.GetAllProcessingStage().OrderBy(x => x.Name), "Id", "Caption");
            ViewBag.Title = "Station";
            ViewBag.Title = "Edit Station";
            return View("Form", query);
        }

        [HttpPost]
        [CustomAuthorize(Module = "StationManagement")]
        public JsonResult Save(TruckFamilyQualityModuleQuestion model)
        {
            var result = new ValidationDTO();
            //if (!ModelState.IsValid)
            //{
                
            //    result.Message = "Please enter all the required(*) fields.";
            //    return Json(new { success = false, message = result.Message }, JsonRequestBehavior.AllowGet);
            //}
            try
            {
                if (model.Id == Guid.Empty)
                {
                    result = _truckFamilyQuestionManagementService.Create(model);
                }
                else
                {
                    result = _truckFamilyQuestionManagementService.Edit(model);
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
                return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
	}
}