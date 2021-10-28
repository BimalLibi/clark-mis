using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class QuestionFilesViewInfoDTO
    {
        public List<QuestionFilesViewDTO> QuestionFileList { get; set; }
        public Guid QuestionId { get; set; }
    }
}
