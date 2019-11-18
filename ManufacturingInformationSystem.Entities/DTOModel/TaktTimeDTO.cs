using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class TaktTimeDTO
    {
        public Guid Id { get; set; }
        //public DateTime TaktTimeDate { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public Guid AndonLocationId { get; set; }
        public int HVLineTarget { get; set; }
        public int LVLineTarget { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? ModifiedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
