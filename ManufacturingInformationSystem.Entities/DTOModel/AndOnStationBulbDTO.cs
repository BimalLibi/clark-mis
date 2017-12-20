using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class AndOnStationBulbDTO
    {
        public Guid Id { get; set; }
        public string AndOnStationName { get; set; }
        public Guid AndOnStationId { get; set; }
        public string UserName { get; set; }
        public string IP { get; set; }
        public string BulbId { get; set; }
        public Guid CreatedById { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid? ModifiedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
