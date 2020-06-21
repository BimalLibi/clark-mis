using ManufacturingInformationSystem.Entities.DTOModel;
using Repository.Pattern.Ef6.Repositories;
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
        private readonly IAndonEventResponseRepository _andOnEventResponseRepository;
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
            IAndonEventResponseRepository andOnEventResponseRepository,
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
            _andOnEventResponseRepository = andOnEventResponseRepository;
            _andOnEventStoppageRepository = andOnEventStoppageRepository;
            _andOnColorRepository = andOnColorRepository;
            _andOnStationRepository = andOnStationRepository;
            _andOnStationStatusRepository = andOnStationStatusRepository;
            _andonEventResponseFlashRepository = andonEventResponseFlashRepository;
            _andOnLocationRepository = andOnLocationRepository;
            _commonService = commonService;
        }

        public ProductionStatusBoardValidationDTO GetThisMonthProductionRate()
        {
            var thisMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var mthTarget = _taktTimeRepository.TableAsNoTracking.Where(t => DbFunctions.TruncateTime(t.TaktTimeDate) == thisMonth);
            var hvMTHTarget = mthTarget.FirstOrDefault(t => t.AndOnLocation.Name == "hv");
            var lvMTHTarget = mthTarget.FirstOrDefault(t => t.AndOnLocation.Name == "lv");

            return new ProductionStatusBoardValidationDTO
            {
                HVLineData = (hvMTHTarget == null) ? "0" : Convert.ToString(hvMTHTarget.Rate),
                LVLineData = (lvMTHTarget == null) ? "0" : Convert.ToString(lvMTHTarget.Rate)
            };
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
            var holidayDateList = _commonService.GetHolidayList().Select(h => DateTime.Parse(h).Date);
            var lastWorkingDay = DateTime.Now.AddDays(-1);
            while (holidayDateList.Contains(lastWorkingDay.Date) || lastWorkingDay.DayOfWeek == DayOfWeek.Saturday || lastWorkingDay.DayOfWeek == DayOfWeek.Sunday)
            {
                lastWorkingDay = lastWorkingDay.AddDays(-1);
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
                var holidayDateList = _commonService.GetHolidayList().Select(h => DateTime.Parse(h).Date);
                foreach (var date in dateList)
                {
                    if (holidayDateList.Contains(date.Date) || date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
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
                var holidayDateList = _commonService.GetHolidayList().Select(h => DateTime.Parse(h).Date);
                foreach (var date in dateList)
                {
                    if (holidayDateList.Contains(date.Date) || date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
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
            var holidayDateList = _commonService.GetHolidayList().Select(h => DateTime.Parse(h).Date);
            var lastWorkingDay = DateTime.Now.AddDays(-1);
            while (holidayDateList.Contains(lastWorkingDay.Date) || lastWorkingDay.DayOfWeek == DayOfWeek.Saturday || lastWorkingDay.DayOfWeek == DayOfWeek.Sunday)
            {
                lastWorkingDay = lastWorkingDay.AddDays(-1);
            }
            var result = GetLineStopDataTillYesterday(lastWorkingDay);

            return new ProductionStatusBoardValidationDTO
            {
                HVLineData = Math.Round(Convert.ToDouble(result.HVLineData), 1).ToString(), 
                LVLineData = Math.Round(Convert.ToDouble(result.LVLineData), 1).ToString() 
            };
        }
        public ProductionStatusBoardValidationDTO LineStopAveMTD()
        {
            var dateToday = DateTime.Now;
            var firstDayofThisMonth = new DateTime(dateToday.Year, dateToday.Month, 1);

            var result = GetLineStopDataTillYesterday(firstDayofThisMonth);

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
                var holidayDateList = _commonService.GetHolidayList().Select(h => DateTime.Parse(h).Date);
                foreach (var date in dateList)
                {
                    if (holidayDateList.Contains(date.Date) || date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                    {
                        noOfWorkingDays--;
                    }
                }
            }
            return new ProductionStatusBoardValidationDTO
            {
                HVLineData = (noOfWorkingDays == 0) ? "0" : Math.Round(Convert.ToDecimal(result.HVLineData) / noOfWorkingDays, 1).ToString(),
                LVLineData = (noOfWorkingDays == 0) ? "0" : Math.Round(Convert.ToDecimal(result.LVLineData) / noOfWorkingDays, 1).ToString()
            };
        }

        private ProductionStatusBoardValidationDTO GetLineStopDataTillYesterday(DateTime fromDate)
        {
            var events = _andOnEventRepository.GetAllQueryable().Where(e=> 
            e.AndOnIssueLevel.Color == "Red"
            //&& e.IsResolved == true
            && (e.AndOnStation.AndOnLocation.Name == "lv" || e.AndOnStation.AndOnLocation.Name == "hv")
            && e.IssueStartTime >= fromDate
            && e.IssueStartTime < DateTime.Today
            && e.IssueEndTime < DateTime.Today);

            if (!events.Any())
            {
                return new ProductionStatusBoardValidationDTO
                {
                    HVLineData = "0",
                    LVLineData = "0" 
                };
            }

            var eventList = events.Select(e => new EventListDTO
            {
                EventId = e.Id,
                Location = e.AndOnStation.AndOnLocation.Name,
                RedIssueLevelDuration = DbFunctions.DiffMilliseconds(e.IssueStartTime, e.IssueEndTime)
            }).ToList();

            var eventListId = eventList.Select(e => e.EventId);
            var stoppage = _andOnEventStoppageRepository.GetAllQueryable()
                .Where(s => eventListId.Contains(s.AndonEventId))
                .Select(s => new EventStoppageDurationDTO
                {
                    EventId = s.AndonEventId,
                    StoppageDuration = DbFunctions.DiffMilliseconds(s.IssueStartTime, s.IssueEndTime)
                }).ToList();
            var stoppageDuration =stoppage.GroupBy(g => g.EventId).Select(g => new EventStoppageDurationDTO
                {
                    EventId = g.Key,
                    StoppageDuration = g.Sum(s => s.StoppageDuration.Value)
                });
            var locationData = (from e in eventList
                                join s in stoppageDuration on e.EventId equals s.EventId into left
                                from l in left.DefaultIfEmpty()
                                select new
                                {
                                    e.Location,
                                    RedIssueLevelDuration = e.RedIssueLevelDuration.Value - ((l == null) ? 0 : l.StoppageDuration.Value)
                                })
                .GroupBy(g => g.Location)
                .Select(l => new LocationDataDTO
                {
                    Location = l.Key,
                    TotalRedIssueLevelDuration = TimeSpan.FromMilliseconds(l.Sum(s => s.RedIssueLevelDuration)).TotalMinutes
                });
            var hvLineData = locationData.Where(l => l.Location == "hv").FirstOrDefault();
            var lvLineData = locationData.Where(l => l.Location == "lv").FirstOrDefault();

            return new ProductionStatusBoardValidationDTO
            {
                HVLineData = hvLineData == null ? "0" : hvLineData.TotalRedIssueLevelDuration.ToString(),
                LVLineData = lvLineData == null ? "0" : lvLineData.TotalRedIssueLevelDuration.ToString()
            };
        }
    }
}
