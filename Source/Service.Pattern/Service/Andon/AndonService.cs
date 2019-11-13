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
using ManufacturingInformationSystem.Entities.Enum;

namespace Service.Pattern.Service
{
    public class AndOnService : IAndOnService
    {
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IAndOnStationRepository _andOnStationRepository;
        private readonly IAndOnStationStatusRepository _andOnStationStatusRepository;
        private readonly IAndOnColorRepository _andOnColorRepository;
        private readonly IAndOnEventRepository _andOnEventRepository;
        private readonly IAndOnLocationRepository _andOnLocationRepository;
        private readonly IAndOnEventStoppageRepository _andOnEventStoppageRepository;
        private readonly IMISShiftEventRepository _MISShiftEventRepository;
        private readonly IAndonEventResponseFlashRepository _andonEventResponseFlashRepository;


        public AndOnService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IAndOnStationRepository andOnStationRepository,
            IAndOnStationStatusRepository andOnStationStatusRepository,
            IAndOnColorRepository andOnColorRepository,
            IAndOnEventRepository andOnEventRepository,
            IAndOnLocationRepository andOnLocationRepository,
            IAndOnEventStoppageRepository andOnEventStoppageRepository,
            IMISShiftEventRepository MISShiftEventRepository,
            IAndonEventResponseFlashRepository andonEventResponseFlashRepository
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            _andOnStationRepository = andOnStationRepository;
            _andOnStationStatusRepository = andOnStationStatusRepository;
            _andOnColorRepository = andOnColorRepository;
            _andOnEventRepository = andOnEventRepository;
            _andOnLocationRepository = andOnLocationRepository;
            _andOnEventStoppageRepository = andOnEventStoppageRepository;
            _MISShiftEventRepository = MISShiftEventRepository;
            _andonEventResponseFlashRepository = andonEventResponseFlashRepository;
        }

        #endregion

        #region Sation
        public List<LocationMapDTO> GetAllAndOnStation()
        {
            List<AndOnDTO> stationToSet = new List<AndOnDTO>();
            List<EventTimeDuration> eventList = new List<EventTimeDuration>();
            var color = _andOnColorRepository.TableAsNoTracking.Where(s => s.IssueLevelName == "Green").FirstOrDefault();
            //IQueryable<AndOnStation> andOnStation = _andOnStationRepository.GetAllQueryable();
            //IQueryable<AndOnStationStatus> andOnStationStatus = _andOnStationStatusRepository.GetAllQueryable();
            var andonEventResponseFlashData= _andonEventResponseFlashRepository.TableAsNoTracking.ToList();
            var station = (from q in _andOnStationRepository.TableAsNoTracking
                           join s in _andOnStationStatusRepository.TableAsNoTracking on q.Id equals s.AndOnStationId
                            into a
                           from b in a.DefaultIfEmpty()
                           join f in _andonEventResponseFlashRepository.TableAsNoTracking on q.Id equals f.AndonStationId
                           into g
                           from h in g.DefaultIfEmpty()
                           select new AndOnDTO()
                           {
                               StationCode = q.Code,
                               AndOnStationId = q.Id,
                               AndOnIssueLevelId = (b == null) ? color.Id : b.AndOnIssueLevelId,
                               IssueLevel = (b == null) ? color.IssueLevelName : b.AndOnIssueLevel.IssueLevelName,
                               ShowCategoryAndTimer = (b == null) ? false : (b.AndOnIssueLevel.IssueLevelName == "Green" ? false : true),
                               Color = ((b == null) ? "gradient-" + color.IssueLevelName.ToLower() : "gradient-" + b.AndOnIssueLevel.IssueLevelName.ToLower()) + ((h == null) ? "" : h.ShouldFlash ? " flashit" : ""),
                               AndOnCategoryId = (b == null) ? null : ((b.AndOnIssueLevelId == color.Id) ? null : b.AndOnCategoryId),
                               IssueCategory = (b == null) ? string.Empty : ((b.AndOnIssueLevelId == color.Id) ? string.Empty : b.AndOnCategory.Category),
                               AndOnLocationId = q.AndOnLocationId,
                               IssueStartTime = b == null ? DateTime.Now : b.IssueStartTime,
                               ShowStationName = (q.AndOnLocation.Name == "hv" || q.AndOnLocation.Name == "lv") ? true : false,
                               ShouldFlashForPendingResponse = (h==null)?false: h.ShouldFlash
                           }).ToList();
            var maxStationDate = _andOnEventRepository.TableAsNoTracking.GroupBy(L => new { StationId = L.AndOnStationId }).Select(g => new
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
                ShowStationName = a.ShowStationName,
                TimerDuration =0,
                ShouldFlashForPendingResponse = a.ShouldFlashForPendingResponse

            }).ToList();

            stationToSet = stationList;
            var stopStartDate = _MISShiftEventRepository.TableAsNoTracking.OrderByDescending(s => s.Date).FirstOrDefault();

            var date = DateTime.Today;
            if (stopStartDate != null)
            {
                date = stopStartDate.Date;
            }
            var eventWithoutTimediff= _andOnEventRepository.TableAsNoTracking.Where(s => s.IsResolved == true && EntityFunctions.TruncateTime(s.IssueStartTime) == EntityFunctions.TruncateTime(date)).Select(s => new EventTimeDuration()
            {
                andonEventId = s.Id,
                AndOnLocationId = s.AndOnStation.AndOnLocationId,
                AndOnLocation = s.AndOnStation.AndOnLocation.Name,
                IssuedStartTime = s.IssueStartTime,
                IssuedEndTime = s.IssueEndTime.Value,
                IsResolved = s.IsResolved,
                Statiion = s.AndOnStationId,
                Stat = s.AndOnStation.Name,
                Duration = DbFunctions.DiffMilliseconds(s.IssueStartTime, s.IssueEndTime.Value),
                AndOnIssueLevel = s.AndOnIssueLevel.Color
            }).ToList();
            eventList = eventWithoutTimediff;

            //:::::::::::AS PER NEW REQUIREMENT:START::::::::::::

          
            if (_andOnEventStoppageRepository.TableAsNoTracking.Any())
            {


                var eventListNotResolved = _andOnEventRepository.TableAsNoTracking.Where(s => DbFunctions.TruncateTime(s.IssueStartTime) == DbFunctions.TruncateTime(date) && (s.IsResolved == null || s.IsResolved == false)).ToList();
                var eventsIdList = eventListNotResolved.Select(q => q.Id).ToList();
                var andOnEventStoppage = _andOnEventStoppageRepository.TableAsNoTracking.Where(q => eventsIdList.Contains(q.AndonEventId)).GroupBy(E => new { AndonEventId = E.AndonEventId }).Select(g => new
                {
                    AndonEventId = g.Key.AndonEventId,
                    TimeLagEventStoppage = g.Sum(s => (System.Data.Entity.DbFunctions.DiffMilliseconds(s.IssueStartTime, s.IssueEndTime)))
                }).ToList();
                var eventWithStationId = eventListNotResolved.GroupJoin(andOnEventStoppage, a => a.Id, b => b.AndonEventId, (a, b) => new
                {
                    AndonEventId=a.Id,
                    AndOnStationId = a.AndOnStationId,
                    TimeLagEventStoppage = b.Select(j=>j.TimeLagEventStoppage).FirstOrDefault()                   
                }).ToList();

                var stationTimerDuration = stationList.GroupJoin(eventWithStationId, a => a.AndOnStationId, b => b.AndOnStationId, (a, b) => new AndOnDTO()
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
                    IssueStartTime = a.IssueStartTime,
                    ShowStationName = a.ShowStationName,
                   //TimerDuration = ((getMillisecond(DateTime.Now.Ticks) - getMillisecond(a.IssueStartTime.Ticks)) - b.Select(s => s.TimeLagEventStoppage).FirstOrDefault()) == null ? 0 : (getMillisecond(DateTime.Now.Ticks) - getMillisecond(a.IssueStartTime.Ticks)) - b.Select(s => s.TimeLagEventStoppage).FirstOrDefault()
                   // TimerDuration = (getMillisecond(a.IssueStartTime.Ticks) + b.Select(s => s.TimeLagEventStoppage).FirstOrDefault()) == null ? 0 : (getMillisecond(a.IssueStartTime.Ticks) + b.Select(s => s.TimeLagEventStoppage).FirstOrDefault()) 
                    TimerDuration = b.Select(s => s.TimeLagEventStoppage).FirstOrDefault() == null ? 0 : b.Select(s => s.TimeLagEventStoppage).FirstOrDefault(),
                    ShouldFlashForPendingResponse = a.ShouldFlashForPendingResponse

                
                }).ToList();
                stationToSet = stationTimerDuration.ToList();

                var eventListResolved = _andOnEventRepository.TableAsNoTracking.Where(s => DbFunctions.TruncateTime(s.IssueStartTime) == DbFunctions.TruncateTime(date) && (s.IsResolved == true)).ToList();
                var eventsId = eventListResolved.Select(q => q.Id).ToList();
                var andOnEventStoppageResolved = _andOnEventStoppageRepository.TableAsNoTracking.Where(q => eventsId.Contains(q.AndonEventId)).GroupBy(E => new { AndonEventId = E.AndonEventId }).Select(g => new
                {
                    AndonEventId = g.Key.AndonEventId,
                    TimeLagEventStoppage = g.Sum(s => (System.Data.Entity.DbFunctions.DiffMilliseconds(s.IssueStartTime, s.IssueEndTime)))
                }).ToList();

                var eventWithTimeDiff = eventList.GroupJoin(andOnEventStoppageResolved, a => a.andonEventId, b => b.AndonEventId, (a, b) => new EventTimeDuration()
                {
                    andonEventId = a.andonEventId,
                    AndOnLocationId = a.AndOnLocationId,
                    AndOnLocation = a.AndOnLocation,
                    IssuedStartTime = a.IssuedStartTime,
                    IssuedEndTime = a.IssuedEndTime,
                    IsResolved = a.IsResolved,
                    Statiion = a.Statiion,
                    Stat = a.Stat,
                    Duration = a.Duration - (b.Select(s => s.TimeLagEventStoppage).FirstOrDefault() == null ? 0 : b.Select(s => s.TimeLagEventStoppage).FirstOrDefault()),
                    AndOnIssueLevel = a.AndOnIssueLevel

                }).ToList();

                eventList = eventWithTimeDiff;
            }


            //:::::::::::AS PER NEW REQUIREMENT:END::::::::::::

         
          
            //var eventListWithTime = _andOnEventRepository.GetAllQueryable().Where(s => s.IsResolved == true);
            var locationList = eventList.GroupBy(L => new { LocationId = L.AndOnLocationId, LocationName = L.AndOnLocation}).Select(g => new LocationListDTO
            {
                LocationId = g.Key.LocationId,
                LocationName = g.Key.LocationName,
                Count = g.Count(),
                Duration = g.Sum(q => q.Duration ?? 0),
                LastIssueLevelRedCount = g.Where(q => q.AndOnIssueLevel.ToLower() == "red").Count(),
                LastIssueLevelRedDuration = g.Where(q => q.AndOnIssueLevel.ToLower() == "red").Sum(q => q.Duration ?? 0)

            }).ToList();


            var locations = _andOnLocationRepository.TableAsNoTracking.Where(q => q.IsActive == true).ToList();
            List<LocationMapDTO> locationMapList = new List<LocationMapDTO>();
            var endShiftTime = this.GetEndShiftTime();
            foreach (var lL in locations)
            {
                var eventLocation = locationList.Where(q => q.LocationId == lL.Id).FirstOrDefault();
                var data = new LocationMapDTO();
                data.Station = stationToSet.Where(q => q.AndOnLocationId == lL.Id).OrderBy(q => q.StationCode).ToList();
                data.LocationId = lL.Id;
                data.LocationName = lL.Name;
                data.Duration = eventLocation == null ? string.Empty : TimeFormat(eventLocation.Duration);
                data.FullCycleCount = eventLocation == null ? string.Empty : eventLocation.Count.ToString();
                data.EndShiftTime = endShiftTime;
                data.DurationForLastIssueLevelRed = eventLocation == null ? string.Empty : TimeFormat(eventLocation.LastIssueLevelRedDuration ?? 0);
                data.FullCycleCountForLastIssueLevelRed = eventLocation == null ? string.Empty : (eventLocation.LastIssueLevelRedCount ?? 0).ToString();
                locationMapList.Add(data);
            }

            return locationMapList;
        }

        public LocationMapDTO GetAllAndOnStationDataByLocationId(Guid locationId)
        {
            List<EventTimeDuration> eventListRequired = new List<EventTimeDuration>();
            var color = _andOnColorRepository.TableAsNoTracking.Where(s => s.IssueLevelName == "Green").FirstOrDefault();
            //IQueryable<AndOnStation> andOnStation = _andOnStationRepository.GetAllQueryable();
            //IQueryable<AndOnStationStatus> andOnStationStatus = _andOnStationStatusRepository.GetAllQueryable();
            var station = (from q in _andOnStationRepository.TableAsNoTracking
                           join s in _andOnStationStatusRepository.TableAsNoTracking on q.Id equals s.AndOnStationId
                            into a
                           from b in a.DefaultIfEmpty()
                           where q.AndOnLocationId == locationId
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
            var maxStationDate = _andOnEventRepository.TableAsNoTracking.GroupBy(L => new { StationId = L.AndOnStationId }).Select(g => new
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

            var stopStartDate = _MISShiftEventRepository.TableAsNoTracking.OrderByDescending(s => s.Date).FirstOrDefault();
            var date = DateTime.Today;
            if (stopStartDate != null)
            {
                date = stopStartDate.Date;
            }
            var eventList = _andOnEventRepository.TableAsNoTracking.Where(s => s.IsResolved == true && EntityFunctions.TruncateTime(s.IssueStartTime) == EntityFunctions.TruncateTime(date) && s.AndOnStation.AndOnLocationId == locationId).Select(s => new EventTimeDuration()
            {
                andonEventId=s.Id,
                AndOnLocationId = s.AndOnStation.AndOnLocationId,
                AndOnLocation = s.AndOnStation.AndOnLocation.Name,
                IssuedStartTime = s.IssueStartTime,
                IssuedEndTime = s.IssueEndTime.Value,
                IsResolved = s.IsResolved,
                Statiion = s.AndOnStationId,
                Stat = s.AndOnStation.Name,
                Duration = DbFunctions.DiffMilliseconds(s.IssueStartTime, s.IssueEndTime.Value),
                AndOnIssueLevel = s.AndOnIssueLevel.Color
            }).ToList();
            eventListRequired = eventList;

            if (_andOnEventStoppageRepository.TableAsNoTracking.Any())
            {
               // var eventListToday = _andOnEventRepository.TableAsNoTracking.Where(s => DbFunctions.TruncateTime(s.IssueStartTime) == DbFunctions.TruncateTime(date)).ToList();
                //var eventsId = eventListResolved.Select(q => q.Id).ToList();
                //var evntStoppage=eventListToday.GroupJoin()
                var stoppageTimeEvent = _andOnEventStoppageRepository.GetAllQueryable().Where(s => DbFunctions.TruncateTime(s.IssueStartTime) == DbFunctions.TruncateTime(date)).GroupBy(E => new { AndonEventId = E.AndonEventId }).Select(g => new
                    {
                        AndonEventId = g.Key.AndonEventId,
                        TimeLagEventStoppage = g.Sum(s => (System.Data.Entity.DbFunctions.DiffMilliseconds(s.IssueStartTime, s.IssueEndTime)))
                    }).ToList();

                var eventListWithStoppageTime = eventList.GroupJoin(stoppageTimeEvent, a => a.andonEventId, b => b.AndonEventId, (a, b) => new EventTimeDuration()
                {
                    andonEventId = a.andonEventId,
                    AndOnLocationId = a.AndOnLocationId,
                    AndOnLocation = a.AndOnLocation,
                    IssuedStartTime = a.IssuedStartTime,
                    IssuedEndTime = a.IssuedEndTime,
                    IsResolved = a.IsResolved,
                    Statiion = a.Statiion,
                    Stat = a.Stat,
                    Duration = a.Duration - (b.Select(s => s.TimeLagEventStoppage).FirstOrDefault() == null ? 0 : b.Select(s => s.TimeLagEventStoppage).FirstOrDefault()),
                    AndOnIssueLevel = a.AndOnIssueLevel
                }).ToList();
                eventListRequired = eventListWithStoppageTime;

            }
            //var eventListWithTime = _andOnEventRepository.GetAllQueryable().Where(s => s.IsResolved == true);
            var locationList = eventListRequired.GroupBy(L => new { LocationId = L.AndOnLocationId, LocationName = L.AndOnLocation }).Select(g => new LocationListDTO
            {
                LocationId = g.Key.LocationId,
                LocationName = g.Key.LocationName,
                Count = g.Count(),
                Duration = g.Sum(q => q.Duration ?? 0),
                LastIssueLevelRedCount = g.Where(q => q.AndOnIssueLevel.ToLower() == "red").Count(),
                LastIssueLevelRedDuration = g.Where(q => q.AndOnIssueLevel.ToLower() == "red").Sum(q => q.Duration ?? 0)

            }).ToList();


            var location = _andOnLocationRepository.TableAsNoTracking.Where(q => q.Id == locationId).FirstOrDefault();
            var endShiftTime = this.GetEndShiftTime();
            var eventLocation = locationList.Where(q => q.LocationId == location.Id).FirstOrDefault();
            var data = new LocationMapDTO();
            data.Station = stationList.Where(q => q.AndOnLocationId == locationId).OrderBy(q => q.StationCode).ToList();
            data.LocationId = location.Id;
            data.LocationName = location.Name;
            data.Duration = eventLocation == null ? string.Empty : TimeFormat(eventLocation.Duration);
            data.FullCycleCount = eventLocation == null ? string.Empty : eventLocation.Count.ToString();
            data.EndShiftTime = endShiftTime;
            data.DurationForLastIssueLevelRed = eventLocation == null ? string.Empty : TimeFormat(eventLocation.LastIssueLevelRedDuration ?? 0);
            data.FullCycleCountForLastIssueLevelRed = eventLocation == null ? string.Empty : (eventLocation.LastIssueLevelRedCount ?? 0).ToString();

            return data;
        }

        public List<LatestColorCodeDTO> GetColorCodeForBlink()
        {
            var data = new List<LatestColorCodeDTO>();
            var greenColorIssueLevel = _andOnColorRepository.TableAsNoTracking.OrderBy(q => q.IssueLevelOrder).Select(q => q.Id).FirstOrDefault();
            var locationData = _andOnLocationRepository.TableAsNoTracking.Where(q => q.Name == "hv" || q.Name == "lv" || q.Name == "cl3").ToList();
            List<LatestColorCodeDTO> locationColor = new List<LatestColorCodeDTO>();
            foreach (var line in locationData)
            {
                var latestData = new LatestColorCodeDTO();
                latestData.LocationId = line.Id;
                latestData.Location = line.AndOnLines;
                var stationList = _andOnStationRepository.GetAllQueryable().Where(q => q.AndOnLocationId == line.Id).Select(q => q.Id).ToList();
                var latestEvent = _andOnEventRepository.TableAsNoTracking.Where(q => stationList.Contains(q.AndOnStationId) && (q.IssueEndTime == null)).OrderByDescending(s => s.AndOnIssueLevel.IssueLevelOrder).FirstOrDefault();
                if (latestEvent == null || latestEvent.AndOnIssueLevel.Color == "Green")
                {
                    latestData.Color = "";
                }

                else
                {
                    latestData.Color = "blink" + latestEvent.AndOnIssueLevel.Color;
                }
                locationColor.Add(latestData);

            }
            //var bylatestDate = _andOnEventRepository.GetAllQueryable().GroupBy(L => new { AndOnStationId = L.AndOnStationId }).Select(g => new
            //{
            //    StationId = g.Key.AndOnStationId,
            //    IssueStartedDate = g.Max(s => s.IssueStartTime)
            //}).ToList();

            //var latestcolorbyStation = bylatestDate.GroupJoin(_andOnEventRepository.GetAllQueryable(), a => a.IssueStartedDate, b => b.IssueStartTime, (a, b) => new
            //{
            //    IssueStDate = a.IssueStartedDate, 
            //    LocationId = b.Select(s => s.AndOnStation.AndOnLocationId).FirstOrDefault()


            //}).GroupBy(L => new { LocationId = L.LocationId }).Select(g => new
            //{
            //    locationId=g.Key.LocationId,
            //    issueStartedDate = g.Max(s => s.IssueStDate)
            //}).ToList();

            //var latestColorbyLocation = latestcolorbyStation.GroupJoin(_andOnEventRepository.GetAllQueryable(), a => a.issueStartedDate, b => b.IssueStartTime, (a, b) => new LatestColorCodeDTO
            //{
            //    IssueStDate = a.issueStartedDate,
            //    LocationId = a.locationId,
            //    Color = "blink"+b.Select(s => s.AndOnIssueLevel.Color).FirstOrDefault(),
            //    ColorCode = b.Select(s => s.AndOnIssueLevelId).FirstOrDefault(),
            //    Location = b.Select(s => s.AndOnStation.AndOnLocation.Name).FirstOrDefault(),
            //}).ToList();



            return locationColor;
        }

        public Int64 Time(string Time)
        {
            TimeSpan ts = TimeSpan.Parse(Time);
            double totalMillisecon = ts.TotalMilliseconds;

            Int64 startTimeMillisecond = Convert.ToInt64(totalMillisecon);


            return startTimeMillisecond;


        }

        public long getMillisecond(long timems)
        {
            TimeSpan ts = new TimeSpan(timems);
            long ms = Convert.ToInt64(ts.TotalMilliseconds);
            return ms;
        }
        public string TimeFormat(Int64 timeelapsed)
        {
            var t = TimeSpan.FromMilliseconds(timeelapsed);
           return string.Format("{0:D2}:{1:D2}:{2:D2}",
                        t.Hours,
                        t.Minutes,
                        t.Seconds);
            //var seconds = timeelapsed/1000;

            //var hours = Convert.ToInt64(seconds / 3600).ToString();
            //if (hours.Length < 2)
            //{
            //    hours = "0" + hours;
            //}
            //seconds = seconds % 3600;

            //var minutes = Convert.ToInt64(seconds / 60).ToString();
            //if (minutes.Length < 2)
            //{
            //    minutes = "0" + minutes;
            //}

            //seconds = seconds % 60;

            //var nseconds = seconds.ToString();
            //if (nseconds.Length < 2)
            //{
            //    nseconds = "0" + nseconds;
            //}


            //return hours + ':' + minutes + ':' + nseconds;


        }
        #endregion

        public DateTime GetLatestIssueStartTime(Guid id)
        {
            var data = _andOnEventRepository.GetAllQueryable().Where(q => q.AndOnStationId == id).OrderByDescending(q => q.IssueStartTime).Select(q => q.IssueStartTime).FirstOrDefault();
            return data;
        }
        public AndOnDTO GetLatestStationStatus(Guid id)
        {
            var result = new AndOnDTO();
            var data = _andOnEventRepository.GetAllQueryable().Where(q => q.AndOnStationId == id && (q.IsResolved == false || q.IsResolved == null) && q.IssueEndTime == null).OrderByDescending(q => q.IssueStartTime).FirstOrDefault();
            if (data != null)
            {
                result.AndOnCategoryId = data.AndOnCategoryId;
                result.AndOnIssueLevelId = data.AndOnIssueLevelId;
                result.Comment = data.Comments;
            }

            return result;
        }
        public DateTime? GetEndShiftTime()
        {
            var eventShift = _MISShiftEventRepository.TableAsNoTracking.Where(q => EntityFunctions.TruncateTime(q.Date) == EntityFunctions.TruncateTime(DateTime.Today)).FirstOrDefault();
            if (eventShift == null)
            {
                var previousDaysEvent = _MISShiftEventRepository.TableAsNoTracking.Where(q => EntityFunctions.TruncateTime(q.Date) < EntityFunctions.TruncateTime(DateTime.Today)).OrderByDescending(q => q.Date).FirstOrDefault();
                if (previousDaysEvent != null)
                {
                    return previousDaysEvent.EndDate;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return eventShift.EndDate;
            }
        }

        public SoundAlertLevelEnum GetActiveStationStatus()
        {
            var hasIssue = _andOnEventRepository.TableAsNoTracking.Where(q => EntityFunctions.TruncateTime(q.IssueStartTime) == EntityFunctions.TruncateTime(DateTime.Today)
                            && q.IssueEndTime == null).Select(c=> c.AndOnIssueLevel.IssueLevelName).ToList();
            if (hasIssue.Where(c=> c == "Red").Any())
            {
                return SoundAlertLevelEnum.LINE_DOWN;
            }
            else if (hasIssue.Where(c => c == "Blue" || c == "Yellow").Any())
            {
                return SoundAlertLevelEnum.STATION_DOWN;
            }
            else
            {
                return SoundAlertLevelEnum.NONE;
            }
        }
    }
}
