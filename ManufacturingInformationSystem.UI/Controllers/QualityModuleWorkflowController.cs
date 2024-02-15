using ManufacturingInformationSystem.Entities.Constants;
using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.UI.CustomAttribute;
using ManufacturingInformationSystem.UI.Models;
using Repository.Pattern.Infrastructure.Core;
using Repository.Pattern.Repositories;
using Service.Pattern.Service;
using Service.Pattern.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    public class QualityModuleWorkflowController : Controller
    {
        #region Initialization
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IFileService _fileService;
        private readonly IQualityModuleWorkflowService _qualityModuleWorkflowService;
        private readonly IQualityModuleService _qualityModuleService;
        private readonly IProjectSheetService _projectSheetService;
        private readonly ITruckFamilyQuestionManagementFileRepository _truckFamilyQuestionManagementFileRepository;
        private readonly IStationService _stationService;
        private readonly IProjectSheetQualityModuleDetailRepository _projectSheetQualityModuleDetailRepository;
        private readonly IProjectSheetQualityModuleRepository _projectSheetQualityModuleRepository;
        private readonly IEngineerProjectSheetDetailService _engineerProjectSheetDetailService;



        public QualityModuleWorkflowController(
                IQualityModuleWorkflowService qualityModuleWorkflowService,
                IQualityModuleService qualityModuleService,
                IProjectSheetService projectSheetService,
                IAuthenticationHelper authenticationHelper,
                IEngineerProjectSheetDetailService engineerProjectSheetDetailService,
                IFileService fileService, ITruckFamilyQuestionManagementFileRepository truckFamilyQuestionManagementFileRepository, IStationService stationService, IProjectSheetQualityModuleDetailRepository projectSheetQualityModuleDetailRepository, IProjectSheetQualityModuleRepository projectSheetQualityModuleRepository)
        {
            this._qualityModuleWorkflowService = qualityModuleWorkflowService;
            this._qualityModuleService = qualityModuleService;
            this._projectSheetService = projectSheetService;
            this._authenticationHelper = authenticationHelper;
            this._fileService = fileService;
            _engineerProjectSheetDetailService = engineerProjectSheetDetailService;
            _truckFamilyQuestionManagementFileRepository = truckFamilyQuestionManagementFileRepository;
            _stationService = stationService;
            _projectSheetQualityModuleDetailRepository = projectSheetQualityModuleDetailRepository;
            _projectSheetQualityModuleRepository = projectSheetQualityModuleRepository;
        }
        #endregion

        // GET: QualityModuleWorkflow
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult GetProjectSheetQualityModuleQuestions(string projectNumber, Guid qualityModuleId)
        {
            try
            {
                var projectSheetQualityModuleDTO = this._qualityModuleWorkflowService.GetProjectSheetQualityModuleQuestions(projectNumber, qualityModuleId);
                if (projectSheetQualityModuleDTO == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Quality process has not started.",
                        hasQualityModuleStarted = false
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new
                    {
                        success = true,
                        hasQualityModuleStarted = true,
                        data = projectSheetQualityModuleDTO
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    //message = "The process cannot be continued because of error."
                    //message = "Internal server error!!! " + System.Environment.NewLine + ex.Message
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetProjectQualityModuleQuestionsForSearch(string projectNumber, Guid qualityModuleId)
        {
            try
            {
                var projectSheetQualityModuleDTOs = this._qualityModuleWorkflowService.GetProjectSheetQualityModuleQuestionsForSearch(projectNumber, qualityModuleId);
                if (projectSheetQualityModuleDTOs == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Quality process has not started.",
                        hasQualityModuleStarted = false
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var projectSheetQualityModuleDTO = new ProjectSheetQualityModuleDTO
                    {
                        ProjectSheetQualityModuleDetailDTOs = projectSheetQualityModuleDTOs
                    };
                    return Json(new
                    {
                        success = true,
                        hasQualityModuleStarted = true,
                        data = projectSheetQualityModuleDTO
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    //message = "The process cannot be continued because of error."
                    //message = "Internal server error!!! " + System.Environment.NewLine + ex.Message
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }


        [UserIdAuthorize(Module = "")]
        [HttpPost]
        public JsonResult StartProjectSheetQualityProcess(StartProjectSheetQualityProcessRequest startProjectSheetQualityProcessRequest)
        {
            try
            {
                // Check if quality process can be started 
                var validationResult = this._qualityModuleWorkflowService.CanQualityProcessBeStarted(startProjectSheetQualityProcessRequest.ProjectNumber, startProjectSheetQualityProcessRequest.QualityModuleId);
                if (!validationResult.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = validationResult.ValidationMessage,
                        hasQualityModuleStarted = false,
                        data = this._qualityModuleWorkflowService.GetProjectSheetQualityModuleQuestions(startProjectSheetQualityProcessRequest.ProjectNumber, startProjectSheetQualityProcessRequest.QualityModuleId)
                    }, JsonRequestBehavior.AllowGet);
                }


                // start the quality process
                var projectSheetQualityModuleDTO = this._qualityModuleWorkflowService.StartQualityProcess(startProjectSheetQualityProcessRequest.ProjectNumber, startProjectSheetQualityProcessRequest.QualityModuleId);
                return Json(new
                {
                    success = true,
                    message = "Quality process started successfully.",
                    hasQualityModuleStarted = true,
                    data = projectSheetQualityModuleDTO
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    hasQualityModuleStarted = false,
                    //message = "The process cannot be continued because of error."
                    //message = "Internal server error!!! " + System.Environment.NewLine + ex.Message
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserIdAuthorize(Module = "")]
        [HttpPost]
        public JsonResult SkipQuestion(SkipQuestionRequest skipQuestionRequest)
        {
            try
            {
                // Check if question can be skipped or not
                var validationResult = this._qualityModuleWorkflowService.CanQuestionBeSkipped(skipQuestionRequest.ProjectSheetQualityModuleDetailId);
                if (!validationResult.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = validationResult.ValidationMessage,
                        data = this._qualityModuleWorkflowService.GetQuestion(skipQuestionRequest.ProjectSheetQualityModuleDetailId)
                    }, JsonRequestBehavior.AllowGet);
                }

                // Skip Question
                var projectSheetQualityModuleDetailDTO = this._qualityModuleWorkflowService.SkipQuestion(skipQuestionRequest.ProjectSheetQualityModuleDetailId, skipQuestionRequest.Comment);

                return Json(new
                {
                    success = true,
                    message = "Question skipped.",
                    data = projectSheetQualityModuleDetailDTO
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    //message = "The process cannot be continued because of error."
                    //message = "Internal server error!!! " + System.Environment.NewLine + ex.Message
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserIdAuthorize(Module = "")]
        [HttpPost]
        public JsonResult UpdateIssueComment(QualityIssueCommentRequest qualityIssuseCommentRequest)
        {
            try
            {
                // Update Quality Issue Comment
                var projectSheetQualityModuleDetailDTO = this._qualityModuleWorkflowService.UpdateIssueComment(qualityIssuseCommentRequest.ProjectSheetQualityModuleDetailId, qualityIssuseCommentRequest.Comment);
                return Json(new
                {
                    success = true,
                    message = "Issue Comment Updated Successfully.",
                    data = projectSheetQualityModuleDetailDTO
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    //message = "The process cannot be continued because of error."
                    //message = "Internal server error!!! " + System.Environment.NewLine + ex.Message
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserIdAuthorize(Module = "")]
        [HttpPost]
        public JsonResult MarkQuestionAsInRepair(MarkQuestionAsInRepairRequest markQuestionAsInRepairRequest)
        {
            try
            {
                // Check if Question can be marked as in repair      
                var validationResult = this._qualityModuleWorkflowService.CanQuestionBeMarkedAsInRepair(markQuestionAsInRepairRequest.ProjectSheetQualityModuleDetailId);
                if (!validationResult.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = validationResult.ValidationMessage,
                        data = this._qualityModuleWorkflowService.GetQuestion(markQuestionAsInRepairRequest.ProjectSheetQualityModuleDetailId)
                    }, JsonRequestBehavior.AllowGet);
                }

                // Mark question as in repair
                var projectSheetQualityModuleDetailDTO = this._qualityModuleWorkflowService.MarkQuestionAsInRepair(markQuestionAsInRepairRequest.ProjectSheetQualityModuleDetailId, markQuestionAsInRepairRequest.Comment);
                return Json(new
                {
                    success = true,
                    message = "Question marked as \"In Repair\".",
                    data = projectSheetQualityModuleDetailDTO
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    //message = "The process cannot be continued because of error."
                    //message = "Internal server error!!! " + System.Environment.NewLine + ex.Message
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserIdAuthorize(Module = "")]
        [HttpPost]
        public JsonResult MarkQuestionAsFixed(MarkQuestionAsFixedRequest markQuestionAsFixedRequest)
        {
            try
            {
                // Check if question can be marked as fixed
                var validationResult = this._qualityModuleWorkflowService.CanQuestionBeMarkedAsFixed(markQuestionAsFixedRequest.ProjectSheetQualityModuleDetailId);
                if (!validationResult.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = validationResult.ValidationMessage,
                        data = this._qualityModuleWorkflowService.GetQuestion(markQuestionAsFixedRequest.ProjectSheetQualityModuleDetailId)
                    }, JsonRequestBehavior.AllowGet);
                }

                // Mark question as fixed
                var projectSheetQualityModuleDetailDTO = this._qualityModuleWorkflowService.MarkQuestionAsFixed(markQuestionAsFixedRequest.ProjectSheetQualityModuleDetailId, markQuestionAsFixedRequest.AdjustmentRootCauseId, markQuestionAsFixedRequest.Comment);
                return Json(new
                {
                    success = true,
                    message = "Question marked as \"Fixed\".",
                    data = projectSheetQualityModuleDetailDTO
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    //message = "The process cannot be continued because of error."
                    //message = "Internal server error!!! " + System.Environment.NewLine + ex.Message
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserIdAuthorize(Module = "")]
        [HttpPost]
        public JsonResult MarkQuestionAsNotFixed(MarkQuestionAsNotFixedRequest markQuestionAsNotFixedRequest)
        {
            try
            {
                // Check if question can be marked as not fixed
                var validationResult = this._qualityModuleWorkflowService.CanQuestionBeMarkedAsNotFixed(markQuestionAsNotFixedRequest.ProjectSheetQualityModuleDetailId);
                if (!validationResult.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = validationResult.ValidationMessage,
                        data = this._qualityModuleWorkflowService.GetQuestion(markQuestionAsNotFixedRequest.ProjectSheetQualityModuleDetailId)
                    }, JsonRequestBehavior.AllowGet);
                }

                // Mark question as not fixed
                var projectSheetQualityModuleDetailDTO = this._qualityModuleWorkflowService.MarkQuestionAsNotFixed(markQuestionAsNotFixedRequest.ProjectSheetQualityModuleDetailId, markQuestionAsNotFixedRequest.Comment);
                return Json(new
                {
                    success = true,
                    message = "Question marked as \"Not fixed\".",
                    data = projectSheetQualityModuleDetailDTO
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    //message = "The process cannot be continued because of error."
                    //message = "Internal server error!!! " + System.Environment.NewLine + ex.Message
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserIdAuthorize(Module = "")]
        [HttpPost]
        public JsonResult MarkQuestionAsVerified(MarkQuestionAsVerifiedRequest markQuestionAsVerifiedRequest)
        {
            try
            {
                // Check if question can be marked as verified
                var validationResult = this._qualityModuleWorkflowService.CanQuestionBeMarkedAsVerified(markQuestionAsVerifiedRequest.ProjectSheetQualityModuleDetailId);
                if (!validationResult.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = validationResult.ValidationMessage,
                        data = this._qualityModuleWorkflowService.GetQuestion(markQuestionAsVerifiedRequest.ProjectSheetQualityModuleDetailId)
                    }, JsonRequestBehavior.AllowGet);
                }

                validationResult = this._qualityModuleWorkflowService.ValidateVerification(new RecordAnswerDTO
                {
                    Comment = markQuestionAsVerifiedRequest.Comment,
                    EnteredValue = markQuestionAsVerifiedRequest.EnteredValue,
                    ProjectSheetQualityModuleDetailId = markQuestionAsVerifiedRequest.ProjectSheetQualityModuleDetailId,
                    QualityCheckResultId = markQuestionAsVerifiedRequest.QualityCheckResultId,
                    PicklistIds = markQuestionAsVerifiedRequest.PicklistIds
                });

                if (!validationResult.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = validationResult.ValidationMessage,
                        data = this._qualityModuleWorkflowService.GetQuestion(markQuestionAsVerifiedRequest.ProjectSheetQualityModuleDetailId)
                    }, JsonRequestBehavior.AllowGet);
                }

                // Mark question as verified
                var projectSheetQualityModuleDetailDTO = this._qualityModuleWorkflowService.MarkQuestionAsVerified(
                    markQuestionAsVerifiedRequest.ProjectSheetQualityModuleDetailId,
                    markQuestionAsVerifiedRequest.Comment,
                    markQuestionAsVerifiedRequest.EnteredValue,
                    markQuestionAsVerifiedRequest.PicklistIds
                    );

                var projectSheetQualityModule = _projectSheetQualityModuleRepository.TableAsNoTracking.FirstOrDefault(x => x.Id == markQuestionAsVerifiedRequest.ProjectSheetQualityModuleId);

                var qualityModule = _qualityModuleService.GetById(projectSheetQualityModule.QualityModuleId);

                if (qualityModule.Name == "Quality Module1")
                {
                    var canTrigger = _qualityModuleWorkflowService.CanTriggerScanCondition1(markQuestionAsVerifiedRequest.ProjectSheetQualityModuleId);

                    if (canTrigger)
                    {
                        _qualityModuleWorkflowService.ScanTrigger(markQuestionAsVerifiedRequest.ProjectSheetId, markQuestionAsVerifiedRequest.UserId);
                    }

                    var broadCastingData = this._stationService.PreparedDataForBroadCastingDailyProductionStatus(projectSheetQualityModule.ProjectSheetId);
                    this._stationService.BroadCastDailyProductionStatus("", broadCastingData, projectSheetQualityModule.ProjectSheet);

                }

                return Json(new
                {
                    success = true,
                    message = "Question marked as \"Verified\".",
                    data = projectSheetQualityModuleDetailDTO
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    //message = "The process cannot be continued because of error."
                    //message = "Internal server error!!! " + System.Environment.NewLine + ex.Message
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserIdAuthorize(Module = "")]
        [HttpPost]
        public JsonResult MarkCheckAtFinalQuestionAsMoved(MarkQuestionAsVerifiedRequest markQuestionAsVerifiedRequest)
        {
            try
            {
                var validationResult = this._qualityModuleWorkflowService.CanQuestionBeMovedToCheckAtFinal(markQuestionAsVerifiedRequest.ProjectSheetQualityModuleDetailId);
                if (!validationResult.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = validationResult.ValidationMessage,
                        data = this._qualityModuleWorkflowService.GetQuestion(markQuestionAsVerifiedRequest.ProjectSheetQualityModuleDetailId)
                    }, JsonRequestBehavior.AllowGet);
                }

                validationResult = this._qualityModuleWorkflowService.ValidateVerification(new RecordAnswerDTO
                {
                    Comment = markQuestionAsVerifiedRequest.Comment,
                    EnteredValue = markQuestionAsVerifiedRequest.EnteredValue,
                    ProjectSheetQualityModuleDetailId = markQuestionAsVerifiedRequest.ProjectSheetQualityModuleDetailId,
                    QualityCheckResultId = markQuestionAsVerifiedRequest.QualityCheckResultId,
                    PicklistIds = markQuestionAsVerifiedRequest.PicklistIds
                });

                if (!validationResult.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = validationResult.ValidationMessage,
                        data = this._qualityModuleWorkflowService.GetQuestion(markQuestionAsVerifiedRequest.ProjectSheetQualityModuleDetailId)
                    }, JsonRequestBehavior.AllowGet);
                }

                var projectSheetQualityModuleDetailDTO = this._qualityModuleWorkflowService.MarkAsCheckAtFinalQuestion(
                    markQuestionAsVerifiedRequest.ProjectSheetQualityModuleDetailId,
                    markQuestionAsVerifiedRequest.Comment,
                    markQuestionAsVerifiedRequest.EnteredValue,
                    markQuestionAsVerifiedRequest.PicklistIds
                    );


                var projectSheetQualityModule = _projectSheetQualityModuleRepository.TableAsNoTracking.FirstOrDefault(x => x.Id == markQuestionAsVerifiedRequest.ProjectSheetQualityModuleId);

                var qualityModule = _qualityModuleService.GetById(projectSheetQualityModule.QualityModuleId);


                if (qualityModule.Name == "Quality Module1")
                {
                    var canTrigger = _qualityModuleWorkflowService.CanTriggerScanCondition1(markQuestionAsVerifiedRequest.ProjectSheetQualityModuleId);

                    if (canTrigger)
                    {
                        _qualityModuleWorkflowService.ScanTrigger(markQuestionAsVerifiedRequest.ProjectSheetId, markQuestionAsVerifiedRequest.UserId);
                    }
                    var broadCastingData = this._stationService.PreparedDataForBroadCastingDailyProductionStatus(projectSheetQualityModule.ProjectSheetId);
                    this._stationService.BroadCastDailyProductionStatus("", broadCastingData, projectSheetQualityModule.ProjectSheet);
                    
                }

                return Json(new
                {
                    success = true,
                    message = "Question marked as \"Moved To Check At Final\".",
                    data = projectSheetQualityModuleDetailDTO
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    //message = "The process cannot be continued because of error."
                    //message = "Internal server error!!! " + System.Environment.NewLine + ex.Message
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserIdAuthorize(Module = "")]
        [HttpPost]
        public JsonResult ReturnToAdjust(Guid projectSheetQualityModuleId)
        {
            try
            {
                var validationResult = this._qualityModuleWorkflowService.CanReturnToAdjust(projectSheetQualityModuleId);
                if (!validationResult.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = validationResult.ValidationMessage
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {

                    this._qualityModuleWorkflowService.ReturnToAdjust(projectSheetQualityModuleId);

                    var projectSheetQualityModule = this._projectSheetQualityModuleRepository.TableAsNoTracking.FirstOrDefault(c => c.Id == projectSheetQualityModuleId);
                    var broadCastingData = this._stationService.PreparedDataForBroadCastingDailyProductionStatus(projectSheetQualityModule.ProjectSheetId);
                    this._stationService.BroadCastDailyProductionStatus("", broadCastingData, projectSheetQualityModule.ProjectSheet);

                    return Json(new
                    {
                        success = true,
                        message = validationResult.ValidationMessage,
                        data = this._qualityModuleWorkflowService.GetProjectSheetQualityModuleQuestionsByProjectSheetQualityModuleId(projectSheetQualityModuleId)
                    }, JsonRequestBehavior.AllowGet);
                }


            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserIdAuthorize(Module = "")]
        [HttpPost]
        public JsonResult SendBackToRecheck(Guid projectSheetQualityModuleId)
        {
            try
            {
                var validationResult = this._qualityModuleWorkflowService.CanSendBackToRecheck(projectSheetQualityModuleId);
                if (!validationResult.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = validationResult.ValidationMessage
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {

                    this._qualityModuleWorkflowService.SendBackToRecheck(projectSheetQualityModuleId);

                    var projectSheetQualityModule = this._projectSheetQualityModuleRepository.TableAsNoTracking.FirstOrDefault(c => c.Id == projectSheetQualityModuleId);
                    var broadCastingData = this._stationService.PreparedDataForBroadCastingDailyProductionStatus(projectSheetQualityModule.ProjectSheetId);
                    this._stationService.BroadCastDailyProductionStatus("", broadCastingData, projectSheetQualityModule.ProjectSheet);

                    return Json(new
                    {
                        success = true,
                        message = validationResult.ValidationMessage,
                        data = this._qualityModuleWorkflowService.GetProjectSheetQualityModuleQuestionsByProjectSheetQualityModuleId(projectSheetQualityModuleId)
                    }, JsonRequestBehavior.AllowGet);
                }


            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetReturnToAdjustStatus(string projectNumber, Guid qualityModuleId)
        {
            try
            {
                return Json(new
                {
                    success = true,
                    message = "",
                    data = this._qualityModuleWorkflowService.GetReturnToAdjustStatus(projectNumber, qualityModuleId)
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }


        [UserIdAuthorize(Module = "")]
        [HttpPost]
        public JsonResult MarkQuestionAsNotVerified(Guid projectSheetQualityModuleDetailId, Guid projectSheetId, Guid userId, Guid projectSheetQualityModuleId)
        {
            try
            {
                //Condition for validation
                // Check if question can be marked as verified
                ProcessSheetQualityModuleValidationDTO validationResult = this._qualityModuleWorkflowService.CanQuestionBeMarkedAsNotVerified(projectSheetQualityModuleDetailId);

                if (validationResult.IsValid == false)
                {
                    return Json(new
                    {
                        success = false,
                        message = validationResult.ValidationMessage,
                        data = this._qualityModuleWorkflowService.GetQuestion(projectSheetQualityModuleDetailId)
                    }, JsonRequestBehavior.AllowGet);
                }

                // Mark question as not verified
                var projectSheetQualityModuleDetailDTO = this._qualityModuleWorkflowService.MarkQuestionAsNotVerified(projectSheetQualityModuleDetailId);

                var projectSheetQualityModule = _projectSheetQualityModuleRepository.TableAsNoTracking.FirstOrDefault(x => x.Id == projectSheetQualityModuleId);

                var qualityModule = _qualityModuleService.GetById(projectSheetQualityModule.QualityModuleId);

                if (qualityModule.Name == "Quality Module1")
                {
                    var canTrigger = this._qualityModuleWorkflowService.CanTriggerScanCondition1(projectSheetQualityModuleId);

                    if (canTrigger == false)
                    {
                        _qualityModuleWorkflowService.UndoScanTrigger(projectSheetId, userId);
                    }

                    var broadCastingData = this._stationService.PreparedDataForBroadCastingDailyProductionStatus(projectSheetQualityModule.ProjectSheetId);
                    this._stationService.BroadCastDailyProductionStatus("", broadCastingData, projectSheetQualityModule.ProjectSheet);

                }

                return Json(new
                {
                    success = true,
                    message = "Question marked as \"Not Verified\".",
                    data = projectSheetQualityModuleDetailDTO
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    //message = "The process cannot be continued because of error."
                    //message = "Internal server error!!! " + System.Environment.NewLine + ex.Message
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserIdAuthorize(Module = "")]
        [HttpPost]
        public JsonResult MarkCheckAtFinalQuestionAsNotMoved(Guid projectSheetQualityModuleDetailId, Guid projectSheetId, Guid userId, Guid projectSheetQualityModuleId)
        {
            try
            {
                //Condition for validation
                // Check if question can be marked as verified
                ProcessSheetQualityModuleValidationDTO validationResult = this._qualityModuleWorkflowService.CanQuestionBeMarkedAsNotCheckAtFinal(projectSheetQualityModuleDetailId);

                if (validationResult.IsValid == false)
                {
                    return Json(new
                    {
                        success = false,
                        message = validationResult.ValidationMessage,
                        data = this._qualityModuleWorkflowService.GetQuestion(projectSheetQualityModuleDetailId)
                    }, JsonRequestBehavior.AllowGet);
                }

                // Mark question as not verified
                var projectSheetQualityModuleDetailDTO = this._qualityModuleWorkflowService.MarkQuestionAsNotCheckAtFinal(projectSheetQualityModuleDetailId);

                var projectSheetQualityModule = _projectSheetQualityModuleRepository.TableAsNoTracking.FirstOrDefault(x => x.Id == projectSheetQualityModuleId);
                var qualityModule = _qualityModuleService.GetById(projectSheetQualityModule.QualityModuleId);

                if (qualityModule.Name == "Quality Module1")
                {
                    var canTrigger = this._qualityModuleWorkflowService.CanTriggerScanCondition1(projectSheetQualityModuleId);
                    if (canTrigger == false)
                    {
                        _qualityModuleWorkflowService.UndoScanTrigger(projectSheetId, userId);
                    }

                    var broadCastingData = this._stationService.PreparedDataForBroadCastingDailyProductionStatus(projectSheetQualityModule.ProjectSheetId);
                    this._stationService.BroadCastDailyProductionStatus("", broadCastingData, projectSheetQualityModule.ProjectSheet);
                    
                }

                return Json(new
                {
                    success = true,
                    message = "Question marked as \"Removed From Check At Final\".",
                    data = projectSheetQualityModuleDetailDTO
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    //message = "The process cannot be continued because of error."
                    //message = "Internal server error!!! " + System.Environment.NewLine + ex.Message
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserIdAuthorize(Module = "")]
        [HttpPost]
        public JsonResult ApproveProjectSheetQualityProcess(ApproveProjectSheetQualityProcessRequest approveProjectSheetQualityProcessRequest)
        {
            try
            {
                var projectSheetQuality = _projectSheetQualityModuleRepository.TableAsNoTracking.Where(x => x.Id == approveProjectSheetQualityProcessRequest.ProjectSheetQualityModuleId).FirstOrDefault();
                var qualityModuleResult = _qualityModuleService.GetById(projectSheetQuality.QualityModuleId);
                if(qualityModuleResult.Name != "Quality Module1")
                {
                    var qualityModuleId = _qualityModuleService.GetByName("Quality Module1").Id;
                    var QaOffline = _projectSheetQualityModuleRepository.TableAsNoTracking.Where(x => x.QualityModuleId == qualityModuleId && x.ProjectSheetId == approveProjectSheetQualityProcessRequest.ProjectSheetId).FirstOrDefault();
                    if (QaOffline != null)
                    {
                        if (QaOffline.FinalApprovalDoneBy == null)
                        {
                            return Json(new
                            {
                                success = false,
                                data = this._qualityModuleWorkflowService.FinalApproveQualityProcess(approveProjectSheetQualityProcessRequest.ProjectSheetQualityModuleId, approveProjectSheetQualityProcessRequest.UserId),
                                message = "QA offline is not approved yet, so unable to proceed for Final Approval",

                            }, JsonRequestBehavior.AllowGet);
                        }
                    }
                    else
                    {
                        return Json(new
                        {
                            success = false,
                            data = this._qualityModuleWorkflowService.FinalApproveQualityProcess(approveProjectSheetQualityProcessRequest.ProjectSheetQualityModuleId, approveProjectSheetQualityProcessRequest.UserId),
                            message = "QA offline is not approved yet, so unable to proceed for Final Approval",

                        }, JsonRequestBehavior.AllowGet);
                    }
                
                   
                }
              
                var validationResult = this._qualityModuleWorkflowService.CanQualityProcessBeApproved(approveProjectSheetQualityProcessRequest.ProjectSheetQualityModuleId);

                if (!validationResult.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = validationResult.ValidationMessage,
                        data = this._qualityModuleWorkflowService.GetQuestion(approveProjectSheetQualityProcessRequest.ProjectSheetQualityModuleId)
                    }, JsonRequestBehavior.AllowGet);
                }

                // Check if quality process can be approved
                var canReturnToAdjust = this._qualityModuleWorkflowService.CanSendBackToRecheck(approveProjectSheetQualityProcessRequest.ProjectSheetQualityModuleId);

                if (canReturnToAdjust.IsValid)
                {
                    this._qualityModuleWorkflowService.SendBackToRecheckOnApprove(approveProjectSheetQualityProcessRequest.ProjectSheetQualityModuleId);
                }

                // Approve project sheet quality process 
                var projectSheetQualityModuleDTO = this._qualityModuleWorkflowService.ApproveQualityProcess(approveProjectSheetQualityProcessRequest.ProjectSheetQualityModuleId, approveProjectSheetQualityProcessRequest.UserId);

                var projectSheetQualityModule = _projectSheetQualityModuleRepository.TableAsNoTracking.FirstOrDefault(x => x.Id == approveProjectSheetQualityProcessRequest.ProjectSheetQualityModuleId);

                var qualityModule = _qualityModuleService.GetById(projectSheetQualityModule.QualityModuleId);

                if (qualityModule.Name == "Quality Module1")
                {
                    var canTrigger = this._qualityModuleWorkflowService.CanTriggerScanCondition2ForFinalApproval(approveProjectSheetQualityProcessRequest.ProjectSheetQualityModuleId);

                    if (canTrigger)
                    {
                        _qualityModuleWorkflowService.ScanTrigger(approveProjectSheetQualityProcessRequest.ProjectSheetId, approveProjectSheetQualityProcessRequest.UserId);
                    }
                    var broadCastingData = this._stationService.PreparedDataForBroadCastingDailyProductionStatus(projectSheetQualityModule.ProjectSheetId);
                    this._stationService.BroadCastDailyProductionStatus("", broadCastingData, projectSheetQualityModule.ProjectSheet);
                    
                }

                return Json(new
                {
                    success = true,
                    message = "Quality process approved successfully.",
                    data = projectSheetQualityModuleDTO
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    //message = "The process cannot be continued because of error."
                    //message = "Internal server error!!! " + System.Environment.NewLine + ex.Message
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
        [UserIdAuthorize(Module ="")]
        [HttpPost]
        public JsonResult CompleteProjectSheetQualityProcess(ApproveProjectSheetQualityProcessRequest completeProjectSheetQualityProccessRequest)
        {
            try
            {
                var projectSheet = this._projectSheetService.GetById(completeProjectSheetQualityProccessRequest.ProjectSheetId);
                var projectSheetQualityModule = _projectSheetQualityModuleRepository.TableAsNoTracking.FirstOrDefault(x => x.Id == completeProjectSheetQualityProccessRequest.ProjectSheetQualityModuleId);
                var currentStation = projectSheet.CurrentStation.ProcessingStage.Name;
                if(!currentStation.Equals(ProcessingStageConstants.PAINT_STATION) && projectSheetQualityModule.FinalApprovalDoneBy != null)
                {
                    if(currentStation.Equals(ProcessingStageConstants.COMPLETION_STATION))
                    {
                        return Json(new
                        {
                            success = false,
                            message = "This request cannot be processed because project is already in Completion Station.",
                            data = this._qualityModuleWorkflowService.FinalApproveQualityProcess(completeProjectSheetQualityProccessRequest.ProjectSheetQualityModuleId, completeProjectSheetQualityProccessRequest.UserId)
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else if (currentStation.Equals(ProcessingStageConstants.CLOSED_STATION))
                    {
                        return Json(new
                        {
                            success = false,
                            message = "This request cannot be processed because project is already in Closed Station.",
                            data = this._qualityModuleWorkflowService.FinalApproveQualityProcess(completeProjectSheetQualityProccessRequest.ProjectSheetQualityModuleId, completeProjectSheetQualityProccessRequest.UserId)
                        }, JsonRequestBehavior.AllowGet);
                    }
                    //else if (currentStation.Equals(ProcessingStageConstants.RECHECK_STATION))
                    //{

                    //}
                    //return Json(new
                    //{
                    //    success = false,
                    //    message = "This Project cannot be scanned as Completion. Please check if the project has been scanned on all stations from set to B/U and QA Offline has been approved.",
                    //    data = this._qualityModuleWorkflowService.FinalApproveQualityProcess(completeProjectSheetQualityProccessRequest.ProjectSheetQualityModuleId, completeProjectSheetQualityProccessRequest.UserId)
                    //}, JsonRequestBehavior.AllowGet);
                }
                if (!currentStation.Equals(ProcessingStageConstants.PAINT_STATION) && projectSheetQualityModule.FinalApprovalDoneBy != null)
                {
                    bool isAlreadyComplete = _qualityModuleWorkflowService.IsAlreadyInCompleteScan(projectSheet.Id);
                    if (currentStation.Equals(ProcessingStageConstants.RECHECK_STATION) && isAlreadyComplete == false)
                        //&& projectSheet.IsFinalApprove == null)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "This Project cannot be scanned as Completion. Please check if the project has been scanned on all stations from set to B/U and QA Offline has been approved.",
                            data = this._qualityModuleWorkflowService.FinalApproveQualityProcess(completeProjectSheetQualityProccessRequest.ProjectSheetQualityModuleId, completeProjectSheetQualityProccessRequest.UserId)
                        }, JsonRequestBehavior.AllowGet);
                    }
                    if(currentStation.Equals(ProcessingStageConstants.OFFLINE_STATION) && isAlreadyComplete == false)
                        //&& projectSheet.IsFinalApprove == null)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "This Project cannot be scanned as Completion. Please check if the project has been scanned on all stations from set to B/U and QA Offline has been approved.",
                            data = this._qualityModuleWorkflowService.FinalApproveQualityProcess(completeProjectSheetQualityProccessRequest.ProjectSheetQualityModuleId, completeProjectSheetQualityProccessRequest.UserId)
                        }, JsonRequestBehavior.AllowGet);
                    }
                    //if(currentStation.Equals(ProcessingStageConstants.RECHECK_STATION) && projectSheet.IsFinalApprove != null)
                    //{
                    //    return Json(new
                    //    {
                    //        success = false,
                    //        message = "This Project cannot be scanned as Completion. Please check if the project has been scanned on all stations from set to B/U and QA Offline has been approved.",
                    //        data = this._qualityModuleWorkflowService.FinalApproveQualityProcess(completeProjectSheetQualityProccessRequest.ProjectSheetQualityModuleId, completeProjectSheetQualityProccessRequest.UserId)
                    //    }, JsonRequestBehavior.AllowGet);
                    //}
                   
                }
                //var validationResult = this._qualityModuleWorkflowService.CanQualityProcessBeApproved(completeProjectSheetQualityProccessRequest.ProjectSheetQualityModuleId);
                //if (!validationResult.IsValid)
                //{
                //    return Json(new
                //    {
                //        success = false,
                //        message = validationResult.ValidationMessage,
                //        data = this._qualityModuleWorkflowService.GetQuestion(completeProjectSheetQualityProccessRequest.ProjectSheetQualityModuleId)
                //    }, JsonRequestBehavior.AllowGet);
                //}
                var projectSheetQualityModuleDTO = this._qualityModuleWorkflowService.FinalApproveQualityProcessComplete(completeProjectSheetQualityProccessRequest.ProjectSheetQualityModuleId, completeProjectSheetQualityProccessRequest.UserId);
              

                var qualityModule = _qualityModuleService.GetById(projectSheetQualityModule.QualityModuleId);
                if (qualityModule.Name == "Quality Module2")
                {
                    var canTrigger = true;//this._qualityModuleWorkflowService.CanTriggerScanCondition2ForFinalApproval(completeProjectSheetQualityProccessRequest.ProjectSheetQualityModuleId);

                    if (canTrigger)
                    {
                        _qualityModuleWorkflowService.ScanCompleteTrigger(completeProjectSheetQualityProccessRequest.ProjectSheetId, completeProjectSheetQualityProccessRequest.UserId);
                    }
                    var broadCastingData = this._stationService.PreparedDataForBroadCastingDailyProductionStatus(projectSheetQualityModule.ProjectSheetId);
                    this._stationService.BroadCastDailyProductionStatus("", broadCastingData, projectSheetQualityModule.ProjectSheet);

                }
                return Json(new
                {
                    success = true,
                    message = "This project has been successfully scanned on Completion Station.",
                    data = projectSheetQualityModuleDTO
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    //message = "The process cannot be continued because of error."
                    //message = "Internal server error!!! " + System.Environment.NewLine + ex.Message
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
        [UserIdAuthorize(Module = "")]
        [HttpPost]
        public JsonResult RecordAnswer(RecordAnswerRequest recordAnswerRequest)
        {
            try
            {
                // Check if quality process can be approved
                var validationResult = this._qualityModuleWorkflowService.CanAnswerBeRecorded(recordAnswerRequest.ProjectSheetQualityModuleDetailId);
                if (!validationResult.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = validationResult.ValidationMessage,
                        data = this._qualityModuleWorkflowService.GetQuestion(recordAnswerRequest.ProjectSheetQualityModuleDetailId)
                    }, JsonRequestBehavior.AllowGet);
                }

                var recordAnswerDTO = new RecordAnswerDTO()
                {
                    Comment = recordAnswerRequest.Comment,
                    EnteredValue = recordAnswerRequest.EnteredValue,
                    ProjectSheetQualityModuleDetailId = recordAnswerRequest.ProjectSheetQualityModuleDetailId,
                    QualityCheckResultId = recordAnswerRequest.QualityCheckResultId,
                    PicklistIds = recordAnswerRequest.PicklistIds
                };

                // Validate Answer
                validationResult = this._qualityModuleWorkflowService.ValidateAnswer(recordAnswerDTO);
                if (!validationResult.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = validationResult.ValidationMessage,
                        data = this._qualityModuleWorkflowService.GetQuestion(recordAnswerRequest.ProjectSheetQualityModuleDetailId)
                    }, JsonRequestBehavior.AllowGet);
                }

                // Record Answer
                var projectSheetQualityModuleDetailDTO = this._qualityModuleWorkflowService.RecordAnswer(recordAnswerDTO);

                var projectSheetQualityModule = _projectSheetQualityModuleRepository.TableAsNoTracking.FirstOrDefault(x => x.Id == recordAnswerRequest.ProjectSheetQualityModuleId);

                var qualityModule = _qualityModuleService.GetById(projectSheetQualityModule.QualityModuleId);

                if (qualityModule.Name == "Quality Module1")
                {
                    var canTriggerStation = _qualityModuleWorkflowService.CanTriggerScanCondition1(projectSheetQualityModuleDetailDTO.ProjectSheetQualityModuleId);
                    var qualityCheckResult = _projectSheetQualityModuleDetailRepository.TableAsNoTracking.FirstOrDefault(x => x.Id == recordAnswerRequest.ProjectSheetQualityModuleDetailId).QualityCheckResult.Name;
                    if (qualityCheckResult == "Passed")
                    {
                        if (canTriggerStation)
                        {
                            _qualityModuleWorkflowService.ScanTrigger(recordAnswerRequest.ProjectSheetId, recordAnswerRequest.UserId);
                        }
                    }
                }


                return Json(new
                {
                    success = true,
                    message = "Question has been answered successfully.",
                    data = projectSheetQualityModuleDetailDTO
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    //message = "The process cannot be continued because of error."
                    //message = "Internal server error!!! " + System.Environment.NewLine + ex.Message
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetAllPickList()
        {
            try
            {
                return Json(new
                {
                    success = true,
                    message = "QA picklist loaded successfully.",
                    data = this._qualityModuleWorkflowService.GetActivePickList().Select(c => new
                    {
                        Id = c.Id,
                        Name = c.Name,
                        PicklistTypeId = c.PicklistTypeId,
                        DisplayOrder = c.DisplayOrder
                    })
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    //message = "The process cannot be continued because of error."
                    //message = "Internal server error!!! " + System.Environment.NewLine + ex.Message
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetAllAdjustmentRootCauses()
        {
            try
            {
                return Json(new
                {
                    success = true,
                    message = "Adjustment root causes loaded successfully.",
                    data = this._qualityModuleWorkflowService.GetActiveAdjustmentRootCauses().Select(c => new
                    {
                        Id = c.Id,
                        Name = c.Name,
                        DisplayOrder = c.DisplayOrder
                    })
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    //message = "The process cannot be continued because of error."
                    //message = "Internal server error!!! " + System.Environment.NewLine + ex.Message
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetQualityModule1(string projectNumber, Guid qualityModuleId)
        {
            var projectSheetQualityModuleDTO = new ProjectSheetQualityModuleDTO();
            return PartialView("_QualityModule", projectSheetQualityModuleDTO);
        }

        public ActionResult GetQualityModule2(string projectNumber, Guid qualityModuleId)
        {
            var projectSheetQualityModuleDTO = new ProjectSheetQualityModuleDTO();
            return PartialView("_QualityModule", projectSheetQualityModuleDTO);
        }

        public JsonResult GetQualityStatus(string projectNumber, Guid qualityModuleId)
        {
            try
            {
                var qualityInspectionStatus = this._qualityModuleWorkflowService.GetQualityStatus(projectNumber, qualityModuleId);
                return Json(new
                {
                    data = qualityInspectionStatus,
                }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    //message = "The process cannot be continued because of error."
                    //message = "Internal server error!!! " + System.Environment.NewLine + ex.Message
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserIdAuthorize(Module = "")]
        [HttpPost]
        public JsonResult UploadIssueImage()
        {
            try
            {
                if (Request.Files.Count != 0)
                {
                    HttpPostedFileBase file = Request.Files[0] as HttpPostedFileBase;
                    var projectSheetQualityModuleDetailId = Guid.Parse(Request.Params["id"]);

                    var fileSize = file.ContentLength;
                    var fileExtension = Path.GetExtension(file.FileName).ToLower();

                    // Check if the Image is Valid
                    if (this._fileService.IsImageFileValid(fileExtension))
                    {
                        // Check if the Image is within MaxfileSize
                        if (this._fileService.IsFileSizeValid(fileSize))
                        {
                            // Base URl to Upload IssueImages
                            var baseUrl = ConfigurationManager.AppSettings["IssueImageUploadPath"];

                            // Set the ProjectSheetQualityModuleDetailId as FolderName to upload images
                            var fileUploadFolder = projectSheetQualityModuleDetailId;


                            var fileUploadResult = this._fileService.SaveFile(baseUrl, fileUploadFolder.ToString(), file);

                            // Save url and ProjectSheetQualityModuleDetailId to QAIssuesImage Table
                            var result = this._qualityModuleWorkflowService.RecordIssueImage(projectSheetQualityModuleDetailId, fileUploadResult.UploadPath);

                            if (result)
                            {
                                return Json(new
                                {
                                    success = true,
                                    message = "Image Uploaded Successfully",
                                    data = this._qualityModuleWorkflowService.GetQuestion(projectSheetQualityModuleDetailId)
                                }, JsonRequestBehavior.AllowGet);
                            }
                            else
                            {
                                return Json(new
                                {
                                    success = false,
                                    message = "Failed to Upload Image"
                                }, JsonRequestBehavior.AllowGet);
                            }
                        }
                        else
                        {
                            return Json(new
                            {
                                success = false,
                                message = "File Size is Invalid"
                            }, JsonRequestBehavior.AllowGet);
                        }
                    }
                    else
                    {
                        return Json(new
                        {
                            success = false,
                            message = "File is Invalid"
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                        message = "No file Found"
                    }, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    //message = "The process cannot be continued because of error."
                    //message = "Internal server error!!! " + System.Environment.NewLine + ex.Message
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserIdAuthorize(Module = "")]
        [HttpPost]
        public JsonResult SaveIssueImage(QAIssueImageDTO model)
        {
            try
            {
                if (string.IsNullOrEmpty(model.Base64String))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Image File Not Found"
                    }, JsonRequestBehavior.AllowGet);
                }

                var imageData = model.Base64String.Substring(22);  // remove data:image/png;base64,

                byte[] imageBytes = Convert.FromBase64String(imageData);

                Image image;
                using (MemoryStream ms = new MemoryStream(imageBytes))
                {
                    image = Image.FromStream(ms);
                }

                var filename = Guid.NewGuid().ToString().Substring(0, 10) + ".jpg";

                //Check if the Image is within MaxfileSize
                if (this._fileService.IsFileSizeValid(imageBytes.Length))
                {
                    // Base URl to Upload IssueImages
                    var baseUrl = ConfigurationManager.AppSettings["IssueImageUploadPath"];

                    // Set the ProjectSheetQualityModuleDetailId as FolderName to upload images
                    var fileUploadFolder = model.ProjectSheetQualityModuleDetailId;


                    var fileUploadResult = this._fileService.SaveBase64Image(baseUrl, fileUploadFolder.ToString(), filename, imageBytes);

                    // Save url and ProjectSheetQualityModuleDetailId to QAIssuesImage Table
                    var result = this._qualityModuleWorkflowService.RecordIssueImage(model.ProjectSheetQualityModuleDetailId, fileUploadResult.UploadPath);

                    if (result)
                    {
                        return Json(new
                        {
                            success = true,
                            message = "Image Uploaded Successfully",
                            data = this._qualityModuleWorkflowService.GetQuestion(model.ProjectSheetQualityModuleDetailId)
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Failed to Upload Image"
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    return Json(new
                    {
                        Success = false,
                        Message = "File Size is Invalid"
                    }, JsonRequestBehavior.AllowGet);
                }


                ////if (model.ImageFile != null && model.ImageFile.ContentLength > 0)
                ////{
                ////    var fileSize = model.ImageFile.ContentLength;
                ////    var fileExtension = Path.GetExtension(model.ImageFile.FileName).ToLower();

                ////    // Check if the Image is Valid
                ////    if (this._fileService.IsImageFileValid(fileExtension))
                ////    {
                ////        // Check if the Image is within MaxfileSize
                ////        if(this._fileService.IsFileSizeValid(fileSize))
                ////        {
                ////            // Base URl to Upload IssueImages
                ////            var baseUrl = ConfigurationManager.AppSettings["IssueImageUploadPath"];

                ////            // Set the ProjectSheetQualityModuleDetailId as FolderName to upload images
                ////            var fileUploadFolder = model.ProjectSheetQualityModuleDetailId;


                ////            var fileUploadResult = this._fileService.SaveFile(baseUrl, fileUploadFolder.ToString(), model.ImageFile);

                ////            // Save url and ProjectSheetQualityModuleDetailId to QAIssuesImage Table
                ////            var result = this._qualityModuleWorkflowService.RecordIssueImage(model.ProjectSheetQualityModuleDetailId, fileUploadResult.UploadPath);

                ////            if(result)
                ////            {
                ////                return Json(new
                ////                {
                ////                    success = true,
                ////                    message = "Image Uploaded Successfully"
                ////                }, JsonRequestBehavior.AllowGet);
                ////            }
                ////            else
                ////            {
                ////                return Json(new
                ////                {
                ////                    success = false,
                ////                    message = "Failed to Upload Image"
                ////                }, JsonRequestBehavior.AllowGet);
                ////            }
                ////        }
                ////        else
                ////        {
                ////            return Json(new
                ////            {
                ////                Success = false,
                ////                Message = "Invalid File Size"
                ////            }, JsonRequestBehavior.AllowGet);
                ////        }
                ////    }
                ////    else
                ////    {
                ////        return Json(new
                ////        {
                ////            Success = false,
                ////            Message = "Invalid File Extension"
                ////        }, JsonRequestBehavior.AllowGet);
                ////    }
                ////}
                ////else
                ////{
                ////    return Json(new
                ////    {
                ////        success = true,
                ////        message = "No file Found"
                ////    }, JsonRequestBehavior.AllowGet);
                ////}

            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    //message = "The process cannot be continued because of error."
                    //message = "Internal server error!!! " + System.Environment.NewLine + ex.Message
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }


        [UserIdAuthorize(Module = "")]
        [HttpPost]
        public JsonResult ResetQuestion(ResetQuestionRequestDTO resetQuestionRequest)
        {
            try
            {
                // Check if Question can be marked as in repair      
                var validationResult = this._qualityModuleWorkflowService.CanQuestionBeReset(resetQuestionRequest.ProjectSheetQualityModuleDetailId);
                if (!validationResult.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = validationResult.ValidationMessage,
                        data = this._qualityModuleWorkflowService.GetQuestion(resetQuestionRequest.ProjectSheetQualityModuleDetailId)
                    }, JsonRequestBehavior.AllowGet);
                }

                // Mark question as in repair
                var projectSheetQualityModuleDetailDTO = this._qualityModuleWorkflowService.ResetQuestion(resetQuestionRequest.ProjectSheetQualityModuleDetailId);
                var projectSheetQualityModule = _projectSheetQualityModuleRepository.TableAsNoTracking.FirstOrDefault(x => x.Id == projectSheetQualityModuleDetailDTO.ProjectSheetQualityModuleId);

                var qualityModule = _qualityModuleService.GetById(projectSheetQualityModule.QualityModuleId);

                if (qualityModule.Name == "Quality Module1")
                {
                    var canTrigger = _qualityModuleWorkflowService.CanTriggerScanCondition2(projectSheetQualityModuleDetailDTO.ProjectSheetQualityModuleId);

                    if (canTrigger == false)
                    {
                        _qualityModuleWorkflowService.UndoScanTrigger(resetQuestionRequest.ProjectSheetId, resetQuestionRequest.UserId);
                    }
                }

                return Json(new
                {
                    success = true,
                    message = "Question Reset Successfully",
                    data = projectSheetQualityModuleDetailDTO
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    //message = "The process cannot be continued because of error."
                    //message = "Internal server error!!! " + System.Environment.NewLine + ex.Message
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }


        [UserIdAuthorize(Module = "")]
        [HttpPost]
        public JsonResult MarkQualityModuleAsUnApproved(MarkQualityModuleAsUnApprovedRequestDTO model)
        {
            try
            {
                // Check if Question can be marked as not approved      
                var validationResult = this._qualityModuleWorkflowService.CanQualityModuleBeMarkedAsUnApproved(model.ProjectSheetQualityModuleId);
                if (!validationResult.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = validationResult.ValidationMessage,
                    }, JsonRequestBehavior.AllowGet);
                }

                // Mark question as not approved
                var projectSheetQualityModuleDTO = this._qualityModuleWorkflowService.MarkQualityModuleAsUnApproved(model.ProjectSheetQualityModuleId);
                var projectSheetQualityModule = _projectSheetQualityModuleRepository.TableAsNoTracking.FirstOrDefault(x => x.Id == model.ProjectSheetQualityModuleId);

                //var qualityModule = _qualityModuleService.GetById(projectSheetQualityModule.QualityModuleId);

                //if (qualityModule.Name == "Quality Module1")
                //{
                //    var canTrigger = this._qualityModuleWorkflowService.CanTriggerScanCondition2(model.ProjectSheetQualityModuleId);
                //    if (canTrigger == true)
                //    {
                //        _qualityModuleWorkflowService.UndoScanTrigger(model.ProjectSheetId, model.UserId);
                //    }
                //}

                return Json(new
                {
                    success = true,
                    message = "Quality Module Marked as Unapproved Successfully",
                    data = projectSheetQualityModuleDTO
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    //message = "The process cannot be continued because of error."
                    //message = "Internal server error!!! " + System.Environment.NewLine + ex.Message
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetIssueRemainingPDFForPrint(string projectNumber, Guid qualityModuleId)
        {
            var result = _qualityModuleWorkflowService.GetIssueRemainingPDFForPrintModalWithProjectNumber(projectNumber, qualityModuleId);
            return View(result);
        }

        [HttpGet]
        // [UserIdAuthorize(Module = "")]
        public string GetIssueRemainingPDF(string projectNumber, Guid qualityModuleId)
        {
            // c.QualityModuleId == qualityModuleId            
            if (string.IsNullOrEmpty(projectNumber) || qualityModuleId == null || Guid.Empty.Equals(qualityModuleId))
            {
                return null;
            }

            var result = _qualityModuleWorkflowService.GetIssueRemainingPDFForPrintModalWithProjectNumber(projectNumber, qualityModuleId);
            if (result == null)
            {
                return null;
            }

            var pdfResult = new Rotativa.ActionAsPdf("GetIssueRemainingPDFForPrint", new { projectNumber, qualityModuleId })
            {
                CustomSwitches =
                    "--footer-left \" Page: [page] of [toPage]" +
                    " | Issues Remaining: " + result.NumberOfIssueRemaing.ToString() +
                    " | Printed Date: " + result.PrintedDate.ToShortDateString() +
                    " | Skipped Questions: " + result.NumberOfSkippedQuestion.ToString() +
                    " | Project Number: " + result.ProjectNumber +
                    " | " + result.QualityModuleTypeName + "\" " +

                  " --footer-line --footer-font-size \"8\" --footer-spacing 1 --footer-font-name \"Segoe UI\""


            };

            byte[] applicationPDFData = pdfResult.BuildPdf(ControllerContext);
            string base64EncodedPDF = System.Convert.ToBase64String(applicationPDFData);


            return base64EncodedPDF;
        }
        public ActionResult GetVariantOptionPdfForPrint(string projectSheetId)
        {
            var result = _engineerProjectSheetDetailService.GetRelevantVariantOptionByProjectSheet(projectSheetId);
            VariantOptionPdfDTO model = new VariantOptionPdfDTO();
            model.DateTime = DateTime.Now.ToString();
            model.variantOptionDTO = result;
            model.ProjectNumber = projectSheetId;
            return View(model);
        }
        [HttpGet]
        public string GetVariantOptionPdf(string projectSheetId)
        {
            if (string.IsNullOrEmpty(projectSheetId))
            {
                return null;
            }

            var result = _engineerProjectSheetDetailService.GetRelevantVariantOptionByProjectSheet(projectSheetId);
            if (result == null)
            {
                return null;
            }
            //string projectNum = "hh";

            var Result = new Rotativa.ActionAsPdf("GetVariantOptionPdfForPrint", new { projectSheetId })
            {
                CustomSwitches =
                    "--footer-left \" Page: [page] of [toPage]" +
                    " | Printed Date: " + DateTime.Now.ToString() + "\" " +
                  " --footer-line --footer-font-size \"8\" --footer-spacing 1 --footer-font-name \"Segoe UI\""


            };

            byte[] applicationPDFData = Result.BuildPdf(ControllerContext);
            string base64EncodedPDF = System.Convert.ToBase64String(applicationPDFData);


            return base64EncodedPDF;
        }

        [HttpGet]
        public JsonResult GetQuestionFilesPDF(Guid questionId)
        {

            try
            {
                // Check if Question can be marked as not approved      
                var result = _truckFamilyQuestionManagementFileRepository;

                return Json(new
                {
                    success = true,
                    message = "Quality Module Marked as Unapproved Successfully",
                    data = ""
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString(), ex);
                return Json(new
                {
                    success = false,
                    //message = "The process cannot be continued because of error."
                    //message = "Internal server error!!! " + System.Environment.NewLine + ex.Message
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}