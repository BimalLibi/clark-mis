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
                HVLineData = (noOfWorkingDays == 0) ? "0" : (Math.Round(Convert.ToDecimal(result.HVLineData) / noOfWorkingDays)).ToString(),
                LVLineData = (noOfWorkingDays == 0) ? "0" : (Math.Round(Convert.ToDecimal(result.LVLineData) / noOfWorkingDays)).ToString()
            };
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
            var events = _andOnEventResponseRepository.GetAllQueryable().Where(e=> e.AndOnIssueLevel.Color == "Red");
            if (toDate.HasValue)
            {
                events = events.Where(e => e.AndOnEvent.IsResolved == true && e.ResponseAwaitingFromDateTime >= fromDate && e.ResponseAwaitingFromDateTime <= toDate.Value && e.RespondedAtDateTime < toDate);
            }
            else
            {
                events = events.Where(e => e.AndOnEvent.IsResolved == true && e.ResponseAwaitingFromDateTime >= fromDate && e.ResponseAwaitingFromDateTime <= DateTime.Today && e.RespondedAtDateTime < DateTime.Today);
            }
            double hvLineData;
            double lvLineData;

            if (!events.Any())
            {
                return new ProductionStatusBoardValidationDTO
                {
                    HVLineData = "0",
                    LVLineData = "0" 
                };
            }

            var eventList = events.Select(e => new
            {
                Location = e.AndOnEvent.AndOnStation.AndOnLocation.Name,
                RedIssueLevelDuration = ((e.RespondedAtDateTime.Value - e.ResponseAwaitingFromDateTime)).TotalMilliseconds - (e.AndonStoppageDuration ?? 0)
            }).ToList();

            var locationData = eventList.GroupBy(l => l.Location).Select(l => new
            {
                Location = l.Key,
                TotalRedIssueLevelDuration = TimeSpan.FromMilliseconds(l.Sum(s => s.RedIssueLevelDuration)).TotalMinutes
            });
            hvLineData = locationData.Where(l => l.Location == "hv").FirstOrDefault().TotalRedIssueLevelDuration;
            lvLineData = locationData.Where(l => l.Location == "lv").FirstOrDefault().TotalRedIssueLevelDuration;

            return new ProductionStatusBoardValidationDTO
            {
                HVLineData = hvLineData.ToString(),
                LVLineData = lvLineData.ToString() 
            };
        }
    }
}
