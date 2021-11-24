using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class QualityModuleReport2and3DTO
    {
        public bool IsDynamicColumn { get; set; }
        public string ColumnNameInID { get; set; }
        public string ColumnName { get; set; }
        public List<string> ColumnStringValues { get; set; } = new List<string>();
        public List<int> ColumnIntergerValues { get; set; } = new List<int>();

        public ColumnValueTypeEnum ColumnValueType { get; set; }
        public int DefaultOrdinalIndex { get; set; }
        public int? NewOrderedOrdinalIndex { get; set; }

        public string FooterValueString { get; set; }
        public int? FooterValueInt { get; set; }

    }

    public enum ColumnValueTypeEnum
    {       
        String = 1,
        Interger = 2,
        Deciaml = 3

    }
}
