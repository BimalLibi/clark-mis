using ManufacturingInformationSystem.Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class OfflineCompletedDto
    {
      
        public Guid ProjectSheetId { get; set; }
        public bool IsDisplayed { get; set; }
        public string Name { get; set; }
        public string ClassLine { get; set; }
        public string Model { get; set; }
        public int SequenceNumber { get; set; }
        public string ProjectNumber { get; set; }
        public DateTime LastScannedDate { get; set; }
        public string CurrentStation { get; set; }
        public string processStageName { get; set; }
        public string Color { get; set; }
        public List<StationDTO> Stations { get; set; }
        public bool ShowX { get; set; }
    }

    public class OfflineProcessingStagesDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }
        public string Color { get; set; }
        public int OrderNumber { get; set; }
    }

    public class GetOfflineDTO
    {
        public Guid Id { get; set; }
        public DateTime PlannedSetDate { get; set; }
        public string ClassLine { get; set; }
    }

    public class OfflineProcessStageDTO
    {
        public Guid Id { get; set; }
        public Guid ProjectSheetId { get; set; }
        public bool IsCompleted { get; set; }
        public int OrderNumber { get; set; }
        public string Passcode { get; set; }
        public Guid MaterialsProcessingStageId { get; set; }
        public string MaterialsProcessingStageName { get; set; }
    }
}
