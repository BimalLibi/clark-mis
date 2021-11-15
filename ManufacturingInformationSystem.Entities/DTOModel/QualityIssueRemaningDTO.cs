using ManufacturingInformationSystem.Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class QualityIssueRemaningDTO
    {
        public Guid QualityModuleDetailId { get; set; }
        public string Questions { get; set; }
        public string RepairedBy { get; set; }
        public string QAInspector { get; set; }
        public string Comment { get; set; }
        public List<string> IssueImages { get; set; }
        //public List<QAIssueImages> QAIssueImages { get; set; }
        public string HasIssueImage { get { return this.IssueImages.Any() ? "Yes" : "No"; } }

        public string QuestionTypeName { get; set; }
        public QualityIssueRemaningQuestionTypeAnswerDTO QuestionAnswer { get; set; }
    }

    public class QualityIssueRemaningQuestionTypeAnswerDTO
    {        
        public string PASSFAIL_WITH_PICKLIST_Answer { get; set; }
        public string INPUT_VALUE_WITH_RANGE_UpperLimit { get; set; }
        public string INPUT_VALUE_WITH_RANGE_LowerLimit { get; set; }
        public string INPUT_VALUE_WITH_RANGE_InputValue { get; set; }
        public string INPUT_VALUE_WITH_RANGE_FailedValue { get; set; }

        public string PASSFAIL_WITH_INPUT_BOX_OldValue { get; set; }
        public string PASSFAIL_WITH_INPUT_BOX_NewValue { get; set; }
        public bool IS_INPUT_VALUE_WITH_RANGE { get; set; } = false;
        public bool IS_PASSFAIL_WITH_PICKLIST { get; set; } = false;
        public bool IS_PASSFAIL_WITH_INPUT_BOX { get; set; } = false;
        public bool IS_PASSFAIL { get; set; } = false;
    }
}
