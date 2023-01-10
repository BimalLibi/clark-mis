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
using System.Web.UI.WebControls;
using System.IO;
using System.Web.UI;
using System.Data;
using Service.Pattern.Utilities;
using System.Configuration;
using Service.Pattern.Service.TruckFamilyQuestionManagementFile;
using ManufacturingInformationSystem.Entities.Constants;

namespace ManufacturingInformationSystem.UI.Controllers
{
    [Authorize]
    public class TruckFamilyQuestionManagementController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IProcessingStageService _processingStageService;
        private readonly IQAQuestionCategoryService _qaQuestionCategoryService;
        private readonly IQAQuestionSeverityService _qaQuestionSeverityService;
        private readonly IQuestionTypeService _questionTypeService;
        private readonly IPickListTypeService _pickListType;
        private readonly ITruckFamilyQuestionManagementService _truckFamilyQuestionManagementService;
        private readonly ITruckFamilyQuestionSetManagementService _truckFamilyQuestionSetManagementService;
        private readonly ITruckFamilyQualityModuleQuestionRangeService _truckFamilyQualityModuleQuestionRangeService;
        private readonly ITruckModelService _truckModelService;
        private readonly IFileService _fileService;
        private readonly ITruckFamilyQuestionManagementFileService _truckFamilyQuestionManagementFileService;

        public TruckFamilyQuestionManagementController(IAuthenticationHelper authenticationHelper,
            IQAQuestionCategoryService qaQuestionCategoryService,
            IQAQuestionSeverityService qaQuestionSeverityService,
            IQuestionTypeService questionTypeService,
            IPickListTypeService pickListType,
            ITruckModelService truckModelService,
            ITruckFamilyQuestionManagementService truckFamilyQuestionManagementService,
            ITruckFamilyQuestionSetManagementService truckFamilyQuestionSetManagementService,
            ITruckFamilyQualityModuleQuestionRangeService truckFamilyQualityModuleQuestionRangeService,
            IProcessingStageService processingStageService, IFileService fileService, ITruckFamilyQuestionManagementFileService truckFamilyQuestionManagementFileService)
        {
            _authenticationHelper = authenticationHelper;
            _processingStageService = processingStageService;
            _qaQuestionCategoryService = qaQuestionCategoryService;
            _qaQuestionSeverityService = qaQuestionSeverityService;
            _questionTypeService = questionTypeService;
            _truckFamilyQuestionManagementService = truckFamilyQuestionManagementService;
            _truckFamilyQuestionSetManagementService = truckFamilyQuestionSetManagementService;
            _pickListType = pickListType;
            _truckModelService = truckModelService;
            _truckFamilyQualityModuleQuestionRangeService = truckFamilyQualityModuleQuestionRangeService;
            _fileService = fileService;
            _truckFamilyQuestionManagementFileService = truckFamilyQuestionManagementFileService;
        }

        // GET: /
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public ActionResult Index()
        {
            ViewBag.Title = "";
            return View();
        }

        [HttpGet]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public JsonResult GetAllQuestion(jQueryDataTableParamModel param, Guid truckFamilyQualityModuleQuestionSetId)
        {
            var question = this._truckFamilyQuestionManagementService.GetAllQuestion()
                .Where(c => c.TruckFamilyQualityModuleQuestionSetId == truckFamilyQualityModuleQuestionSetId);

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
                Id = c.Id,
                Question = c.Question,
                HasBeenReferenced = c.ProjectSheetQualityModuleDetails.Any(),
                IsActive = c.IsActive,
                Sequence = c.SequenceNumber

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
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public JsonResult GetAllRange(jQueryDataTableParamModel param, Guid questionId)
        {
            //var range = this._truckFamilyQualityModuleQuestionRangeService.GetAllRange()
            //    .Where(c => c.TruckFamilyQualityModuleQuestionId == questionId);

            var range = _truckFamilyQualityModuleQuestionRangeService.GetAllRange(questionId);

            IQueryable<QuestionRangeDTO> filteredStation;
            if (!string.IsNullOrEmpty(param.sSearch))
            {
                filteredStation = range;//.Where(c => c.Question.ToLower().Contains(param.sSearch.ToLower()));
            }
            else
            {
                filteredStation = range;

            }

            var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);

            Expression<Func<QuestionRangeDTO, bool>> orderingFunction = (c =>
                c.IsActiveRange
                );

            var sortDirection = Request["sSortDir_0"];


            filteredStation = filteredStation.OrderByDescending(orderingFunction).ThenByDescending(c => c.ModelName).AsQueryable();


            //var displayedTruckModelList = filteredStation.Skip(param.iDisplayStart).Take(param.iDisplayLength == 0 ? 10 : param.iDisplayLength).ToList();

            var result = filteredStation.Select(c => new
            {
                TruckModel = c.ModelName,
                UpperLimit = c.UpperLimit,
                LowerLimit = c.LowerLimit,
                IsActive = c.IsActiveRange
            }).ToList();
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
        public JsonResult UpdateOrder(QAQuestionListDTO model, List<Guid> ProjectSheetIds, Guid questionSetId)
        {
            var result = new ValidationDTO();
            if (!ModelState.IsValid)
            {
                result.Message = "Empty Records cannot be reordered.";
                return Json(new { success = false, message = result.Message }, JsonRequestBehavior.AllowGet);
            }

            try
            {
                if (ProjectSheetIds == null)
                {
                    ProjectSheetIds = new List<Guid>();
                }

                bool continueWithAnotherOperation = ProjectSheetIds.Any();
                result = _truckFamilyQuestionManagementService.EditReorder(model, questionSetId, continueWithAnotherOperation);

                if (continueWithAnotherOperation)
                {
                    var applyQuestionChangeToProjectsResult = this._truckFamilyQuestionManagementService.ApplyCurrentQuestionSetToProjects(
                        model.Items.Select(c => c.QuestionId).ToList(), ProjectSheetIds, "CHANGE_SEQUENCE", new List<TruckModelQuestionRangeDTO>(), null, 0);
                    result.Output = result.Output && applyQuestionChangeToProjectsResult.Output;
                    if (applyQuestionChangeToProjectsResult.Output)
                    {
                        result.Message += " " + applyQuestionChangeToProjectsResult.Message;
                    }
                    else
                    {
                        result.Message = applyQuestionChangeToProjectsResult.Message;
                    }
                }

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
            ViewBag.picklistType = new SelectList(_pickListType.GetAllPickListType().OrderBy(x => x.Name), "Id", "Name");

            return View("Form", obj);
        }

        [HttpGet]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public ActionResult ExportQuestions(Guid truckFamilyQualityModuleQuestionSetId)
        {
            var question = this._truckFamilyQuestionManagementService.GetAllQuestion()
               .Where(c => c.TruckFamilyQualityModuleQuestionSetId == truckFamilyQualityModuleQuestionSetId
               && c.IsActive).OrderBy(x => x.SequenceNumber);

            DataTable data = new DataTable();
            data.Clear();
            data.Columns.Add("S.No.");
            data.Columns.Add("Sequence");
            data.Columns.Add("Question");
            data.Columns.Add("Category");
            data.Columns.Add("Severity");

            int index = 1;
            foreach (var item in question.ToList())
            {
                DataRow row = data.NewRow();
                row["S.No."] = (index++).ToString();
                row["Sequence"] = item.SequenceNumber;
                row["Question"] = item.Question;
                row["Category"] = item.QAQuestionCategory.Name;
                row["Severity"] = item.QAQuestionSeverity.Name;
                data.Rows.Add(row);
            }


            var grid = new GridView();
            grid.DataSource = data;
            grid.DataBind();
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment; filename=Truck_Family_Quality_Module_Questions_" + DateTime.Now.Ticks + ".xls");
            Response.ContentType = "application/ms-excel";
            Response.Charset = "";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);

            grid.RenderControl(htw);

            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
            return View(); //add your view here
        }

        [HttpGet]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public ActionResult RenderAddMode(Guid id)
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
            ViewBag.picklistType = new SelectList(_pickListType.GetAllPickListType().OrderBy(x => x.Name), "Id", "Name");

            return View("subForm", obj);
        }

        [HttpGet]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public ActionResult Edit(Guid questionId, Guid questionSetId)
        {
            var query = this._truckFamilyQuestionManagementService.GetById(questionId);
            var queryRange = this._truckFamilyQualityModuleQuestionRangeService.GetById(questionId);
            ViewBag.isRangePerModel = query.IsRangePerModel;

            var familyModule = this._truckFamilyQuestionManagementService.GetFamilyModule(questionSetId).ToList();
            string truckFamily = familyModule[0].TruckFamily.ToString().Trim();
            var data = _truckModelService.GetAllTruckModel().Where(x => x.TruckFamilyName == truckFamily).ToList();
            ViewBag.truckModels = new SelectList(data, "Id", "Name");
            ViewBag.truckModelDdl = new SelectList(_truckModelService.GetAllTruckModel().Where(x => x.TruckFamilyName == truckFamily).OrderBy(x => x.Name), "Id", "Name");

            ViewBag.Mode = "EditMode";
            ViewBag.QuestionId = questionId;
            ViewBag.QuestionSetId = questionSetId;
            ViewBag.ModuleName = familyModule[0].ModuleName;
            ViewBag.QuestionCategory = new SelectList(_qaQuestionCategoryService.GetAllQAQuestionCategory().OrderBy(x => x.Name), "Id", "Name");
            ViewBag.QuestionSeverity = new SelectList(_qaQuestionSeverityService.GetAllQAQuestionSeverity().OrderBy(x => x.Name), "Id", "Name");
            ViewBag.questionType = new SelectList(_questionTypeService.GetAllQAQuestionType().OrderBy(x => x.Name), "Id", "Name");
            ViewBag.picklistType = new SelectList(_pickListType.GetAllPickListType().OrderBy(x => x.Name), "Id", "Name");

            return View("subFormEdit", new QuestionDTO()
            {
                AllowCheckInAtFinal = query.AllowCheckInAtFinal,
                CategoryId = query.CategoryId,
                Question = query.Question,
                SeverityId = query.SeverityId,
                PicklistTypeId = query.PicklistTypeId,
                QuestionTypeId = query.QuestionTypeId,
                QuestionIsActive = query.IsActive,
                IsRangePerModel = query.IsRangePerModel,
                HasBeenReferenced = query.ProjectSheetQualityModuleDetails.Any(),
                InspectionProcess = query.InspectionProcess,
            });
        }

        [HttpGet]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public ActionResult IsRangePerModel(Guid questionSetId, string Mode)
        {
            QuestionDTO obj = new QuestionDTO();
            if (Mode == "new")
            {
                var familyModule = this._truckFamilyQuestionManagementService.GetFamilyModule(questionSetId).ToList();
                string truckFamily = familyModule[0].TruckFamily.ToString().Trim();
                var data = _truckModelService.GetAllTruckModel().Where(x => x.TruckFamilyName == truckFamily).ToList();
                ViewBag.truckModels = new SelectList(data, "Id", "Name");
                ViewBag.QuestionCategory = new SelectList(_qaQuestionCategoryService.GetAllQAQuestionCategory().OrderBy(x => x.Name), "Id", "Name");
                ViewBag.QuestionSeverity = new SelectList(_qaQuestionSeverityService.GetAllQAQuestionSeverity().OrderBy(x => x.Name), "Id", "Name");
                ViewBag.questionType = new SelectList(_questionTypeService.GetAllQAQuestionType().OrderBy(x => x.Name), "Id", "Name");
                ViewBag.picklistType = new SelectList(_pickListType.GetAllPickListType().OrderBy(x => x.Name), "Id", "Name");
                return View("perModelRange", obj);
            }
            else
            {
                var familyModule = this._truckFamilyQuestionManagementService.GetFamilyModule(questionSetId).ToList();
                //ViewBag.rangeChecked = "checked";
                string truckFamily = familyModule[0].TruckFamily.ToString().Trim();
                var data = _truckModelService.GetAllTruckModel().Where(x => x.TruckFamilyName == truckFamily).ToList();
                ViewBag.truckModels = new SelectList(data, "Id", "Name");
                ViewBag.truckModelDdl = new SelectList(_truckModelService.GetAllTruckModel().Where(x => x.TruckFamilyName == truckFamily).OrderBy(x => x.Name).ToList(), "Id", "Name");

                ViewBag.QuestionCategory = new SelectList(_qaQuestionCategoryService.GetAllQAQuestionCategory().OrderBy(x => x.Name), "Id", "Name");
                ViewBag.QuestionSeverity = new SelectList(_qaQuestionSeverityService.GetAllQAQuestionSeverity().OrderBy(x => x.Name), "Id", "Name");
                ViewBag.questionType = new SelectList(_questionTypeService.GetAllQAQuestionType().OrderBy(x => x.Name), "Id", "Name");
                ViewBag.picklistType = new SelectList(_pickListType.GetAllPickListType().OrderBy(x => x.Name), "Id", "Name");
                return View("perModelRangeEdit", obj);
            }
        }


        [HttpGet]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public ActionResult AllModelRange(Guid questionSetId, string Mode)
        {
            QuestionDTO obj = new QuestionDTO();
            if (Mode == "new")
            {
                return View("allModelRange", obj);
            }
            else
            {
                var familyModule = this._truckFamilyQuestionManagementService.GetFamilyModule(questionSetId).ToList();
                string truckFamily = familyModule[0].TruckFamily.ToString().Trim();
                var data = _truckModelService.GetAllTruckModel().Where(x => x.TruckFamilyName == truckFamily).ToList();
                ViewBag.truckModels = new SelectList(data, "Id", "Name");
                ViewBag.QuestionCategory = new SelectList(_qaQuestionCategoryService.GetAllQAQuestionCategory().OrderBy(x => x.Name), "Id", "Name");
                ViewBag.QuestionSeverity = new SelectList(_qaQuestionSeverityService.GetAllQAQuestionSeverity().OrderBy(x => x.Name), "Id", "Name");
                ViewBag.questionType = new SelectList(_questionTypeService.GetAllQAQuestionType().OrderBy(x => x.Name), "Id", "Name");
                ViewBag.picklistType = new SelectList(_pickListType.GetAllPickListType().OrderBy(x => x.Name), "Id", "Name");
                return View("allModelRangeEdit", obj);
            }
        }

        public JsonResult ApplyNewQuestionInProjects(Guid Id, List<Guid> ProjectSheetIds)
        {
            try
            {
                var result = this._truckFamilyQuestionManagementService.ApplyCurrentQuestionSetToProjects(
                       (new Guid[] { Id }).ToList(),
                       ProjectSheetIds,
                       "ADD_NEW_QUESTION",
                       new List<TruckModelQuestionRangeDTO>(), null, 0);

                return Json(new
                {
                    success = result.Output,
                    message = result.Message
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public JsonResult Save(QuestionDTO model)
        {
            var result = new ValidationDTO();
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
                return Json(new
                {
                    success = result.Output,
                    message = result.Message,
                    id = result.DataId,
                    mode = result.AdditionalMessage,
                    questionIsActive = model.QuestionIsActive
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Save and Apply the question to Projects in production at once
        /// </summary>
        /// <param name="model"></param>
        /// <param name="ProjectSheetIds"></param>
        /// <returns></returns>
        //public JsonResult Save(QuestionDTO model, List<Guid> ProjectSheetIds)
        //{
        //    var result = new ValidationDTO();
        //    try
        //    {
        //        if (model.Id == Guid.Empty)
        //        {
        //            //result = _truckFamilyQuestionManagementService.Create(model);

        //            if (ProjectSheetIds == null)
        //            {
        //                ProjectSheetIds = new List<Guid>();
        //            }
        //            var continueWithAnotherOperation = ProjectSheetIds.Any();
        //            var saveResult = _truckFamilyQuestionManagementService.Create(model, continueWithAnotherOperation);

        //            result = new ValidationDTO();
        //            result.Output = true;
        //            result.Message = "";

        //            if (continueWithAnotherOperation)
        //            {
        //                result = this._truckFamilyQuestionManagementService.ApplyCurrentQuestionSetToProjects(
        //                    (new Guid[] { saveResult.DataId }).ToList(), 
        //                    ProjectSheetIds, 
        //                    "ADD_NEW_QUESTION",
        //                    saveResult.TruckModelQuestionRanges,
        //                    model.TruckFamilyQualityModuleQuestionSetId,
        //                    saveResult.SequenceNumber
        //                );
        //            }

        //            return Json(new
        //            {
        //                success = result.Output && saveResult.Output,
        //                message = (saveResult.Output ? saveResult.Message : "") + "\n" + result.Message
        //            }, JsonRequestBehavior.AllowGet);
        //        }
        //        else
        //        {
        //            result = _truckFamilyQuestionManagementService.Edit(model);
        //        }
        //        return Json(new { success = result.Output, message = result.Message, id = result.DataId }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch(Exception ex)
        //    {
        //        return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
        //    }
        //}


        [HttpPost]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public JsonResult AddRangeForAllModel(QuestionDTO model, List<Guid> ProjectSheetIds)
        {
            var result = new ValidationDTO();
            try
            {
                if (ProjectSheetIds == null)
                {
                    ProjectSheetIds = new List<Guid>();
                }
                var continueWithAnotherOperation = ProjectSheetIds.Any();
                var addRangeResult = _truckFamilyQuestionManagementService.CreateRangeForAllModel(model, continueWithAnotherOperation);

                result = new ValidationDTO();
                result.Output = true;
                result.Message = "";

                if (continueWithAnotherOperation)
                {
                    result = this._truckFamilyQuestionManagementService.ApplyCurrentQuestionSetToProjects(
                        (new Guid[] { model.Id }).ToList(),
                        ProjectSheetIds,
                        "CHANGE_RANGE_FOR_ALL_MODEL",
                        addRangeResult.TruckModelQuestionRanges,
                        null,
                        0
                    );
                }

                return Json(new
                {
                    success = result.Output && addRangeResult.Output,
                    message = (addRangeResult.Output ? addRangeResult.Message : "") + "\n" + result.Message
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult AddRangePerModel(QuestionDTO model, List<Guid> ProjectSheetIds)
        {
            var result = new ValidationDTO();
            try
            {
                if (ProjectSheetIds == null)
                {
                    ProjectSheetIds = new List<Guid>();
                }
                var continueWithAnotherOperation = ProjectSheetIds.Any();
                var addRangeResult = _truckFamilyQuestionManagementService.CreateRangePerModel(model, continueWithAnotherOperation);

                result = new ValidationDTO();
                result.Output = true;
                result.Message = "";

                if (continueWithAnotherOperation)
                {
                    result = this._truckFamilyQuestionManagementService.ApplyCurrentQuestionSetToProjects(
                        (new Guid[] { model.Id }).ToList(),
                        ProjectSheetIds,
                        "CHANGE_RANGE_PER_MODEL",
                        addRangeResult.TruckModelQuestionRanges,
                        null,
                        0
                    );
                }

                return Json(new
                {
                    success = result.Output && addRangeResult.Output,
                    message = (addRangeResult.Output ? addRangeResult.Message : "") + "\n" + result.Message
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [CustomAuthorize(Module = "QAQuestionManagement")]
        public JsonResult Delete(Guid Id)
        {
            try
            {
                var result = this._truckFamilyQuestionManagementService.Delete(Id);
                return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public JsonResult ChangeStatus(Guid Id, List<Guid> ProjectSheetIds)
        {
            // Id => TruckFamilyQualityModuleQuestionId
            try
            {
                if (ProjectSheetIds == null)
                {
                    ProjectSheetIds = new List<Guid>();
                }
                var continueWithAnotherOperation = ProjectSheetIds.Any();
                var changeStatusResult = this._truckFamilyQuestionManagementService.ChangeQuestionStatus(Id, continueWithAnotherOperation);
                ValidationDTO result = new ValidationDTO();
                result.Output = true;
                result.Message = "";
                if (continueWithAnotherOperation)
                {
                    result = this._truckFamilyQuestionManagementService.ApplyCurrentQuestionSetToProjects(
                        (new Guid[] { Id }).ToList(),
                        ProjectSheetIds,
                        "CHANGE_STATUS",
                        new List<TruckModelQuestionRangeDTO>(), null, 0);
                }
                return Json(new
                {
                    success = result.Output && changeStatusResult.Output,
                    message = (changeStatusResult.Output ? changeStatusResult.Message : "") + "\n" + result.Message
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult ChangeValidationTypeStatus(Guid Id, List<Guid> ProjectSheetIds)
        {
            // Id => TruckFamilyQualityModuleQuestionId
            try
            {
                if (ProjectSheetIds == null)
                {
                    ProjectSheetIds = new List<Guid>();
                }
                var continueWithAnotherOperation = ProjectSheetIds.Any();
                var changeStatusResult = this._truckFamilyQuestionManagementService.ChangeQuestionValidationTypeStatus(Id, continueWithAnotherOperation);
                ValidationDTO result = new ValidationDTO();
                result.Output = true;
                result.Message = "";
                if (continueWithAnotherOperation)
                {
                    result = this._truckFamilyQuestionManagementService.ApplyCurrentQuestionSetToProjects(
                        (new Guid[] { Id }).ToList(),
                        ProjectSheetIds,
                        "CHANGE_VALIDATION_STATUS",
                        new List<TruckModelQuestionRangeDTO>(), null, 0);
                }
                return Json(new
                {
                    success = result.Output && changeStatusResult.Output,
                    message = (changeStatusResult.Output ? changeStatusResult.Message : "") + "\n" + result.Message
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public JsonResult GetProjectsInProductions(List<Guid> QuestionIds)
        {
            try
            {
                var projectSheets = this._truckFamilyQuestionManagementService.GetProjectSheetsInProductionByTruckFamily(QuestionIds);
                return Json(new
                {
                    success = true,
                    data = projectSheets
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public JsonResult GetProjectsInProductionsByTruckFamily(List<Guid> questionIds, string truckFamilyName)
        {
            try
            {
                var projectSheets = this._truckFamilyQuestionManagementService.GetProjectSheetsInProductionByTruckFamily(questionIds, truckFamilyName);
                return Json(new
                {
                    success = true,
                    data = projectSheets
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public JsonResult GetProjectsInProductionsByTruckFamilyValidationType(List<Guid> questionIds, string truckFamilyName)
        {
            try
            {
                var projectSheets = this._truckFamilyQuestionManagementService.GetProjectSheetsInProductionByTruckFamily(questionIds, truckFamilyName);
                return Json(new
                {
                    success = true,
                    data = projectSheets
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        //===========
        [HttpGet]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public JsonResult GetAllQuestionlist(Guid truckFamilyQualityModuleQuestionSetId)
        {

            var questions = this._truckFamilyQuestionManagementService.GetAllQuestion()
                .Where(c => c.TruckFamilyQualityModuleQuestionSetId == truckFamilyQualityModuleQuestionSetId)
                .Select(c => new
                {
                    Id = c.Id,
                    Question = c.Question,
                    HasBeenReferenced = c.ProjectSheetQualityModuleDetails.Any(),
                    IsActive = c.IsActive,
                    Sequence = c.SequenceNumber

                })
                // .OrderBy(x=>x.Question)
                .ToList();

            return Json(new
            {
                iTotalDisplayRecords = questions.Count(),
                DataList = questions,
            }, JsonRequestBehavior.AllowGet);

            //==================
            //var questions = this._truckFamilyQuestionManagementService.GetAllQuestion()
            //    .Where(c => c.TruckFamilyQualityModuleQuestionSetId == truckFamilyQualityModuleQuestionSetId)
            //    .Select(x => x.Question).ToList();


            //return Json(new
            //{
            //    DataList = questions
            //}, JsonRequestBehavior.AllowGet);


        }

        [HttpPost]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public JsonResult UpdateQuestionFile()
        {
            var exceptionFileDeletePath = string.Empty;
            try
            {
                //var questionFileId = Request.Params["QuestionFileId"];
                var questionId = Guid.Parse(Request.Params["questionId"]);
                var fileSectionName = Request.Params["fileSectionName"].ToLower();
                HttpPostedFileBase file = Request.Files[0] as HttpPostedFileBase;

                var fileSize = file.ContentLength;
                var fileExtension = Path.GetExtension(file.FileName).ToLower();

                //Check Extension
                if (fileSectionName.Equals(QuestionFileSelectionNameConstants.PDF.ToLower()))
                {
                    if (fileExtension != ".pdf")
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Failed to Upload Image, Invalid File Extension"
                        }, JsonRequestBehavior.AllowGet);
                    }

                    if (this.IsPDFFileSizeValid(fileSize) == false)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Failed to Upload Image, Invalid File Size"
                        }, JsonRequestBehavior.AllowGet);
                    }



                }
                else if (fileSectionName.Equals(QuestionFileSelectionNameConstants.VIDEO.ToLower()))
                {
                    if (fileExtension != ".mp4")
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Failed to Upload Image, Invalid File Extension"
                        }, JsonRequestBehavior.AllowGet);
                    }
                    if (this.IsVideoFileSizeValid(fileSize) == false)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Failed to Upload Image, Invalid File Size"
                        }, JsonRequestBehavior.AllowGet);
                    }
                }



                var truckFamilyQuestion = this._truckFamilyQuestionManagementService.GetAllQuestion().FirstOrDefault(c => c.Id == questionId);

                if (truckFamilyQuestion == null)
                {
                    return Json(new { success = false, message = "Question Not Found" }, JsonRequestBehavior.AllowGet);
                }


                // Base URl to Upload TruckFamilyQuestionManagementFile
                var baseUrl = ConfigurationManager.AppSettings["TruckFamilyQuestionManagementFilePath"];

                // Set the truckFamilyQualityModuleQuestionId as FolderName to upload file
                var fileUploadFolder = truckFamilyQuestion.Id.ToString();


                var fileUploadResult = this._fileService.SaveFileWithNewFileName(baseUrl, fileUploadFolder, file);
                exceptionFileDeletePath = fileUploadResult.UploadPath;

                // Save url and truckFamilyQualityModuleQuestionId to QAIssuesImage Table
                var truckFamilyQuestionFileDTO = new TruckFamilyQuestionFileDTO
                {
                    SaveFileDTO = fileUploadResult,
                    DisplayFileName = file.FileName,
                    DisplayFileSize = fileSize,
                    DisplayFileExtension = fileExtension,
                    FileSectionName = fileSectionName,
                    QuestionId = questionId,
                };
                var result = this._truckFamilyQuestionManagementFileService.SaveQAQuestionFile(truckFamilyQuestionFileDTO);


                var resultData = this._truckFamilyQuestionManagementFileService.GetAllQAQuestionFiles()
                    .FirstOrDefault(x => x.IsActive && x.FileSelectionName.ToLower().Equals(fileSectionName.ToLower()) && x.TruckFamilyQualityModuleQuestionId.Equals(questionId));

                if (resultData == null)
                {
                    return Json(new { success = false, message = "Internal Error, Couldn't Receive Uploaded file Information" }, JsonRequestBehavior.AllowGet);
                }


                return Json(new
                {
                    success = result.Output,
                    message = result.Message,
                    data = new
                    {
                        Id = resultData.Id,
                        TruckFamilyQualityModuleQuestionId = resultData.TruckFamilyQualityModuleQuestionId,
                        FileURL = resultData.FileURL,
                        DisplayFileName = resultData.DisplayFileName,
                        FileSelectionName = resultData.FileSelectionName,
                    }
                }, JsonRequestBehavior.AllowGet);




            }
            catch (Exception ex)
            {
                var deletefile = this._truckFamilyQuestionManagementFileService.DeleteFileByPath(exceptionFileDeletePath);

                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }

        }

        public bool IsPDFFileSizeValid(int fileSize)
        {
            var maxFileSize = ConfigurationManager.AppSettings["MaxQuestionPDFUploadSize"];
            Int64 maximumFileSize = Convert.ToInt64(maxFileSize);
            var isvalid = maximumFileSize >= fileSize;

            return isvalid;
        }
        public bool IsVideoFileSizeValid(int fileSize)
        {
            var maxFileSize = ConfigurationManager.AppSettings["MaxQuestionVideoUploadSize"];
            Int64 maximumFileSize = Convert.ToInt64(maxFileSize);
            var isvalid = maximumFileSize >= fileSize;

            return isvalid;
        }

        [HttpGet]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public JsonResult GetQuestionFileDetail(Guid questionId)
        {
            var questionFileList = this._truckFamilyQuestionManagementFileService.GetQAQuestionFileListByQuestionId(questionId);


            //need to return all filesection file upload UI by default
            // constants value must be implemented
            var result = new List<QuestionFilesViewDTO>();

            #region PDF Section Logic
            var pdfList = questionFileList.Where(x => x.FileSelectionName.ToLower().Equals(QuestionFileSelectionNameConstants.PDF.ToLower())).ToList();

            if (pdfList.Any())
            {
                result.Add(pdfList.First());
            }
            else
            {
                result.Add(new QuestionFilesViewDTO
                {
                    Id = null,
                    FileSelectionName = QuestionFileSelectionNameConstants.PDF.ToLower(),
                    QualityModuleQuestionId = questionId,
                    FileURL = null,
                });
            }
            #endregion

            #region Video Section Logic
            var videoList = questionFileList.Where(x => x.FileSelectionName.ToLower().Equals(QuestionFileSelectionNameConstants.VIDEO.ToLower())).ToList();

            if (videoList.Any())
            {
                result.Add(videoList.First());
            }
            else
            {
                result.Add(new QuestionFilesViewDTO
                {
                    Id = null,
                    FileSelectionName = QuestionFileSelectionNameConstants.VIDEO.ToLower(),
                    QualityModuleQuestionId = questionId,
                    FileURL = null,
                });
            }
            #endregion

            return Json(new
            {
                success = true,
                data = result
            }, JsonRequestBehavior.AllowGet);

        }

        [HttpGet]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public ActionResult GetQuestionFileView(Guid questionId)
        {

            var questionFileList = this._truckFamilyQuestionManagementFileService.GetQAQuestionFileListByQuestionId(questionId);


            //need to return all filesection file upload UI by default
            // constants value must be implemented
            var result = new List<QuestionFilesViewDTO>();

            #region PDF Section Logic
            var pdfList = questionFileList.Where(x => x.FileSelectionName.ToLower().Equals(QuestionFileSelectionNameConstants.PDF.ToLower())).ToList();

            if (pdfList.Any())
            {
                var pdf = pdfList.First();
                pdf.ExtensionAllowed = string.Join(",", new List<string> { ".pdf" });
                pdf.AllowedFileSize = "100";
                pdf.Info = "(Max File Size: " + pdf.AllowedFileSize + " MB)";
                result.Add(pdf);
            }
            else
            {
                result.Add(new QuestionFilesViewDTO
                {
                    Id = null,
                    FileSelectionName = QuestionFileSelectionNameConstants.PDF.ToLower(),
                    QualityModuleQuestionId = questionId,
                    FileURL = null,
                    ExtensionAllowed = string.Join(",", new List<string> { ".pdf" })
                });
            }
            #endregion

            #region Video Section Logic
            var videoList = questionFileList.Where(x => x.FileSelectionName.ToLower().Equals(QuestionFileSelectionNameConstants.VIDEO.ToLower())).ToList();

            if (videoList.Any())
            {
                var video = videoList.First();
                video.ExtensionAllowed = string.Join(",", new List<string> { ".mp4" });
                video.AllowedFileSize = "500";
                video.Info = "(Max File Size: " + video.AllowedFileSize + " MB - Allowed extension type: " + video.ExtensionAllowed + ")";
                result.Add(video);
            }
            else
            {
                result.Add(new QuestionFilesViewDTO
                {
                    Id = null,
                    FileSelectionName = QuestionFileSelectionNameConstants.VIDEO.ToLower(),
                    QualityModuleQuestionId = questionId,
                    FileURL = null,
                    ExtensionAllowed = string.Join(",", new List<string> { ".mp4" })
                });
            }
            #endregion


            var modelData = new QuestionFilesViewInfoDTO
            {
                QuestionId = questionId,
                QuestionFileList = result
            };

            return View(modelData);
        }

        [HttpPost]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public JsonResult DeleteQuestionFile(Guid questionFileId)
        {
            var result = _truckFamilyQuestionManagementFileService.DeleteQuestionFile(questionFileId);

            return Json(new
            {
                success = result.Output,
                message = result.Message,
            }, JsonRequestBehavior.AllowGet);
        }
    }
}