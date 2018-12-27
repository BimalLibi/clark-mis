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
        private readonly ITruckModelService _truckModelService;
        public TruckFamilyQuestionManagementController(IAuthenticationHelper authenticationHelper,
            IStationService stationService,
            IQAQuestionCategoryService qaQuestionCategoryService,
            IQAQuestionSeverityService qaQuestionSeverityService,
            IQuestionTypeService questionTypeService,
            IPickListTypeService pickListType,
            ITruckModelService truckModelService,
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
            _truckModelService = truckModelService;
        }

        // GET: /
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public ActionResult Index()
        {
            ViewBag.Title = "Station";
            return View();
        }

        [HttpGet]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public JsonResult GetAllQuestion(jQueryDataTableParamModel param, Guid truckFamilyQualityModuleQuestionSetId)
        {
            var question = this._truckFamilyQuestionManagementService.GetAllQuestion()
                .Where(c=>c.TruckFamilyQualityModuleQuestionSetId == truckFamilyQualityModuleQuestionSetId);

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
                Id=c.Id,
                Question = c.Question
                //Sequence=c.SequenceNumber
                
            });
            return Json(new
            {
                param.sEcho,
                //iTotalRecords = station.Count(),
                iTotalDisplayRecords = filteredStation.Count(),
                aaData = result.ToList(),
            }, JsonRequestBehavior.AllowGet);
        }

        // [HttpPost]
        [AcceptVerbs(HttpVerbs.Post)]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public JsonResult UpdateOrder(QAQuestionListDTO model, Guid questionSetId)
        {
            var result = new ValidationDTO();
            if (!ModelState.IsValid)
            {
                result.Message = "Empty Records cannot be reordered.";
                return Json(new { success = false, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            try
            {

                result = _truckFamilyQuestionManagementService.EditReorder(model,questionSetId);
                return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public ActionResult Create(Guid id)
        {
            QuestionDTO obj = new QuestionDTO();
            var familyModule = this._truckFamilyQuestionManagementService.GetFamilyModule(id).ToList();

            string truckFamily = familyModule[0].TruckFamily.ToString().Trim();
            var data = _truckModelService.GetAllTruckModel().Where(x => x.TruckFamilyName == truckFamily).ToList();
            ViewBag.truckModels = new SelectList(data, "Id", "Name");

            ViewBag.QuestionSetId = id;
            ViewBag.TruckFamilyName = familyModule[0].TruckFamily;
            ViewBag.ModuleName = familyModule[0].ModuleName;
            ViewBag.QuestionCategory = new SelectList(_qaQuestionCategoryService.GetAllQAQuestionCategory().OrderBy(x => x.Name), "Id", "Name");
            ViewBag.QuestionSeverity = new SelectList(_qaQuestionSeverityService.GetAllQAQuestionSeverity().OrderBy(x => x.Name), "Id", "Name");
            ViewBag.questionType = new SelectList(_questionTypeService.GetAllQAQuestionType().OrderBy(x => x.Name), "Id", "Name");
            ViewBag.picklistType = new SelectList(_pickListType.GetAllCategory().OrderBy(x => x.Name), "Id", "Name");
            
            return View("Form",obj);
        }

        [HttpGet]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public ActionResult Edit(Guid questionId, Guid questionSetId)
        {
            var query = this._truckFamilyQuestionManagementService.GetById(questionId);
            ViewBag.QuestionId = questionId;
            ViewBag.QuestionCategory = new SelectList(_qaQuestionCategoryService.GetAllQAQuestionCategory().OrderBy(x => x.Name), "Id", "Name");
            ViewBag.QuestionSeverity = new SelectList(_qaQuestionSeverityService.GetAllQAQuestionSeverity().OrderBy(x => x.Name), "Id", "Name");
            ViewBag.questionType = new SelectList(_questionTypeService.GetAllQAQuestionType().OrderBy(x => x.Name), "Id", "Name");
            ViewBag.picklistType = new SelectList(_pickListType.GetAllCategory().OrderBy(x => x.Name), "Id", "Name");
            return View("subForm", query);
        }

        [HttpGet]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public ActionResult IsRangePerModel(Guid questionSetId)
        {
            QuestionDTO obj = new QuestionDTO();
            var familyModule = this._truckFamilyQuestionManagementService.GetFamilyModule(questionSetId).ToList();
            //ViewBag.rangeChecked = "checked";
            string truckFamily = familyModule[0].TruckFamily.ToString().Trim();
            var data = _truckModelService.GetAllTruckModel().Where(x => x.TruckFamilyName == truckFamily).ToList();
            ViewBag.truckModels = new SelectList(data, "Id", "Name");
            ViewBag.QuestionCategory = new SelectList(_qaQuestionCategoryService.GetAllQAQuestionCategory().OrderBy(x => x.Name), "Id", "Name");
            ViewBag.QuestionSeverity = new SelectList(_qaQuestionSeverityService.GetAllQAQuestionSeverity().OrderBy(x => x.Name), "Id", "Name");
            ViewBag.questionType = new SelectList(_questionTypeService.GetAllQAQuestionType().OrderBy(x => x.Name), "Id", "Name");
            ViewBag.picklistType = new SelectList(_pickListType.GetAllCategory().OrderBy(x => x.Name), "Id", "Name");
            return View("perModelRange", obj);
        }


        [HttpGet]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public ActionResult AllModelRange(Guid questionSetId)
        {
            QuestionDTO obj = new QuestionDTO();
            var familyModule = this._truckFamilyQuestionManagementService.GetFamilyModule(questionSetId).ToList();
            string truckFamily = familyModule[0].TruckFamily.ToString().Trim();
            var data = _truckModelService.GetAllTruckModel().Where(x => x.TruckFamilyName == truckFamily).ToList();
            ViewBag.truckModels = new SelectList(data, "Id", "Name");
            ViewBag.QuestionCategory = new SelectList(_qaQuestionCategoryService.GetAllQAQuestionCategory().OrderBy(x => x.Name), "Id", "Name");
            ViewBag.QuestionSeverity = new SelectList(_qaQuestionSeverityService.GetAllQAQuestionSeverity().OrderBy(x => x.Name), "Id", "Name");
            ViewBag.questionType = new SelectList(_questionTypeService.GetAllQAQuestionType().OrderBy(x => x.Name), "Id", "Name");
            ViewBag.picklistType = new SelectList(_pickListType.GetAllCategory().OrderBy(x => x.Name), "Id", "Name");
            return View("allModelRange", obj);
        }


        [HttpPost]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public JsonResult Save(QuestionDTO model)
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

        [CustomAuthorize(Module = "QAQuestionManagement")]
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