using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class ValidationDTO
    {
        public string Message { get; set; }
        public string AdditionalMessage { get; set; }
        public bool Output { get; set; }
        public bool IsModelError { get; set; }
        public Guid DataId { get; set; }
        public string Data { get; set; }

        public srLocationMapDTO srLocationDTO { get; set; }

        public List<LatestColorCodeDTO> srColorBlink { get; set; }
        public DateTime? srEndShiftTime { get; set; }

        public List<UserNotificationMatrixDTO> NotificationList { get; set; }

        public List<TruckModelQuestionRangeDTO> TruckModelQuestionRanges { get; set; }
        public int SequenceNumber { get; set; }
    }
}
