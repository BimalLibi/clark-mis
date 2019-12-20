using ManufacturingInformationSystem.Entities.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class TaktTimeDTO
    {
        public Guid Id { get; set; }
        public int ShiftDuration { get; set; }
        public decimal HVRate { get; set; }
        public decimal LVRate { get; set; }
        public int HVLineStopGoal { get; set; }
        public int LVLineStopGoal { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public Guid AndonLocationId { get; set; }
        public int HVLineTarget { get; set; }
        public int LVLineTarget { get; set; }
        public int ProductionDays { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? ModifiedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
    public class TaktTimeListDTO
    {
        public int ShiftDuration { get; set; }
        public decimal HVRate { get; set; }
        public decimal LVRate { get; set; }
        public int HVLineStopGoal { get; set; }
        public int LVLineStopGoal { get; set; }

        public string MonthYear { get; set; }
        public Guid HVTaktTimeId { get; set; }
        public int HVTarget { get; set; }
        public Guid LVTaktTimeId { get; set; }
        public int LVTarget { get; set; }
        public DateTime MonthYearDateTime { get; set; }
    }
    public class TaktTimeCreateDTO
    {
        public int ShiftDuration { get; set; }
        public decimal HVRate { get; set; }
        public decimal LVRate { get; set; }
        public int HVLineStopGoal { get; set; }
        public int LVLineStopGoal { get; set; }
        public MonthEnum Month { get; set; }
        public int Year { get; set; }
        public int HVLineTarget { get; set; }
        public int LVLineTarget { get; set; }
        public int ProductionDays { get; set; }
    }
    public class TaktTimeEditDTO
    {
        public int ShiftDuration { get; set; }
        public decimal HVRate { get; set; }
        public decimal LVRate { get; set; }
        public int HVLineStopGoal { get; set; }
        public int LVLineStopGoal { get; set; }
        public Guid HVLineTaktTimeId { get; set; }
        public Guid LVLineTaktTimeId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public int HVLineTarget { get; set; }
        public int LVLineTarget { get; set; }
        public int ProductionDays { get; set; }
        public IEnumerable<SelectListItem> Years { get; set; }
        public IEnumerable<SelectListItem> Months { get; set; }
    }
}
