using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class QuestionFilesViewDTO
    {
        public Guid QualityModuleQuestionId { get; set; }
        public string PDFFileURL { get; set; }
        public string VideoFileURL { get; set; }
        public Guid Id { get; set; }
    }
}
