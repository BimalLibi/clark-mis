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
        public List<LocationReporttDTO> GetAllAndOnStationReport(DateTime startDate, DateTime endDate)
        {
            var eventList = _andOnEventRepository.GetAllQueryable().Where(s => s.IsResolved == true && EntityFunctions.TruncateTime(s.IssueStartTime) >= EntityFunctions.TruncateTime(startDate)
             && EntityFunctions.TruncateTime(s.IssueEndTime) <= EntityFunctions.TruncateTime(endDate)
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
            });
            //var eventListWithTime = _andOnEventRepository.GetAllQueryable().Where(s => s.IsResolved == true);
            var locationList = eventList.GroupBy(L => new { StationId = L.AndonStationId, Station = L.AndOnStation, Category = L.AndonCategory, CategoryId = L.AndonCategoryId }).
                Select(g => new LocationReporttDTO
                {
                StationId = g.Key.StationId,
                StationName = g.Key.Station,
                CategoryId = g.Key.CategoryId.Value,
                CategoryName = g.Key.Category,
                Count = g.Count(),
                Duration = g.Sum(q => q.Duration ?? 0)
            }).ToList();


            //var locations = _andOnLocationRepository.GetAllQueryable().Where(q => q.IsActive == true).ToList();
            //List<LocationMapDTO> locationMapList = new List<LocationMapDTO>();
            //var endShiftTime = this.GetEndShiftTime();
            //foreach (var lL in locations)
            //{
            //    var eventLocation = locationList.Where(q => q.LocationId == lL.Id).FirstOrDefault();
            //    var data = new LocationMapDTO();
            //    data.Station = stationList.Where(q => q.AndOnLocationId == lL.Id).OrderBy(q => q.StationCode).ToList();
            //    data.LocationId = lL.Id;
            //    data.LocationName = lL.Name;
            //    data.Duration = eventLocation == null ? string.Empty : TimeFormat(eventLocation.Duration);
            //    data.FullCycleCount = eventLocation == null ? string.Empty : eventLocation.Count.ToString();
            //    data.EndShiftTime = endShiftTime;
            //    locationMapList.Add(data);
            //}

            return locationList;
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
