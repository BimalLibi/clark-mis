using ManufacturingInformationSystem.Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class ProcessSheetCTWTSchedulePickListDTO
    {
        public GetProjectSheetPickListDTO ProjectSheet { get; set; }
        public List<CTWTSchedulePickListDTO> PickList { get; set; }
    }

    public class CTWTSchedulePickListDTO
    {
        public Guid Id { get; set; }
        public string PartNumber { get; set; }
        public string Description { get; set; }
        public string ColorOption { get; set; }
        public List<CTWTSchedulePickListStagesDTO> Stages { get; set; } = new List<CTWTSchedulePickListStagesDTO>();
    }

    public class CTWTSchedulePickListStagesDTO
    {
        public Guid Id { get; set; }
        public bool IsCompleted { get; set; }
        public int OrderNumber { get; set; }
        public Guid CTWTScheduleProcessingStageId { get; set; }
        public string CTWTScheduleProcessingStageName { get; set; }
    }

    public class ChangeCTWTSchedulePickListStatusDTO : CTWTSchedulePickListStagesDTO
    {
        public Guid ProjectSheetId { get; set; }
        public string PassCode { get; set; }
    }

    public class CTWTSchedulePickListItemDTO
    {
        public string Item { get; set; }
        public string Description { get; set; }
        public string ItemType { get; set; }
    }

    public class CTWTSchedulePickListPrintDTO
    {
        public string ProjectNumber { get; set; }
        public DateTime? PlannedSetDate { get; set; }
        public string SerialNumber { get; set; }
        public string TruckModelName { get; set; }
        public string Description { get; set; }
        public string PartNumber { get; set; }
        public string ColorOption { get; set; }
    }
}
