using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class TruckFamilyQuestionFileDTO
    {
        [Required]
        public Guid QuestionId { get; set; }

        [Required]
        public SaveFileDTO SaveFileDTO { get; set; }

        [Required]
        public string FileSectionName { get; set; }
        public string DisplayFileName { get; set; }
        public int DisplayFileSize { get; set; }
        public string DisplayFileExtension { get; set; }
    }
}
