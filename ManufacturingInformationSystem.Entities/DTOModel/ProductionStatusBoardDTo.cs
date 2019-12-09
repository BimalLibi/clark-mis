using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    class ProductionStatusBoardDTO
    {
    }
    public class ProductionStatusBoardValidationDTO
    {
        public string HVLineData { get; set; }
        public string LVLineData { get; set; }
    }
    public class EventStoppageDurationDTO
    {
        public Guid EventId { get; set; }
        public int? StoppageDuration { get; set; }
    }
    public class LocationDataDTO
    {
        public string Location { get; set; }
        public double TotalRedIssueLevelDuration { get; set; }
    }
    public class EventListDTO
    {
        public Guid EventId { get; set; }
        public string Location { get; set; }
        public int? RedIssueLevelDuration { get; set; }
    }
}
