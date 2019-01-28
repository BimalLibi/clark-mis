using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.Constants
{
    public class QualityStatusConstants
    {
        public static string NOT_STARTED = "Quality Inspection Not Started";
        public static string ISSUE_RAISED = "Quality Inspection Started With Issue";
        public static string STARTED = "Quality Inspection Started Without Issue / With Issue And Checked In";
        public static string APPROVED = "Quality Inspection Approved";
    }
}
