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
        ProjectSheetQualityModuleDTO StartQualityProcess(string projectNumber, Guid qualityModuleId);
        ProcessSheetQualityModuleValidationDTO CanQualityProcessBeStarted(string projectNumber, Guid qualityModuleId);
        ProjectSheetQualityModuleQuestionDTO GetQuestion(Guid projectSheetQualityModuleDetailId);
        ProjectSheetQualityModuleQuestionDTO SkipQuestion(Guid projectSheetQualityModuleDetailId);
        ProcessSheetQualityModuleValidationDTO CanQuestionBeSkipped(Guid projectSheetQualityModuleDetailId);
        ProjectSheetQualityModuleQuestionDTO MarkQuestionAsInRepair(Guid projectSheetQualityModuleDetailId);
        ProcessSheetQualityModuleValidationDTO CanQuestionBeMarkedAsInRepair(Guid projectSheetQualityModuleDetailId);
        ProjectSheetQualityModuleQuestionDTO MarkQuestionAsFixed(Guid projectSheetQualityModuleDetailId, Guid adjustmentRootCauseId);
        ProcessSheetQualityModuleValidationDTO CanQuestionBeMarkedAsFixed(Guid projectSheetQualityModuleDetailId);
        ProcessSheetQualityModuleValidationDTO CanQuestionBeMarkedAsNotFixed(Guid projectSheetQualityModuleDetailId);
        ProjectSheetQualityModuleQuestionDTO MarkQuestionAsNotFixed(Guid projectSheetQualityModuleDetailId);
        ProcessSheetQualityModuleValidationDTO CanQuestionBeMarkedAsVerified(Guid projectSheetQualityModuleDetailId);
        ProjectSheetQualityModuleQuestionDTO MarkQuestionAsVerified(Guid projectSheetQualityModuleDetailId);
        ProcessSheetQualityModuleValidationDTO CanQualityProcessBeApproved(Guid projectSheetQualityModuleId);
        ProjectSheetQualityModuleDTO ApproveQualityProcess(Guid projectSheetQualityModuleId);
        List<QAPicklist> GetActivePickList();
        List<AdjustmentRootCause> GetActiveAdjustmentRootCauses();
        ProcessSheetQualityModuleValidationDTO CanAnswerBeRecorded(Guid projectSheetQualityModuleDetailId);
        ProjectSheetQualityModuleQuestionDTO RecordAnswer(RecordAnswerDTO recordAnswerDTO);
        ProcessSheetQualityModuleValidationDTO ValidateAnswer(RecordAnswerDTO recordAnswerDTO);
    }
}
