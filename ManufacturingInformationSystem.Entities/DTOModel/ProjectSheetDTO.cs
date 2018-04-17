using LinqToExcel.Attributes;
using Repository.Identity;
using Repository.Pattern.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.Model
{
    public class ProjectSheetDTO
    {

        [ExcelColumn("SEQ")]
        public int SequenceNumber { get; set; }

        [ExcelColumn("CMHC_PJCT")]
        public string ProjectNumber { get; set; }

        [ExcelColumn("SERIAL NUMBER")]
        public string SerialNumber { get; set; }

        [ExcelColumn("PLANNED SET DATE")]
        public DateTime PlannedSetDate { get; set; }

        [ExcelColumn("ACTUAL SET DATE")]
        public DateTime? ActualSetDate { get; set; }

        [ExcelColumn("PLANNED OFFLINE DATE")]
        public DateTime? PlannedOfflineDate { get; set; }

        [ExcelColumn("ACTUAL OFF LINE DATE")]
        public DateTime? ActualOfflineDate { get; set; }

        [ExcelColumn("PRODUCTION COMPLETE DATE")]
        public DateTime? ProductionCompleteDate { get; set; }

        [ExcelColumn("PROJECT CLOSE DATE")]
        public DateTime? ProjectCloseDate { get; set; }

        [ExcelColumn("PROMISE DATE")]
        public DateTime? PromiseDate { get; set; }

        [ExcelColumn("MODEL")]
        public string Model { get; set; }

        [ExcelColumn("SOLD/ FS")]
        public string SOLDFS { get; set; }

        [ExcelColumn("EST COST")]
        public Decimal EstimatedCost { get; set; }

        [ExcelColumn("PROD ORDER STATUS")]
        public string ProductionOrdersStatus { get; set; }

        [ExcelColumn("JOB CARD")]
        public string  JobCard { get; set; }

        [ExcelColumn("NOTES")]
        public string Notes { get; set; }

        [ExcelColumn("MFG NOTES")]
        public string MFGNotes { get; set; }
    }


    public class SequenceNumberDTO
    {
        public Guid Id { get; set; }
        public int SequenceNumber { get; set; }
        public bool Proposed { get; set; }
    }
}