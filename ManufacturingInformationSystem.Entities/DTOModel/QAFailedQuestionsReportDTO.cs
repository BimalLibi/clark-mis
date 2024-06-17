using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class QAFailedQuestionsReportDTO
    {
        public DateTime ScannedDate { get; set; }
        public string ProjectNumber { get; set; }
        public string SerialNumber { get; set; }
        public string Question { get; set; }
        public string Category { get; set; }
        public string Severity { get; set; }
        public string Comment { get; set; }
        public string TruckFamilyName { get; set; }
    }
}
