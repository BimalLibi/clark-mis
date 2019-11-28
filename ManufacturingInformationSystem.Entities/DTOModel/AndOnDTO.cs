using ManufacturingInformationSystem.Entities.Model;
using Repository.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class AndOnDTO
    {
        public string StationCode { get; set; }
        public string IssueLevel { get; set; }
        public string Color { get; set; }
        public Guid AndOnLocationId { get; set; }
        public DateTime IssueStartTime { get; set; }
        public Guid AndOnStationId { get; set; }
        public Guid AndOnIssueLevelId { get; set; }
        public Guid? AndOnCategoryId { get; set; }
        public string IssueCategory { get; set; }
        public bool ShowCategoryAndTimer { get; set; }
        public bool ShowStationName { get; set; }

        public long? TimerDuration{get;set;}
        public string Comment { get; set; }
        public bool ShouldFlashForPendingResponse { get; set; }

    }

    public class EventTimeDuration
    {
        public Guid andonEventId { get; set; }
        public Guid AndOnLocationId { get; set; }
        public string AndOnLocation { get; set; }
        public DateTime IssuedStartTime { get; set; }
        public DateTime? IssuedEndTime { get; set; }
        public bool? IsResolved { get; set; }
        public Guid Statiion { get; set; }
        public string Stat { get; set; }
        public int? Duration { get; set; }
        public string AndOnIssueLevel { get; set; }
        
    }

    public class LocationMapDTO
    {
        public Guid LocationId { get; set; }
        public string LocationName { get; set; }
        public string FullCycleCount { get; set; }
        public string Duration { get; set; }
        public List<AndOnDTO> Station { get; set; }
        public DateTime? EndShiftTime { get; set; }
        public string FullCycleCountForLastIssueLevelRed { get; set; }
        public string DurationForLastIssueLevelRed { get; set; }
    }

    public class srLocationMapDTO
    {
        public Guid LocationId { get; set; }
        public Guid StationId { get; set; }
        public string LocationName { get; set; }
        public string FullCycleCount { get; set; }
        public string Duration { get; set; }
        public bool ShowCategoryAndTimer { get; set; }
        public string IssueLevel { get; set; }
        public string Color { get; set; }

        public string IssueStartTime { get; set; }

        public string IssueCategory { get; set; }
        public string LastIssueLevelRedFullCycleCount { get; set; }
        public string LastIssueLevelRedDuration { get; set; }
        public bool ShouldFlashForPendingResponse { get; set; }


    }

    public class LocationListDTO
    {
        public Guid LocationId { get; set; }
        public string LocationName { get; set; }
        public int Count { get; set; }
        public int Duration { get; set; }
        public DateTime IssueStartTime { get; set; }

        public int? LastIssueLevelRedCount { get; set; }
        public int? LastIssueLevelRedDuration { get; set; }
    }

    public class LatestColorCodeDTO
    {
        public Guid LocationId { get; set; }
        public DateTime IssueStDate { get; set; }
        public string Color { get; set; }
        public Guid ColorCode { get; set; }
        public string Location { get; set; }
    }


    public class LocationReporttDTO
    {
        public Guid LocationId { get; set; }
        public string LocationName { get; set; }
        public int Count { get; set; }
        public Int64 Duration { get; set; }
        public DateTime IssueStartTime { get; set; }
        public Guid StationId { get; set; }
        public string StationName { get; set; }

        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; }
        public List<AndOnStation> StationList { get; set; }
        public List<AndOnCategory> CategoryList { get; set; }
        public int ResponseTime { get; set; }
        public LocationReporttDTO()
        {
            this.CategoryList = new List<AndOnCategory>();
            this.StationList = new List<AndOnStation>();
        }
    }
    public class AnsOnReporttDTO
    {
        public Guid? AndOnEventId { get; set; }
        public Guid LocationId { get; set; }
        public string LocationName { get; set; }
        public int Count { get; set; }
        public Int64 Duration { get; set; }
        public DateTime IssueStartTime { get; set; }
        public DateTime IssueEndTime { get; set; }
        public Guid StationId { get; set; }
        public bool IsResolved { get; set; }
        public string StationName { get; set; }

        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int ResponseTime { get; set; }
        public int ResponseStoppageDuration { get; set; }

    }
    public class ChartData
    {
        public List<ChartSeries> ReportData { get; set; }
        public List<ChartSeriesDurationBasis> ReportDataDurationBasis { get; set; }
    }
    public class ReportChartData
    {
        public string name { get; set; }
        public int y { get; set; }
        public string duration { get; set; }
    }
    public class ChartSeries
    {
        public string name { get; set; }
        public List<ReportChartData> data { get; set; }
    }
    public class ReportChartDataDurationBasis
    {
        public string name { get; set; }
        public double y { get; set; }
        public int occurance { get; set; }
    }
    public class ChartSeriesDurationBasis
    {
        public string name { get; set; }
        public List<ReportChartDataDurationBasis> data { get; set; }
    }
    public class AndOnEventDTO
    {
        public Guid Id { get; set; }

        public Guid? AndOnIssueLevelId { get; set; }
        public string AndOnIssueLevel { get; set; }

       
        public Guid? AndOnCategoryId { get; set; }
        public string AndOnCategory { get; set; }

        public DateTime? IssueStartTime { get; set; }
        public DateTime? IssueEndTime { get; set; }
       
        public Guid AndOnStationId { get; set; }

        public string AndOnStation { get; set; }
        public bool IsEditable { get; set; }


        public string Comments { get; set; }

        public Int64 Duration { get; set; }

        public Int64 ResponseTime { get; set; }
    }


    public class ReportDTO
    {
        public List<AndOnCategory> CategoryList { get; set; }

        public List<LocationDTO> LocationList { get; set; }


        public List<LocationReporttDTO> Report { get; set; }
    }

    public class LocationDTO
    {
        public Guid LocationId { get; set; }
        public string LocationName { get; set; }
        public List<AndOnStation> StationList { get; set; }

        public LocationDTO()
        {
            this.StationList = new List<AndOnStation>();
        }
    }
}
