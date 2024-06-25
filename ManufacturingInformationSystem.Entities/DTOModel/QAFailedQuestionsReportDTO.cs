using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class QAFailedQuestionsReportDto
    {
        public DateTime ScannedDate { get; set; }
        public string ProjectNumber { get; set; }
        public string SerialNumber { get; set; }
        public string Question { get; set; }
        public string Category { get; set; }
        public string Severity { get; set; }
        public string Comment { get; set; }
        public string PickList { get; set; }
        public string TruckFamilyName { get; set; }
        public Guid ProjectSheetQualityModuleDetailId { get; set; }
        public decimal? FailedValue { get; set; }
        public string AdjustCategory { get; set; }
    }
    public class ExportQAFailedQuestionsReportDto
    {
        public DateTime ScannedDate { get; set; }
        public string ProjectNumber { get; set; }
        public string SerialNumber { get; set; }
        public string Question { get; set; }
        public string Category { get; set; }
        public string Severity { get; set; }
        public string Comment { get; set; }
        public string PickList { get; set; }
        public string TruckFamilyName { get; set; }
        public string AdjustCategory { get; set; }
    }
    public class ExportPickListDto
    {
        public Guid ProjectSheetQualityModuleDetailId { get; set; }
        public string PickList { get; set; }
    }
}
