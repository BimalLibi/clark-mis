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
    }
}
