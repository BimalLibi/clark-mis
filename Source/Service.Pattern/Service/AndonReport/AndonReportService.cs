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
    public class AndOnReportService : IAndOnReportService
    {
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IAndOnStationRepository _andOnStationRepository;
        private readonly IAndOnStationStatusRepository _andOnStationStatusRepository;
        private readonly IAndOnColorRepository _andOnColorRepository;
        private readonly IAndOnEventRepository _andOnEventRepository;
        private readonly IAndOnLocationRepository _andOnLocationRepository;
        private readonly IMISShiftEventRepository _MISShiftEventRepository;


        public AndOnReportService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IAndOnStationRepository andOnStationRepository,
            IAndOnStationStatusRepository andOnStationStatusRepository,
            IAndOnColorRepository andOnColorRepository,
            IAndOnEventRepository andOnEventRepository,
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
            _andOnLocationRepository = andOnLocationRepository;
            _MISShiftEventRepository = MISShiftEventRepository;
        }

        #endregion

        #region Sation
        public List<LocationMapDTO> GetAllAndOnStationReport()
        {
            var color = _andOnColorRepository.GetAllQueryable().Where(s => s.IssueLevelName == "Green").FirstOrDefault();
            var station = (from q in _andOnStationRepository.GetAllQueryable()
                           join s in _andOnStationStatusRepository.GetAllQueryable() on q.Id equals s.AndOnStationId
                            into a
                           from b in a.DefaultIfEmpty()
                           select new AndOnDTO()
                           {
                               StationCode = q.Code,
                               AndOnStationId = q.Id,
                               AndOnIssueLevelId = (b == null) ? color.Id : b.AndOnIssueLevelId,
                               IssueLevel = (b == null) ? color.IssueLevelName : b.AndOnIssueLevel.IssueLevelName,
                               ShowCategoryAndTimer = (b == null) ? false : (b.AndOnIssueLevel.IssueLevelName == "Green" ? false : true),
                               Color = (b == null) ? "gradient-" + color.IssueLevelName.ToLower() : "gradient-" + b.AndOnIssueLevel.IssueLevelName.ToLower(),
                               AndOnCategoryId = (b == null) ? null : ((b.AndOnIssueLevelId == color.Id) ? null : b.AndOnCategoryId),
                               IssueCategory = (b == null) ? string.Empty : ((b.AndOnIssueLevelId == color.Id) ? string.Empty : b.AndOnCategory.Category),
                               AndOnLocationId = q.AndOnLocationId,
                               IssueStartTime = b == null ? DateTime.Now : b.IssueStartTime,
                               ShowStationName = (q.AndOnLocation.Name == "hv" || q.AndOnLocation.Name == "lv") ? true : false
                           }).ToList();
            var maxStationDate = _andOnEventRepository.GetAllQueryable().GroupBy(L => new { StationId = L.AndOnStationId }).Select(g => new
            {
                StationId = g.Key.StationId,
                IssueDateMax = g.Max(s => s.IssueStartTime)
            });
            var stationList = station.GroupJoin(maxStationDate, a => a.AndOnStationId, b => b.StationId, (a, b) => new AndOnDTO()
            {
                StationCode = a.StationCode,
                AndOnStationId = a.AndOnStationId,
                AndOnIssueLevelId = a.AndOnIssueLevelId,
                IssueLevel = a.IssueLevel,
                ShowCategoryAndTimer = a.ShowCategoryAndTimer,
                Color = a.Color,
                AndOnCategoryId = a.AndOnCategoryId,
                IssueCategory = a.IssueCategory,
                AndOnLocationId = a.AndOnLocationId,
                IssueStartTime = b.Select(s => s.IssueDateMax).FirstOrDefault() == null ? DateTime.Now : b.Select(s => s.IssueDateMax).FirstOrDefault(),
                ShowStationName = a.ShowStationName

            }).ToList();

            var eventList = _andOnEventRepository.GetAllQueryable().Where(s => s.IsResolved == true && EntityFunctions.TruncateTime(s.IssueStartTime) == EntityFunctions.TruncateTime(DateTime.Now)).Select(s => new
            {
                AndOnLocationId = s.AndOnStation.AndOnLocationId,
                AndOnLocation = s.AndOnStation.AndOnLocation,
                IssuedStartTime = s.IssueStartTime,
                IssuedEndTime = s.IssueEndTime.Value,
                IsResolved = s.IsResolved,
                Statiion = s.AndOnStationId,
                Stat = s.AndOnStation,
                Duration = DbFunctions.DiffSeconds(s.IssueStartTime, s.IssueEndTime.Value)
            });
            //var eventListWithTime = _andOnEventRepository.GetAllQueryable().Where(s => s.IsResolved == true);
            var locationList = eventList.GroupBy(L => new { LocationId = L.AndOnLocationId, LocationName = L.AndOnLocation.Name }).Select(g => new LocationListDTO
            {
                LocationId = g.Key.LocationId,
                LocationName = g.Key.LocationName,
                Count = g.Count(),
                Duration = g.Sum(q => q.Duration ?? 0)
            }).ToList();


            var locations = _andOnLocationRepository.GetAllQueryable().Where(q => q.IsActive == true).ToList();
            List<LocationMapDTO> locationMapList = new List<LocationMapDTO>();
            var endShiftTime = this.GetEndShiftTime();
            foreach (var lL in locations)
            {
                var eventLocation = locationList.Where(q => q.LocationId == lL.Id).FirstOrDefault();
                var data = new LocationMapDTO();
                data.Station = stationList.Where(q => q.AndOnLocationId == lL.Id).OrderBy(q => q.StationCode).ToList();
                data.LocationId = lL.Id;
                data.LocationName = lL.Name;
                data.Duration = eventLocation == null ? string.Empty : TimeFormat(eventLocation.Duration);
                data.FullCycleCount = eventLocation == null ? string.Empty : eventLocation.Count.ToString();
                data.EndShiftTime = endShiftTime;
                locationMapList.Add(data);
            }

            return locationMapList;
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

        public DateTime? GetEndShiftTime()
        {
            var eventShift = _MISShiftEventRepository.GetAllQueryable().Where(q => EntityFunctions.TruncateTime(q.Date) == EntityFunctions.TruncateTime(DateTime.Now)).FirstOrDefault();
            if (eventShift == null)
            {
                return null;
            }
            else
            {
                return eventShift.EndDate;
            }
        }
        #endregion

    }
}
