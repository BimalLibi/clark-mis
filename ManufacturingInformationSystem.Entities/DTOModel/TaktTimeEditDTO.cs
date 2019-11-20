using ManufacturingInformationSystem.Entities.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class TaktTimeEditDTO
    {
        public Guid HVLineTaktTimeId { get; set; }
        public Guid LVLineTaktTimeId { get; set; }
        public MonthEnum Month { get; set; }
        public int Year { get; set; }
        public int HVLineTarget { get; set; }
        public int LVLineTarget { get; set; }

        public IEnumerable<SelectListItem> Years { get; set; }
    }
    public class DropdownListDto
    {
        public int Value { get; set; }
        public string Text { get; set; }
    }
}
