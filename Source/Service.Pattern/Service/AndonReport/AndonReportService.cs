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
        private readonly IStoredProcedureRepository _storedProcedureRepository;


        public AndonReportService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IAndOnStationRepository andOnStationRepository,
            IAndOnStationStatusRepository andOnStationStatusRepository,
            IAndOnColorRepository andOnColorRepository,
            IAndOnEventRepository andOnEventRepository,
            IAndOnCategoryRepository andOnCategoryRepository,
            IAndOnLocationRepository andOnLocationRepository,
            IMISShiftEventRepository MISShiftEventRepository,
            IStoredProcedureRepository storedProcedureRepository
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            _andOnStationRepository = andOnStationRepository;
            _andOnStationStatusRepository = andOnStationStatusRepository;
            _andOnColorRepository = andOnColorRepository;
            _andOnEventRepository = andOnEventRepository;
            _andOnCategoryRepository = andOnCategoryRepository;
            _andOnLocationRepository = andOnLocationRepository;
            _MISShiftEventRepository = MISShiftEventRepository;
            _storedProcedureRepository = storedProcedureRepository;
        }

        #endregion

        #region Sation
        public ReportDTO GetAllAndOnStationReport(DateTime startDate, DateTime endDate, Guid? issueLevelId)
        {
            var eventList = _storedProcedureRepository.GetReprtData(startDate, endDate).ToList().Where(x=>issueLevelId == null ? (true) : (x.AndOnIssueLevelId == issueLevelId)).Select(s => new AnsOnReporttDTO()
            {
                AndOnEventId = s.AndOnEventId,
                StationName = s.AndOnStationName,
                StationId = s.AndOnStationId,
                LocationId = s.AndOnLocationId,
                LocationName = s.AndOnLocationName,
                IssueStartTime = s.IssueStartTime,
                IssueEndTime = s.IssueEndTime,
                IsResolved = s.IsResolved,
                Duration = s.Duration - (s.StoppageDuration == null ? 0 : s.StoppageDuration.Value),
                CategoryId = s.AndOnCategoryId,
                CategoryName = s.AndOnCategory,
                ResponseTime = s.ResponseTime - s.ResponseStoppageDuration
            }).
            GroupBy(L => new { L.AndOnEventId }).
            Select(g=> new AnsOnReporttDTO()
            {
                StationName = g.FirstOrDefault().StationName,
                StationId = g.FirstOrDefault().StationId,
                LocationId = g.FirstOrDefault().LocationId,
                LocationName = g.FirstOrDefault().LocationName,
                IssueStartTime = g.FirstOrDefault().IssueStartTime,
                IssueEndTime = g.FirstOrDefault().IssueEndTime,
                IsResolved = g.FirstOrDefault().IsResolved,
                Duration = g.FirstOrDefault().Duration,
                CategoryId = g.FirstOrDefault().CategoryId,
                CategoryName = g.FirstOrDefault().CategoryName,
                ResponseTime = g.Sum(q=> q.ResponseTime)
            }).
            GroupBy(L => new { StationId = L.StationId, Station = L.StationName, Category = L.CategoryName, CategoryId = L.CategoryId }).
                Select(g => new LocationReporttDTO
                {
                    StationId = g.Key.StationId,
                    StationName = g.Key.Station,
                    CategoryId = g.Key.CategoryId,
                    CategoryName = g.Key.Category,
                    Count = g.Count(),
                    Duration = g.Sum(q => q.Duration),
                    LocationId = g.FirstOrDefault().LocationId,
                    ResponseTime = g.FirstOrDefault().ResponseTime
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
        public ChartData GetAllAndOnStationReportForChart(DateTime startDate, DateTime endDate, Guid? issueLevelId)
        {
            var chartData = new ChartData();
            var locationList = _andOnLocationRepository.GetAllQueryable().Where(q => q.IsActive == true).ToList();
            var categoryList = _andOnCategoryRepository.GetAllQueryable().Where(q => q.IsActive == true).ToList();
            var eventList = _storedProcedureRepository.GetReprtData(startDate, endDate).ToList().Where(x => issueLevelId == null ? (true) : (x.AndOnIssueLevelId == issueLevelId))
                .Select(s => new AnsOnReporttDTO()
            {
                StationName = s.AndOnStationName,
                StationId = s.AndOnStationId,
                LocationId = s.AndOnLocationId,
                LocationName = s.AndOnLocationName,
                IssueStartTime = s.IssueStartTime,
                IssueEndTime = s.IssueEndTime,
                IsResolved = s.IsResolved,
                Duration = s.Duration - (s.StoppageDuration == null ? 0 : s.StoppageDuration.Value),
                CategoryId = s.AndOnCategoryId,
                CategoryName = s.AndOnCategory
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
                    var eventData = eventList.Where(q => q.LocationId == loc.Id && q.CategoryId == cat.Id).Count();
                    var duration = eventList.Where(q => q.LocationId == loc.Id && q.CategoryId == cat.Id).GroupBy(q => new { q.LocationId, q.CategoryId }).Select(s => new { Sum = s.Sum(d => d.Duration) }).FirstOrDefault();
                    locationData.name = loc.AndOnLines;
                    locationData.y = eventData;
                    locationDataDurationBasis.name = loc.AndOnLines;
                    locationDataDurationBasis.occurance = eventData;

                    string duration1 = duration == null ? "0" : duration.Sum.ToString();
                    locationData.duration = duration1 == "0" ? "0" : TimeSpan.FromMilliseconds(int.Parse(duration1)).TotalMinutes.ToString("#.##");

                    double y = 0;
                    Double.TryParse(locationData.duration, out y);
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

            chartData.ReportData = series;
            chartData.ReportDataDurationBasis = seriesDurationBasis;
            return chartData;
        }

        public IQueryable<AndOnEventDTO> GetAllCommentLogEvent(DateTime startDate, DateTime endDate, Guid? issueLevelId, Guid? categoryId)
        {
            var eventList = _storedProcedureRepository.GetReprtData(startDate, endDate);
            //var eventList = _andOnEventRepository.GetAllQueryable().Where(s => s.IssueEndTime != null && (EntityFunctions.TruncateTime(s.IssueStartTime) >= EntityFunctions.TruncateTime(startDate) && EntityFunctions.TruncateTime(s.IssueEndTime) <= EntityFunctions.TruncateTime(endDate)));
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
                AndOnStation = s.AndOnStationName,
                AndOnCategory = s.AndOnCategory == null ? string.Empty : s.AndOnCategory,
                AndOnIssueLevel = s.AndOnIssueLevel,
                IssueStartTime = s.IssueStartTime,
                //IssueStartTimeString=s.IssueStartTime.ToString("MM/dd/yyyy"),
                IssueEndTime = s.IssueEndTime,
                Id = s.AndOnEventId,
                Comments = s.Comments,
                Duration = s.Duration - (s.StoppageDuration == null ? 0 : s.StoppageDuration.Value),
                IsEditable = (!s.IsResolved && s.IssueEndTime < DateTime.Today) ? false : true
            }).OrderByDescending(q => q.IssueStartTime).AsQueryable();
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

        public AndOnEvent GetById(Guid id)
        {
            //return _projectSheetRepository.Find(id);
            return _andOnEventRepository.Find(id);
        }

        public ValidationDTO UpdateAndOnComment(AndOnEvent entity)
        {
            var result = new ValidationDTO();
            AndOnEvent andOnEvent = _andOnEventRepository.GetAllQueryable().Where(q => q.Id == entity.Id).FirstOrDefault();

            //var isEditable = _andOnEventRepository.GetAllQueryable().Where(q => !q.IsResolved && q.ParentAndOnEventId.Value.Equals(andOnEvent.Id)).Any();
            var editable = _andOnEventRepository.GetAllQueryable().Where(q =>
                !q.IsResolved.Value
                && q.ParentAndOnEventId.Value.Equals(andOnEvent.Id)
            ).Any();

            if(_andOnEventRepository.GetAllQueryable().Where(q=>!q.IsResolved.Value && q.ParentAndOnEventId.Value.Equals(andOnEvent.Id)).Any())
            {
                result.Output = false;
                result.Message = "AndOn Event can't be edited.";
            }
            else
            {
                andOnEvent.Comments = entity.Comments;
                andOnEvent.AndOnIssueLevelId = entity.AndOnIssueLevelId;
                andOnEvent.AndOnCategoryId = entity.AndOnCategoryId;
                _andOnEventRepository.Update(andOnEvent);
                result.Output = _unitOfWork.Commit();
                if (result.Output)
                {
                    result.Message = "Andon Event Sucessfully Updated";
                }
                else
                {
                    result.Message = "Failed to Update the AndOn Event";
                }
            }
            return result;
        }

        #endregion

    }
}
