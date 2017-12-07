using ManufacturingInformationSystem.Entities.Model;
using Repository.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class AndOnIssueLevelDTO
    {
        public Guid AndOnStationId { get; set; }
        public Guid IssueLevelId { get; set; }
        public string Comment { get; set; }
        public Guid? Category { get; set; }
    }
}
