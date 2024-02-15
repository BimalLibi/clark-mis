using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service
{
    public interface IQualityModuleWorkflowService
    {
        ProjectSheetQualityModuleDTO GetProjectSheetQualityModuleQuestions(string projectNumber, Guid qualityModuleId);
        ProjectSheetQualityModuleDTO GetProjectSheetQualityModuleQuestionsByProjectSheetQualityModuleId(Guid projectSheetQualityModuleId);
        ProjectSheetQualityModuleDTO StartQualityProcess(string projectNumber, Guid qualityModuleId);
        ProcessSheetQualityModuleValidationDTO CanQualityProcessBeStarted(string projectNumber, Guid qualityModuleId);
        ProjectSheetQualityModuleQuestionDTO GetQuestion(Guid projectSheetQualityModuleDetailId);
        ProcessSheetQualityModuleValidationDTO CanQuestionBeMovedToCheckAtFinal(Guid projectSheetQualityModuleDetailId);
        ProjectSheetQualityModuleQuestionDTO MarkAsCheckAtFinalQuestion(Guid projectSheetQualityModuleDetailId, string comment, decimal? enteredValue, List<Guid> picklistIds);
        ProcessSheetQualityModuleValidationDTO CanQuestionBeMarkedAsNotCheckAtFinal(Guid projectSheetQualityModuleDetailId);
        ProjectSheetQualityModuleQuestionDTO MarkQuestionAsNotCheckAtFinal(Guid projectSheetQualityModuleDetailId);
        ProjectSheetQualityModuleQuestionDTO SkipQuestion(Guid projectSheetQualityModuleDetailId, string comment);
        ProcessSheetQualityModuleValidationDTO CanQuestionBeSkipped(Guid projectSheetQualityModuleDetailId);
        ProjectSheetQualityModuleQuestionDTO MarkQuestionAsInRepair(Guid projectSheetQualityModuleDetailId, string comment);
        ProcessSheetQualityModuleValidationDTO CanQuestionBeMarkedAsInRepair(Guid projectSheetQualityModuleDetailId);
        ProjectSheetQualityModuleQuestionDTO MarkQuestionAsFixed(Guid projectSheetQualityModuleDetailId, Guid adjustmentRootCauseId, string comment);
        ProcessSheetQualityModuleValidationDTO CanQuestionBeMarkedAsFixed(Guid projectSheetQualityModuleDetailId);
        ProcessSheetQualityModuleValidationDTO CanQuestionBeMarkedAsNotFixed(Guid projectSheetQualityModuleDetailId);
        ProjectSheetQualityModuleQuestionDTO MarkQuestionAsNotFixed(Guid projectSheetQualityModuleDetailId, string comment);
        ProcessSheetQualityModuleValidationDTO CanQuestionBeMarkedAsVerified(Guid projectSheetQualityModuleDetailId);
        ProjectSheetQualityModuleQuestionDTO MarkQuestionAsVerified(Guid projectSheetQualityModuleDetailId, string comment, decimal? enteredValue, List<Guid> picklistIds);
        ProcessSheetQualityModuleValidationDTO CanQualityProcessBeApproved(Guid projectSheetQualityModuleId);
        ProjectSheetQualityModuleDTO ApproveQualityProcess(Guid projectSheetQualityModuleId, Guid userId);
        ProjectSheetQualityModuleDTO FinalApproveQualityProcess(Guid projectSheetQualityModuleId, Guid userId);
        ProjectSheetQualityModuleDTO FinalApproveQualityProcessComplete(Guid projectSheetQualityModuleId, Guid userId);
        bool IsAlreadyInCompleteScan(Guid ProjectSheetId);
        List<QAPicklist> GetActivePickList();
        List<AdjustmentRootCause> GetActiveAdjustmentRootCauses();
        ProcessSheetQualityModuleValidationDTO CanAnswerBeRecorded(Guid projectSheetQualityModuleDetailId);
        ProjectSheetQualityModuleQuestionDTO RecordAnswer(RecordAnswerDTO recordAnswerDTO);
        ProcessSheetQualityModuleValidationDTO ValidateAnswer(RecordAnswerDTO recordAnswerDTO);
        ProcessSheetQualityModuleValidationDTO ValidateVerification(RecordAnswerDTO recordAnswerDTO);
        QualityInspectionStatusDTO GetQualityStatus(string projectNumber, Guid qualityModuleId);
        ProjectSheetQualityModuleQuestionDTO UpdateIssueComment(Guid projectSheetQualityModuleDetailId, string comment);
        bool RecordIssueImage(Guid projectSheetQualityModuleDetailId, string targetFolderPath);
        ProcessSheetQualityModuleValidationDTO CanQuestionBeReset(Guid projectSheetQualityModuleDetailId);
        ProjectSheetQualityModuleQuestionDTO ResetQuestion(Guid projectSheetQualityModuleDetailId);

        ProcessSheetQualityModuleValidationDTO CanQualityModuleBeMarkedAsUnApproved(Guid projectSheetQualityModuleDetailId);
        ProjectSheetQualityModuleDTO MarkQualityModuleAsUnApproved(Guid projectSheetQualityModuleId);
        List<ProjectSheetQualityModuleQuestionDTO> GetProjectSheetQualityModuleQuestionsForSearch(string projectNumber, Guid qualityModuleId);
        QualityModuleWorkflowIssueRemaningPrintDTO GetIssueRemainingPDFForPrintModal(Guid projectSheetId);
        QualityModuleWorkflowIssueRemaningPrintDTO GetIssueRemainingPDFForPrintModalWithProjectNumber(string projectNumber, Guid qualityModuleId);
        ProjectSheetQualityModuleQuestionDTO MarkQuestionAsNotVerified(Guid projectSheetQualityModuleDetailId);
        ProcessSheetQualityModuleValidationDTO CanQuestionBeMarkedAsNotVerified(Guid projectSheetQualityModuleDetailId);
        bool CanTriggerScanCondition1(Guid projectSheetQualityModuleId);
        bool CanTriggerScanCondition2(Guid projectSheetQualityModuleId);
        bool CanTriggerScanCondition2ForFinalApproval(Guid projectSheetQualityModuleId);
        void ScanTrigger(Guid projectSheetId, Guid userId);
        void ScanCompleteTrigger(Guid projectSheetId, Guid userId);
        void UndoScanTrigger(Guid projectSheetId, Guid userId);
        ProcessSheetQualityModuleReturnToAdjustValidationDTO CanReturnToAdjust(Guid projectSheetQualityModuleId);
        void SendBackToRecheckOnApprove(Guid projectSheetQualityModuleId);
        ProcessSheetQualityModuleReturnToAdjustValidationDTO CanUpdateReturnToAdjust(Guid projectSheetQualityModuleId);
        void ReturnToAdjust(Guid projectSheetQualityModuleId);
        void SendBackToRecheck(Guid projectSheetQualityModuleId);
        QualityModuleReturnToAdjustStatusDTO GetReturnToAdjustStatus(string projectNumber, Guid qualityModuleId);
        ProcessSheetQualityModuleReturnToAdjustValidationDTO CanSendBackToRecheck(Guid projectSheetQualityModuleId);
    }
}
