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
        public ProjectSheet ProjectSheet { get; set; }
        public List<SubSchedulePickListDTO> PickList { get; set; }
    }

    public class SubSchedulePickListDTO
    {
        public Guid Id { get; set; }
        public string PartNumber { get; set; }
        public string Description { get; set; }
        public List<SubSchedulePickListStagesDTO> Stages { get; set; }
    }

    public class SubSchedulePickListStagesDTO
    {
        public Guid Id { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsRequired { get; set; }
        public Guid SubScheduleProcessingStageId { get; set; }
        public string SubScheduleProcessingStageName { get; set; }
    }

    public class SubSchedulePickListItemDTO
    {
        public string Item { get; set; }
        public string Description { get; set; }
        public string ItemType { get; set; }
    }
}
