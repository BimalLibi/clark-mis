using ManufacturingInformationSystem.Entities.DTOModel;
using Repository.Pattern.Infrastructure.Core;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Linq;

namespace Service.Pattern.Service.ProductionStatusBoard
{
    public class ProductionStatusBoardService : IProductionStatusBoardService
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly ITaktTimeRepository _taktTimeRepository;
        private readonly IProjectSheetRepository _projectSheetRepository;
        private readonly ICommonService _commonService;
        private readonly IMISShiftEventRepository _MISShiftEventRepository;
        private readonly IAndOnEventRepository _andOnEventRepository;
        private readonly IAndOnEventStoppageRepository _andOnEventStoppageRepository;
        private readonly IAndOnColorRepository _andOnColorRepository;
        private readonly IAndOnStationRepository _andOnStationRepository;
        private readonly IAndOnStationStatusRepository _andOnStationStatusRepository;
        private readonly IAndonEventResponseFlashRepository _andonEventResponseFlashRepository;
        private readonly IAndOnLocationRepository _andOnLocationRepository;

        public ProductionStatusBoardService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            ITaktTimeRepository taktTimeRepository,
            IProjectSheetRepository projectSheetRepository,
            IMISShiftEventRepository MISShiftEventRepository,
            IAndOnEventRepository andOnEventRepository,
            IAndOnEventStoppageRepository andOnEventStoppageRepository,
            IAndOnColorRepository andOnColorRepository,
            IAndOnStationRepository andOnStationRepository,
            IAndOnStationStatusRepository andOnStationStatusRepository,
            ICommonService commonService,
            IAndOnLocationRepository andOnLocationRepository,
            IAndonEventResponseFlashRepository andonEventResponseFlashRepository
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            _taktTimeRepository = taktTimeRepository;
            _projectSheetRepository = projectSheetRepository;
            _MISShiftEventRepository = MISShiftEventRepository;
            _andOnEventRepository = andOnEventRepository;
            _andOnEventStoppageRepository = andOnEventStoppageRepository;
            _andOnColorRepository = andOnColorRepository;
            _andOnStationRepository = andOnStationRepository;
            _andOnStationStatusRepository = andOnStationStatusRepository;
            _andonEventResponseFlashRepository = andonEventResponseFlashRepository;
            _andOnLocationRepository = andOnLocationRepository;
            _commonService = commonService;
        }


        public ProductionStatusBoardValidationDTO TaktTimeMTHTarget()
        {
            //var lineType = (line == "hvline") ? "hv" : "lv";
            var thisMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var mthTarget = _taktTimeRepository.TableAsNoTracking.Where(t => DbFunctions.TruncateTime(t.TaktTimeDate) == thisMonth);
            var hvMTHTarget = mthTarget.FirstOrDefault(t => t.AndOnLocation.Name == "hv");
            var lvMTHTarget = mthTarget.FirstOrDefault(t => t.AndOnLocation.Name == "lv");
            //var aveMTD = _taktTimeService.GetAllTaktTime().Where(t => t.AndOnLocation.Name == lineType).Average(t => t.Target);
            return new ProductionStatusBoardValidationDTO
            {
                HVLineData = (hvMTHTarget == null) ? "0" : (hvMTHTarget.Rate != 0 ? Math.Round((hvMTHTarget.ShiftDuration / hvMTHTarget.Rate), 1).ToString() : "0"),
                LVLineData = (lvMTHTarget == null) ? "0" : (lvMTHTarget.Rate != 0 ? Math.Round((lvMTHTarget.ShiftDuration / lvMTHTarget.Rate), 1).ToString() : "0")
            };
        }
        public ProductionStatusBoardValidationDTO TaktTimeYesterday()
        {
            //var lineType = (line == "hvline") ? "hv" : "lv";
            var thisMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var mthTarget = _taktTimeRepository.TableAsNoTracking.Where(t => DbFunctions.TruncateTime(t.TaktTimeDate) == thisMonth);
            var hvMTHTarget = mthTarget.FirstOrDefault(t => t.AndOnLocation.Name == "hv");
            var lvMTHTarget = mthTarget.FirstOrDefault(t => t.AndOnLocation.Name == "lv");
            var holidayDateList = _commonService.GetHolidayList().Select(h => DateTime.Parse(h)).OrderByDescending(h => h);
            var lastWorkingDay = DateTime.Now.AddDays(-1);
            foreach (var item in holidayDateList)
            {
                if (lastWorkingDay != item && lastWorkingDay.DayOfWeek != DayOfWeek.Saturday && lastWorkingDay.DayOfWeek != DayOfWeek.Sunday)
                {
                    break;
                }
                else
                {
                    lastWorkingDay = lastWorkingDay.AddDays(-1);
                }
            }

            var hvTruckScannedOffYesterdayCount = _projectSheetRepository.TableAsNoTracking.Where(x => x.TruckModel.TruckModelCategory.Name.ToLower() == "hvline" && DbFunctions.TruncateTime(x.ActualOfflineDate) == DbFunctions.TruncateTime(lastWorkingDay)).Count();
            var lvTruckScannedOffYesterdayCount = _projectSheetRepository.TableAsNoTracking.Where(x => x.TruckModel.TruckModelCategory.Name.ToLower() == "lvline" && DbFunctions.TruncateTime(x.ActualOfflineDate) == DbFunctions.TruncateTime(lastWorkingDay)).Count();
            return new ProductionStatusBoardValidationDTO
            {
                HVLineData = (hvMTHTarget == null) ? "0" : (hvTruckScannedOffYesterdayCount != 0 ? Math.Round((double)(hvMTHTarget.ShiftDuration / hvTruckScannedOffYesterdayCount), 1).ToString() : "0"),
                LVLineData = (lvMTHTarget == null) ? "0" : (lvTruckScannedOffYesterdayCount != 0 ? Math.Round((double)(lvMTHTarget.ShiftDuration / lvTruckScannedOffYesterdayCount), 1).ToString() : "0")
            };
        }
        public ProductionStatusBoardValidationDTO TaktTimeAverageMtd()
        {
            var thisMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var mthTarget = _taktTimeRepository.TableAsNoTracking.Where(t => DbFunctions.TruncateTime(t.TaktTimeDate) == thisMonth);
            var hvMTHTarget = mthTarget.FirstOrDefault(t => t.AndOnLocation.Name == "hv");
            var lvMTHTarget = mthTarget.FirstOrDefault(t => t.AndOnLocation.Name == "lv");

            var dateToday = DateTime.Now;
            var firstDayofThisMonth = new DateTime(dateToday.Year, dateToday.Month, 1);
            var dateList = new List<DateTime>();
            var noOfWorkingDays = 0;
            for (int i = firstDayofThisMonth.Day; i < dateToday.Day; i++)
            {
                var date = new DateTime(dateToday.Year, dateToday.Month, i);
                dateList.Add(date);
                noOfWorkingDays++;
            }

            if (dateList.Any())
            {
                var holidayDateList = _commonService.GetHolidayList();
                foreach (var item in holidayDateList)
                {
                    var date = DateTime.Parse(item);

                    if (dateList.Contains(date))
                    {
                        noOfWorkingDays--;
                    }
                    else if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                    {
                        noOfWorkingDays--;
                    }
                }
            }
            var hvTruckScannedOffTillYesterdayCount = _projectSheetRepository.TableAsNoTracking.Where(x => x.TruckModel.TruckModelCategory.Name.ToLower() == "hvline" && DbFunctions.TruncateTime(x.ActualOfflineDate) >= DbFunctions.TruncateTime(firstDayofThisMonth) && DbFunctions.TruncateTime(x.ActualOfflineDate) < DbFunctions.TruncateTime(dateToday)).Count();

            var lvTruckScannedOffTillYesterdayCount = _projectSheetRepository.TableAsNoTracking.Where(x => x.TruckModel.TruckModelCategory.Name.ToLower() == "lvline" && DbFunctions.TruncateTime(x.ActualOfflineDate) >= DbFunctions.TruncateTime(firstDayofThisMonth) && DbFunctions.TruncateTime(x.ActualOfflineDate) < DbFunctions.TruncateTime(dateToday)).Count();

            return new ProductionStatusBoardValidationDTO
            {
                HVLineData = (hvMTHTarget == null) ? "0" : (hvTruckScannedOffTillYesterdayCount != 0 ? Math.Round((double)(hvMTHTarget.ShiftDuration * noOfWorkingDays / hvTruckScannedOffTillYesterdayCount), 1).ToString() : "0"),
                LVLineData = (lvMTHTarget == null) ? "0" : (lvTruckScannedOffTillYesterdayCount != 0 ? Math.Round((double)(lvMTHTarget.ShiftDuration * noOfWorkingDays / lvTruckScannedOffTillYesterdayCount), 1).ToString() : "0")
            };
        }

        public ProductionStatusBoardValidationDTO ThisMonthGoal()
        {
            var thisMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var mthTarget = _taktTimeRepository.TableAsNoTracking.Where(t => DbFunctions.TruncateTime(t.TaktTimeDate) == thisMonth);
            var hvMTHTarget = mthTarget.FirstOrDefault(t => t.AndOnLocation.Name == "hv");
            var lvMTHTarget = mthTarget.FirstOrDefault(t => t.AndOnLocation.Name == "lv");

            return new ProductionStatusBoardValidationDTO
            {
                HVLineData = (hvMTHTarget == null) ? "0" : hvMTHTarget.Target.ToString(),
                LVLineData = (lvMTHTarget == null) ? "0" : lvMTHTarget.Target.ToString()
            };
        }
        public ProductionStatusBoardValidationDTO ThisMonthRunRate()
        {
            var thisMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var mthTarget = _taktTimeRepository.TableAsNoTracking.Where(t => DbFunctions.TruncateTime(t.TaktTimeDate) == thisMonth);
            var hvMTHTarget = mthTarget.FirstOrDefault(t => t.AndOnLocation.Name == "hv");
            var lvMTHTarget = mthTarget.FirstOrDefault(t => t.AndOnLocation.Name == "lv");

            var dateToday = DateTime.Now;
            var firstDayofThisMonth = new DateTime(dateToday.Year, dateToday.Month, 1);
            var dateList = new List<DateTime>();
            var noOfWorkingDays = 0;
            for (int i = firstDayofThisMonth.Day; i < dateToday.Day; i++)
            {
                var date = new DateTime(dateToday.Year, dateToday.Month, i);
                dateList.Add(date);
                noOfWorkingDays++;
            }

            if (dateList.Any())
            {
                var holidayDateList = _commonService.GetHolidayList();
                foreach (var item in holidayDateList)
                {
                    var date = DateTime.Parse(item);

                    if (dateList.Contains(date))
                    {
                        noOfWorkingDays--;
                    }
                    else if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                    {
                        noOfWorkingDays--;
                    }
                }
            }

            return new ProductionStatusBoardValidationDTO
            {
                HVLineData = (hvMTHTarget == null) ? "0" : Math.Round((hvMTHTarget.Rate * noOfWorkingDays), 1).ToString(),
                LVLineData = (lvMTHTarget == null) ? "0" : Math.Round((lvMTHTarget.Rate * noOfWorkingDays), 1).ToString()
            };
        }
        public ProductionStatusBoardValidationDTO ThisMonthMTDActual()
        {
            var thisMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var mthTarget = _taktTimeRepository.TableAsNoTracking.Where(t => DbFunctions.TruncateTime(t.TaktTimeDate) == thisMonth);
            var hvMTHTarget = mthTarget.FirstOrDefault(t => t.AndOnLocation.Name == "hv");
            var lvMTHTarget = mthTarget.FirstOrDefault(t => t.AndOnLocation.Name == "lv");

            var dateToday = DateTime.Now;
            var firstDayofThisMonth = new DateTime(dateToday.Year, dateToday.Month, 1);

            var hvTruckScannedOffTillYesterdayCount = _projectSheetRepository.TableAsNoTracking.Where(x => x.TruckModel.TruckModelCategory.Name.ToLower() == "hvline" && DbFunctions.TruncateTime(x.ActualOfflineDate) >= DbFunctions.TruncateTime(firstDayofThisMonth) && DbFunctions.TruncateTime(x.ActualOfflineDate) < DbFunctions.TruncateTime(dateToday)).Count();

            var lvTruckScannedOffTillYesterdayCount = _projectSheetRepository.TableAsNoTracking.Where(x => x.TruckModel.TruckModelCategory.Name.ToLower() == "lvline" && DbFunctions.TruncateTime(x.ActualOfflineDate) >= DbFunctions.TruncateTime(firstDayofThisMonth) && DbFunctions.TruncateTime(x.ActualOfflineDate) < DbFunctions.TruncateTime(dateToday)).Count();

            return new ProductionStatusBoardValidationDTO
            {
                HVLineData = (hvMTHTarget == null) ? "0" : hvTruckScannedOffTillYesterdayCount.ToString(),
                LVLineData = (lvMTHTarget == null) ? "0" : lvTruckScannedOffTillYesterdayCount.ToString()
            };
        }

        public ProductionStatusBoardValidationDTO LineStopDailyGoal()
        {
            var thisMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var mthTarget = _taktTimeRepository.TableAsNoTracking.Where(t => DbFunctions.TruncateTime(t.TaktTimeDate) == thisMonth);
            var hvMTHTarget = mthTarget.FirstOrDefault(t => t.AndOnLocation.Name == "hv");
            var lvMTHTarget = mthTarget.FirstOrDefault(t => t.AndOnLocation.Name == "lv");

            return new ProductionStatusBoardValidationDTO
            {
                HVLineData = (hvMTHTarget == null) ? "0" : hvMTHTarget.LineStopGoal.ToString(),
                LVLineData = (lvMTHTarget == null) ? "0" : lvMTHTarget.LineStopGoal.ToString()
            };
        }
        public ProductionStatusBoardValidationDTO LineStopYesterday()
        {
            var holidayDateList = _commonService.GetHolidayList().Select(h => DateTime.Parse(h)).OrderByDescending(h => h);
            var lastWorkingDay = DateTime.Now.AddDays(-1);
            foreach (var item in holidayDateList)
            {
                if (lastWorkingDay != item && lastWorkingDay.DayOfWeek != DayOfWeek.Saturday && lastWorkingDay.DayOfWeek != DayOfWeek.Sunday)
                {
                    break;
                }
                else
                {
                    lastWorkingDay = lastWorkingDay.AddDays(-1);
                }
            }
            var result = GetLineStopData(lastWorkingDay, null);

            return new ProductionStatusBoardValidationDTO
            {
                HVLineData = result.HVLineData.ToString(), 
                LVLineData = result.LVLineData.ToString() 
            };
        }
        public ProductionStatusBoardValidationDTO LineStopAveMTD()
        {
            var dateToday = DateTime.Now;
            var dateYesterday = dateToday.AddDays(-1);
            var firstDayofThisMonth = new DateTime(dateToday.Year, dateToday.Month, 1);

            var result = GetLineStopData(firstDayofThisMonth, dateYesterday);

            var dateList = new List<DateTime>();
            var noOfWorkingDays = 0;
            for (int i = firstDayofThisMonth.Day; i < dateToday.Day; i++)
            {
                var date = new DateTime(dateToday.Year, dateToday.Month, i);
                dateList.Add(date);
                noOfWorkingDays++;
            }

            if (dateList.Any())
            {
                var holidayDateList = _commonService.GetHolidayList();
                foreach (var item in holidayDateList)
                {
                    var date = DateTime.Parse(item);

                    if (dateList.Contains(date))
                    {
                        noOfWorkingDays--;
                    }
                    else if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                    {
                        noOfWorkingDays--;
                    }
                }
            }
            return new ProductionStatusBoardValidationDTO
            {
                HVLineData = (noOfWorkingDays == 0) ? "0" : (Math.Round(Convert.ToDecimal(result.HVLineData) / noOfWorkingDays)).ToString(),
                LVLineData = (noOfWorkingDays == 0) ? "0" : (Math.Round(Convert.ToDecimal(result.LVLineData) / noOfWorkingDays)).ToString()
            };
            //return new ProductionStatusBoardValidationDTO
            //{
            //    HVLineData = "0",
            //    LVLineData = "0"
            //};
        }

        public string TimeFormat(Int64 timeelapsed)
        {
            var t = TimeSpan.FromMilliseconds(timeelapsed);
            return string.Format("{0:D2}:{1:D2}:{2:D2}",
                         t.Hours,
                         t.Minutes,
                         t.Seconds);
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

        private ProductionStatusBoardValidationDTO GetLineStopData(DateTime fromDate,DateTime? toDate)
        {
            List<AndOnDTO> stationToSet = new List<AndOnDTO>();
            List<EventTimeDuration> eventList = new List<EventTimeDuration>();
            var color = _andOnColorRepository.TableAsNoTracking.Where(s => s.IssueLevelName == "Green").FirstOrDefault();
            var andonEventResponseFlashData = _andonEventResponseFlashRepository.TableAsNoTracking.ToList();
            var station = (from q in _andOnStationRepository.TableAsNoTracking
                           join s in _andOnStationStatusRepository.TableAsNoTracking on q.Id equals s.AndOnStationId
                            into a
                           from b in a.DefaultIfEmpty()
                           join f in _andonEventResponseFlashRepository.TableAsNoTracking on q.Id equals f.AndonStationId
                           into g
                           from h in g.DefaultIfEmpty()
                           select new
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
                               ShouldFlashForPendingResponse = (h == null) ? false : h.ShouldFlash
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
                TimerDuration = 0,
                ShouldFlashForPendingResponse = a.ShouldFlashForPendingResponse

            }).ToList();

            stationToSet = stationList;
            var stopStartDate = _MISShiftEventRepository.TableAsNoTracking.OrderByDescending(s => s.Date).FirstOrDefault();

            var date = fromDate;
            if (stopStartDate != null)
            {
                date = fromDate;
            }
            var eventWithoutTimediff = new List<EventTimeDuration>();
            //var eventWithoutTimediff = _andOnEventRepository.TableAsNoTracking.Where(s => s.IsResolved == true).Select(s => new EventTimeDuration()
            //{
            //    andonEventId = s.Id,
            //    AndOnLocationId = s.AndOnStation.AndOnLocationId,
            //    AndOnLocation = s.AndOnStation.AndOnLocation.Name,
            //    IssuedStartTime = s.IssueStartTime,
            //    IssuedEndTime = s.IssueEndTime.Value,
            //    IsResolved = s.IsResolved,
            //    Statiion = s.AndOnStationId,
            //    Stat = s.AndOnStation.Name,
            //    Duration = DbFunctions.DiffMilliseconds(s.IssueStartTime, s.IssueEndTime.Value),
            //    AndOnIssueLevel = s.AndOnIssueLevel.Color
            //}).ToList();

            if (toDate.HasValue)
            {
                eventWithoutTimediff = _andOnEventRepository.TableAsNoTracking.Where(s => s.IsResolved == true &&
                    EntityFunctions.TruncateTime(s.IssueStartTime) >= EntityFunctions.TruncateTime(date)
                    && EntityFunctions.TruncateTime(s.IssueStartTime) <= EntityFunctions.TruncateTime(toDate)
                    ).Select(s => new EventTimeDuration()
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
            }
            else
            {
                eventWithoutTimediff = _andOnEventRepository.TableAsNoTracking.Where(s => s.IsResolved == true &&
                     EntityFunctions.TruncateTime(s.IssueStartTime) == EntityFunctions.TruncateTime(date)
                    ).Select(s => new EventTimeDuration()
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
            }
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
                    AndonEventId = a.Id,
                    AndOnStationId = a.AndOnStationId,
                    TimeLagEventStoppage = b.Select(j => j.TimeLagEventStoppage).FirstOrDefault()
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
            var locationList = eventList.GroupBy(L => new { LocationId = L.AndOnLocationId, LocationName = L.AndOnLocation }).Select(g => new LocationListDTO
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

            var hvIssueLevelRed = locationMapList.FirstOrDefault(x => x.LocationName == "hv").DurationForLastIssueLevelRed;
            var lvIssueLevelRed = locationMapList.FirstOrDefault(x => x.LocationName == "lv").DurationForLastIssueLevelRed;

            var hvLineData = string.IsNullOrEmpty(hvIssueLevelRed) ? 0 : Math.Round(TimeSpan.Parse(hvIssueLevelRed).TotalMinutes, 1);
            var lvLineData = string.IsNullOrEmpty(lvIssueLevelRed) ? 0 : Math.Round(TimeSpan.Parse(lvIssueLevelRed).TotalMinutes, 1);

            return new ProductionStatusBoardValidationDTO
            {
                HVLineData = hvLineData.ToString(), //(hvMTHTarget.Rate * noOfWorkingDays).ToString(),
                LVLineData = lvLineData.ToString() //(lvMTHTarget.Rate * noOfWorkingDays).ToString()
            };
        }
    }
}
