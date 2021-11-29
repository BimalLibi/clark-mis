using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class QualityModuleReport7ExportDTO
    {
        public string Project { get; set; }
        [DisplayName("Serial Number")]
        public string SerialNumber { get; set; }
        [DisplayName("Closed Date")]
        public string ProjectCloseDate { get; set; }
        [DisplayName("Truck Family")]
        public string TruckFamily { get; set; }
        [DisplayName("QA Person")]
        public string QAPerson { get; set; }
        public string Comment { get; set; }

    }
}
