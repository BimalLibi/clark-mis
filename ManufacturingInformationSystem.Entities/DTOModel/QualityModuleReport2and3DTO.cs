using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class QualityModuleReport2and3DTO
    {
        public string ColumnName { get; set; }
        public List<int> ColumnValueList { get; set; }
        public int OldOrdinalIndex { get; set; }
        public int TotalSum { get; set; }
    }
}
