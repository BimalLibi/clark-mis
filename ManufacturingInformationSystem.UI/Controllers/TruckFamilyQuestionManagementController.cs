using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.UI.CustomAttribute;
using ManufacturingInformationSystem.Data;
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
        private readonly ITruckFamilyQuestionSetManagementService _truckFamilyQuestionSetManagementService;
        public TruckFamilyQuestionManagementController(IAuthenticationHelper authenticationHelper,
            IStationService stationService,
            IQAQuestionCategoryService qaQuestionCategoryService,
            IQAQuestionSeverityService qaQuestionSeverityService,
            IQuestionTypeService questionTypeService,
            IPickListTypeService pickListType,
            ITruckFamilyQuestionManagementService truckFamilyQuestionManagementService,
            ITruckFamilyQuestionSetManagementService truckFamilyQuestionSetManagementService,
            IProcessingStageService processingStageService)
        {
            _authenticationHelper = authenticationHelper;
            _stationService = stationService;
            _processingStageService = processingStageService;
            _qaQuestionCategoryService = qaQuestionCategoryService;
            _qaQuestionSeverityService = qaQuestionSeverityService;
            _questionTypeService = questionTypeService;
            _truckFamilyQuestionManagementService = truckFamilyQuestionManagementService;
            _truckFamilyQuestionSetManagementService = truckFamilyQuestionSetManagementService;
            _pickListType = pickListType;
        }

        // GET: /Station/
        [CustomAuthorize(Module = "StationManagement")]
        public ActionResult Index()
        {
            ViewBag.Title = "Station";
            return View();
        }

        [HttpGet]
        [CustomAuthorize(Module = "StationManagement")]
        public JsonResult GetAllQuestion(jQueryDataTableParamModel param, Guid truckFamilyQualityModuleQuestionSetId)
        {
            var question = this._truckFamilyQuestionManagementService.GetAllQuestion().Where(c=>c.TruckFamilyQualityModuleQuestionSetId == truckFamilyQualityModuleQuestionSetId);

            IQueryable<TruckFamilyQualityModuleQuestion> filteredStation;
            if (!string.IsNullOrEmpty(param.sSearch))
            {
                filteredStation = question.Where(c => c.Question.ToLower().Contains(param.sSearch.ToLower()));
            }
            else
            {
                filteredStation = question;

            }

            var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);

            Expression<Func<TruckFamilyQualityModuleQuestion, int>> orderingFunction = (c =>
                sortColumnIndex == 1 ? c.SequenceNumber : c.SequenceNumber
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

            //var displayedTruckModelList = filteredStation.Skip(param.iDisplayStart).Take(param.iDisplayLength == 0 ? 10 : param.iDisplayLength).ToList();

            var result = filteredStation.Select(c => new
            {
                Question = c.Question
               
                
            });
            return Json(new
            {
                param.sEcho,
                //iTotalRecords = station.Count(),
                iTotalDisplayRecords = filteredStation.Count(),
                aaData = result.ToList(),
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        [CustomAuthorize(Module = "StationManagement")]
        public ActionResult Create(Guid id)
        {
            TruckFamilyQualityModuleQuestion obj = new TruckFamilyQualityModuleQuestion();
            ApplicationDBContext dbc = new ApplicationDBContext();
            var moduleName = (from truckModelQuestionSet in dbc.TruckFamilyQualityModuleQuestionSet
                              join qualityModule in dbc.QualityModule
                              on truckModelQuestionSet.QualityModuleId equals qualityModule.Id
                              where truckModelQuestionSet.Id == id
                              select qualityModule.Name).ToList();

            var TruckFamilyName = (from truckModelQuestionSet in dbc.TruckFamilyQualityModuleQuestionSet
                              join qualityModule in dbc.QualityModule
                              on truckModelQuestionSet.QualityModuleId equals qualityModule.Id
                              where truckModelQuestionSet.Id == id
                              select truckModelQuestionSet.TruckFamily).ToList();

            ViewBag.QuestionSetId = id;
            ViewBag.ModuleName = moduleName[0].ToString();
            ViewBag.TruckFamilyName = TruckFamilyName[0].ToString();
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