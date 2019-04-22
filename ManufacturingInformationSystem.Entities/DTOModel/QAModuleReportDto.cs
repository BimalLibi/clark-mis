using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class DataTableColumn
    {
        public string mData { get; set; }
        public string title { get; set; }
        public int[] aTargets { get; set; }
        public string sClass { get; set; }
        public bool bSortable
        {
            get
            {
                return false;
            }
            set
            {
            }
        }
        public bool bSearchable
        {
            get
            {
                return false;
            }
            set
            {
            }
        }
    }

    public class QAModuleReportDTO
    {
        public object DataTableColumns { get; set; }
        public object TableData { get; set; }
        public int TotalDisplayRecord { get; set; }
        public int TotalDataCount { get; set; }
        public string HTMLTable { get; set; }
    }

    public class ReportColumnsInfo
    {
        public string Caption { get; set; }
        public string ColumnName { get; set; }
    }
}
