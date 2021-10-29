using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class QuestionFilesViewDTO
    {
        public Guid? Id { get; set; }
        [Required]
        public Guid QualityModuleQuestionId { get; set; }
        public string FileURL { get; set; }
        public string DisplayFileName { get; set; }
        public string DisplayFileSize { get; set; }
        public string FileSelectionName { get; set; }
        public string DisplayFileExtension { get; set; }
        public bool IsActive { get; set; }
        public string ExtensionAllowed { get; set; }
        public string AllowedFileSize { get; set; }
        public string Info { get; set; }
    }
}
