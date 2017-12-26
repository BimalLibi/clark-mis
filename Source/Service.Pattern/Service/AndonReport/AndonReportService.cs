using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.Entities.DTOModel;
using Repository.Identity;
using Repository.Pattern.Infrastructure.Core;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Data.Entity.Infrastructure;
using System.Data.Entity;
using Newtonsoft.Json;
using System.Data.Entity.Core.Objects;

namespace Service.Pattern.Service
{
    public class AndonReportService : IAndonReportService
    {
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IAndOnStationRepository _andOnStationRepository;
        private readonly IAndOnStationStatusRepository _andOnStationStatusRepository;
        private readonly IAndOnColorRepository _andOnColorRepository;
        private readonly IAndOnEventRepository _andOnEventRepository;
        private readonly IAndOnCategoryRepository _andOnCategoryRepository;
        private readonly IAndOnLocationRepository _andOnLocationRepository;
        private readonly IMISShiftEventRepository _MISShiftEventRepository;


        public AndonReportService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IAndOnStationRepository andOnStationRepository,
            IAndOnStationStatusRepository andOnStationStatusRepository,
            IAndOnColorRepository andOnColorRepository,
            IAndOnEventRepository andOnEventRepository,
            IAndOnCategoryRepository andOnCategoryRepository,
            IAndOnLocationRepository andOnLocationRepository,
            IMISShiftEventRepository MISShiftEventRepository
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            _andOnStationRepository = andOnStationRepository;
            _andOnStationStatusRepository = andOnStationStatusRepository;
            _andOnColorRepository = andOnColorRepository;
            _andOnEventRepository = andOnEventRepository;
            _andOnCategoryRepository=andOnCategoryRepository;
            _andOnLocationRepository = andOnLocationRepository;
            _MISShiftEventRepository = MISShiftEventRepository;
        }

        #endregion

        #region Sation
        public ReportDTO GetAllAndOnStationReport(DateTime startDate, DateTime endDate, Guid? issueLevelId)
        {
            var eventList = _andOnEventRepository.GetAllQueryable().Where(s => s.IsResolved == true && EntityFunctions.TruncateTime(s.IssueStartTime) >= EntityFunctions.TruncateTime(startDate)
             && EntityFunctions.TruncateTime(s.IssueEndTime) <= EntityFunctions.TruncateTime(endDate) && (issueLevelId ==  null ? (true) : (s.AndOnIssueLevelId == issueLevelId))
            ).Select(s => new
            {
                AndOnStation = s.AndOnStation.Code,
                AndonStationId = s.AndOnStationId,
                AndOnLocationId = s.AndOnStation.AndOnLocationId,
                AndOnLocation = s.AndOnStation.AndOnLocation,
                IssuedStartTime = s.IssueStartTime,
                IssuedEndTime = s.IssueEndTime.Value,
                IsResolved = s.IsResolved,
                Stat = s.AndOnStation,
                Duration = DbFunctions.DiffSeconds(s.IssueStartTime, s.IssueEndTime.Value),
                AndonCategoryId = s.AndOnCategoryId,
                AndonCategory = s.AndOnCategory.Category
            }).GroupBy(L => new { StationId = L.AndonStationId, Station = L.AndOnStation, Category = L.AndonCategory, CategoryId = L.AndonCategoryId }).
                Select(g => new LocationReporttDTO
                {
                StationId = g.Key.StationId,
                StationName = g.Key.Station,
                CategoryId = g.Key.CategoryId.Value,
                CategoryName = g.Key.Category,
                Count = g.Count(),
                Duration = g.Sum(q => q.Duration ?? 0),
                LocationId = g.FirstOrDefault().AndOnLocationId
            }).ToList();


            var locations = _andOnLocationRepository.GetAllQueryable().Where(q => q.IsActive == true).ToList();
            var stationList = _andOnStationRepository.TableAsNoTracking.ToList();
            List<LocationDTO> locationMapList = new List<LocationDTO>();
            //var endShiftTime = this.GetEndShiftTime();
            foreach (var lL in locations)
            {
                //var eventLocation = locationList.Where(q => q.LocationId == lL.Id).FirstOrDefault();
                var data = new LocationDTO();
                data.StationList = stationList.Where(q => q.AndOnLocationId == lL.Id).OrderBy(q => q.Code).ToList();
                data.LocationId = lL.Id;
                data.LocationName = lL.Name;
                //data.Duration = eventLocation == null ? string.Empty : TimeFormat(eventLocation.Duration);
                //data.FullCycleCount = eventLocation == null ? string.Empty : eventLocation.Count.ToString();
                locationMapList.Add(data);
            }

            var reportData = new ReportDTO();
            reportData.LocationList = locationMapList;
            reportData.Report = eventList;
            return reportData;
        }

        //public ChartData GetAllAndOnStationReportForChart(DateTime startDate, DateTime endDate, Guid? issueLevelId)
        //{
        //    var chartData = new ChartData();
        //    var data = new List<ReportChartData>();
        //    var locationList = _andOnLocationRepository.GetAllQueryable().Where(q => q.IsActive == true).ToList();

        //    var eventList = _andOnEventRepository.GetAllQueryable().Where(s => s.IsResolved == true && EntityFunctions.TruncateTime(s.IssueStartTime) >= EntityFunctions.TruncateTime(startDate)
        //     && EntityFunctions.TruncateTime(s.IssueEndTime) <= EntityFunctions.TruncateTime(endDate) && (issueLevelId == null ? (true) : (s.AndOnIssueLevelId == issueLevelId))).Select(s => new
        //    {
        //        AndOnLocationId = s.AndOnStation.AndOnLocationId,
        //        AndOnLocation = s.AndOnStation.AndOnLocation,
        //        IssuedStartTime = s.IssueStartTime,
        //        IssuedEndTime = s.IssueEndTime.Value,
        //        IsResolved = s.IsResolved,
        //        Statiion = s.AndOnStationId,
        //        Stat = s.AndOnStation,
        //        Category = s.AndOnCategoryId,
        //        Duration = DbFunctions.DiffSeconds(s.IssueStartTime, s.IssueEndTime.Value)
        //    }).ToList();
        //    foreach (var item in locationList)
        //    {
        //        var eventData = eventList.Where(q => q.AndOnLocationId == item.Id).Count();
        //        var duration = eventList.Where(q => q.AndOnLocationId == item.Id).GroupBy(q => new { q.AndOnLocationId, q.Category }).Select(s => new { Sum=s.Sum(d=>d.Duration)}).FirstOrDefault();
        //        var locationData = new ReportChartData();
        //        locationData.name = item.AndOnLines;
        //        locationData.y = eventData;
        //        string duration1 = duration == null ?"0":(duration.Sum / 60).ToString() + "." + (duration.Sum % 60).ToString();
        //        locationData.duration = duration1;
        //        data.Add(locationData);
        //    }

        //    chartData.ReportData = data;
        //    return chartData;
        //}
        public ChartData GetAllAndOnStationReportForChart(DateTime startDate, DateTime endDate, Guid? issueLevelId)
        {
            var chartData = new ChartData();
            var locationList = _andOnLocationRepository.GetAllQueryable().Where(q => q.IsActive == true).ToList();
            var categoryList=_andOnCategoryRepository.GetAllQueryable().Where(q=>q.IsActive==true).ToList();
            var eventList = _andOnEventRepository.GetAllQueryable().Where(s => s.IsResolved == true && EntityFunctions.TruncateTime(s.IssueStartTime) >= EntityFunctions.TruncateTime(startDate)
             && EntityFunctions.TruncateTime(s.IssueEndTime) <= EntityFunctions.TruncateTime(endDate) && (issueLevelId == null ? (true) : (s.AndOnIssueLevelId == issueLevelId))).Select(s => new
            {
                AndOnLocationId = s.AndOnStation.AndOnLocationId,
                AndOnLocation = s.AndOnStation.AndOnLocation,
                IssuedStartTime = s.IssueStartTime,
                IssuedEndTime = s.IssueEndTime.Value,
                IsResolved = s.IsResolved,
                Statiion = s.AndOnStationId,
                Stat = s.AndOnStation,
                Category = s.AndOnCategoryId,
                Duration = DbFunctions.DiffSeconds(s.IssueStartTime, s.IssueEndTime.Value)
            }).ToList();
            
                var seriesData = new ChartSeries();
                var data = new List<ReportChartData>();
                var series = new List<ChartSeries>();
                var locationData = new ReportChartData();
            var seriesDataDurationBasis = new ChartSeriesDurationBasis();
            var dataDurationBasis = new List<ReportChartDataDurationBasis>();
            var seriesDurationBasis = new List<ChartSeriesDurationBasis>();
            var locationDataDurationBasis = new ReportChartDataDurationBasis();
                foreach (var cat in categoryList)
                {
                    seriesData = new ChartSeries();
                    data = new List<ReportChartData>();
                    seriesDataDurationBasis = new ChartSeriesDurationBasis();
                    dataDurationBasis = new List<ReportChartDataDurationBasis>();
                    foreach (var loc in locationList)
                    {
                        locationData = new ReportChartData();
                        locationDataDurationBasis = new ReportChartDataDurationBasis();
                        var eventData = eventList.Where(q => q.AndOnLocationId == loc.Id && q.Category == cat.Id).Count();
                        var duration = eventList.Where(q => q.AndOnLocationId == loc.Id && q.Category == cat.Id).GroupBy(q => new { q.AndOnLocationId, q.Category }).Select(s => new { Sum = s.Sum(d => d.Duration) }).FirstOrDefault();
                        locationData.name = loc.AndOnLines;
                        locationData.y = eventData;
                        locationDataDurationBasis.name = loc.AndOnLines;
                        locationDataDurationBasis.occurance = eventData;
                        string duration1 = duration == null ? "0" : (duration.Sum / 60).ToString() + "." + (duration.Sum % 60).ToString();
                        locationData.duration = duration1;
                        double y = 0;
                        Double.TryParse(duration1, out y);
                        locationDataDurationBasis.y = y;
                        data.Add(locationData);
                        dataDurationBasis.Add(locationDataDurationBasis);
                    }
                    seriesData.name = cat.Name;
                    seriesData.data = data;
                    series.Add(seriesData);
                    seriesDataDurationBasis.name = cat.Name;
                    seriesDataDurationBasis.data = dataDurationBasis;
                    seriesDurationBasis.Add(seriesDataDurationBasis);
                }

                 chartData.ReportData= series;
                 chartData.ReportDataDurationBasis = seriesDurationBasis;
            return chartData;
        }

        public IEnumerable<AndOnEventDTO> GetAllCommentLogEvent(DateTime startDate, DateTime endDate, Guid? issueLevelId, Guid? categoryId)
        {
            var eventList = _andOnEventRepository.GetAllQueryable().Where(s => s.IsResolved == true && (EntityFunctions.TruncateTime(s.IssueStartTime) >= EntityFunctions.TruncateTime(startDate) && EntityFunctions.TruncateTime(s.IssueEndTime) <= EntityFunctions.TruncateTime(endDate))).ToList();
            if (issueLevelId != null)
            {
                eventList = eventList.Where(s => s.AndOnIssueLevelId == issueLevelId).ToList();
            }
            if (categoryId != null)
            {
                eventList = eventList.Where(s => s.AndOnCategoryId == categoryId).ToList();
            }
            var result = eventList.Select(s => new AndOnEventDTO()
                {
                    AndOnStation=s.AndOnStation.Code,
                    AndOnCategory=s.AndOnCategory.Name,
                    AndOnIssueLevel=s.AndOnIssueLevel.Color,
                    IssueStartTime=s.IssueEndTime,
                    IssueEndTime=s.IssueEndTime,
                    Id=s.Id,
                    Comments=s.Comments
                }
                );
            return result;
        }

        public ValidationDTO UpdateCommentLogEvent(Guid id, string comment)
        {
            var result = new ValidationDTO();
            AndOnEvent updateAndOnEvent = _andOnEventRepository.GetAllQueryable().Where(s => s.Id == id).FirstOrDefault();
            updateAndOnEvent.Comments = comment;
            _andOnEventRepository.Update(updateAndOnEvent);
            _unitOfWork.Commit();

            result.Message = "Sucessfully Updated Comment";
            return result;
        }

        public string TimeFormat(Int64 timeelapsed)
        {

            var seconds = timeelapsed;

            var hours = Convert.ToInt64(seconds / 3600);
            seconds = seconds % 3600;

            var minutes = Convert.ToInt64(seconds / 60);

            seconds = seconds % 60;


            return hours.ToString() + ':' + minutes + ':' + seconds;


        }

        #endregion

    }
}
