using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class ProjectSheetQualityModuleDTO
    {
        public Guid Id { get; set; }
        public Guid ProjectSheetId { get; set; }
        public string ProjectNumber { get; set; }
        public Guid QualityModuleId { get; set; }
        public string QualityModuleName { get; set; }

        public DateTime? FinalApprovalDoneDateTime { get; set; }
        public string FinalApprovalDoneBy { get; set; }

        public List<ProjectSheetQualityModuleQuestionDTO> ProjectSheetQualityModuleDetailDTOs { get; set; }
    }

    public class ProjectSheetQualityModuleQuestionDTO
    {
        public Guid Id { get; set; }
        public Guid ProjectSheetQualityModuleId { get; set; }
        public Guid TruckFamilyQualityModuleQuestionId { get; set; }
        public string Question { get; set; }
        public Guid? PickListTypeId { get; set; }
        public Guid? QualityCheckResultId { get; set; }
        public string QualityCheckResultName { get; set; }
        public int SequenceNumber { get; set; }
        public Guid? TruckFamilyQualityModuleQuestionRangeId { get; set; }
        public decimal? UpperLimit { get; set; }
        public decimal? LowerLimit { get; set; }
        public string Comment { get; set; }
        public Guid? QualityInspectorId { get; set; }
        public string QualityInspectorName { get; set; }
        public DateTime? InspectedDateTime { get; set; }
        public Guid? QualityRepairPersonId { get; set; }
        public string QualityRepairPersonName { get; set; }
        public DateTime? RepairPersonAssignedDateTime { get; set; }
        public decimal? InputValue { get; set; }
        public decimal? FailedValue { get; set; }

        public bool? HadIssue { get; set; }
        public bool? AllowCheckInAtFinal { get; set; }
        public DateTime? MovedToCheckInAtFinalDateTime { get; set; }
        public bool? MovedToCheckInAtFinal { get; set; }
        public Guid? MovedToCheckInAtFinalById { get; set; }
        public bool? IsSkipped { get; set; }
        public bool? IsFixed { get; set; }
        public DateTime? FixedDateTime { get; set; }
        public Guid? AdjustmentRootCauseId { get; set; }
        public bool? IsVerified { get; set; }
        public Guid? VerifiedById { get; set; }
        public string VerifiedByName { get; set; }
        public DateTime? VerifiedDateTime { get; set; }
        public string QuestionType { get; set; }
        public Guid QuestionTypeId { get; set; }

        public List<ProjectSheetQualityModuleQuestionPickListDTO> ProjectSheetQualityModuleQuestionPickListDTOs { get; set; }
        public List<ProjectSheetQualityModuleQuestionIssueImagesDTO> ProjectSheetQualityModuleQuestionIssueImagesDTOs { get; set; }
        public string InspectionProcess { get; set; }
        public List<QuestionFilesViewDTO> QuestionFiles { get; set; }
        public int RepairCount { get; set; }
    }

    public class ProjectSheetQualityModuleQuestionPickListDTO
    {
        public Guid PickListId { get; set; }
        public string PicklistName { get; set; }
    }

    public class ProjectSheetQualityModuleQuestionIssueImagesDTO
    {
        // QAIssueImagesId
        public Guid Id { get; set; }
        public string ImageUrl { get; set; }
    }
}
