using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class QAIssueImageDTO
    {
        public Guid ProjectSheetQualityModuleDetailId { get; set; }
        public string Base64String { get; set; }
        public HttpPostedFileBase ImageFile { get; set; }
    }
}
