using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class QAModuleDTO
    {
        public string TruckFamily { get; set; }
        public string ModuleName { get; set; }

    }

    public class QAQuestionListDTO
    {
        public List<QAQuestionDTO> Items { get; set; }

    }
    public class QAQuestionDTO
    {
        public Guid QuestionId { get; set; }
    }

    public class QuestionDTO
    {
        public Guid Id { get; set; }

        public Guid TruckFamilyQualityModuleQuestionSetId { get; set; }

        public string Question { get; set; }

        public Guid QuestionTypeId { get; set; }
        public bool QuestionIsActive { get; set; }

        public bool AllowCheckInAtFinal { get; set; }
        public Guid CategoryId { get; set; }
        public Guid SeverityId { get; set; }
        public Guid? PicklistTypeId { get; set; }
        public bool? IsRangePerModel { get; set; }
        public decimal UpperLimit { get; set; }
        public decimal  LowerLimit { get; set; }
        public Guid TruckModelId { get; set; }
        public List<QuestionRangeDTO> QuestionRanges { get; set; }
        public bool HasBeenReferenced { get; set; }        
        public string InspectionProcess { get; set; }
    }

    public class QuestionRangeDTO
    {
        public Guid? TruckModelId { get; set; }
        public string ModelName { get; set; }
        public bool IsActiveRange { get; set; }
        public decimal UpperLimit { get; set; }
        public decimal LowerLimit { get; set; }

    }
    public class isRangeObjectNull
    {
        public bool isObjNull { get; set; } 
    }
}
