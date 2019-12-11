using ManufacturingInformationSystem.Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class ProcessSheetSubSchedulePickListDTO
    {
        public GetProjectSheetPickListDTO ProjectSheet { get; set; }
        public List<SubSchedulePickListDTO> PickList { get; set; }
    }

    public class GetProjectSheetPickListDTO
    {
        public Guid Id { get; set; }
        public string ProjectNumber { get; set; }
        public string SerialNumber { get; set; }
        public int SequenceNumber { get; set; }
    }

    public class SubSchedulePickListDTO
    {
        public Guid Id { get; set; }
        public string PartNumber { get; set; }
        public string Description { get; set; }
        public string ColorOption { get; set; }
        public List<SubSchedulePickListStagesDTO> Stages { get; set; } = new List<SubSchedulePickListStagesDTO>();
    }

    public class SubSchedulePickListStagesDTO
    {
        public Guid Id { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsRequired { get; set; }
        public int OrderNumber { get; set; }
        public Guid SubScheduleProcessingStageId { get; set; }
        public string SubScheduleProcessingStageName { get; set; }
    }

    public class ChangeSubSchedulePickListStatusDTO : SubSchedulePickListStagesDTO
    {
        public Guid ProjectSheetId { get; set; }
        public string PassCode { get; set; }
    }

    public class SubSchedulePickListItemDTO
    {
        public string Item { get; set; }
        public string Description { get; set; }
        public string ItemType { get; set; }
    }
    public class SubSchedulePickListPrintDTO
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
