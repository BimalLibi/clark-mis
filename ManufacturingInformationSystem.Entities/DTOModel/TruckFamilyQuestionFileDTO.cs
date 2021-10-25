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
        public Guid? Id { get; set; }

        [Required]
        public Guid TruckFamilyQualityModuleQuestionId { get; set; }

        public string PDFFileURL { get; set; }
        public string VideoFileURL { get; set; }


    }
}
