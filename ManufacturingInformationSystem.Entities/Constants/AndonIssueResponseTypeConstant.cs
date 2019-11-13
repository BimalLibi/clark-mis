using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.Constants
{
    public class AndonIssueResponseTypeConstant
    {
        public static string MANUAL_RESPONSE = "ManualResponse";
        public static string CATEGORY_CHANGED = "CategoryChanged";
        public static string ISSUE_LEVEL_OR_COMMENT_CHANGED = "IssueLevelOrCommentChanged";
        public static string SHIFT_END = "ShiftEnd";
        public static string PROBLEM_RESOLVED = "ProblemResolved";
    }
}
