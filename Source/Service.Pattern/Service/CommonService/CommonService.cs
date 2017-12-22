using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using Newtonsoft.Json;
using Repository.Identity;
using Repository.Pattern.Infrastructure.Core;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;
using Service.Pattern.Service;
using Service.Pattern.Service.AndOnBulbService;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;

namespace Service.Pattern
{
    public class CommonService : ICommonService
    {
        private readonly IApplicationUserRepository _applicationUserRepository;
        private readonly IApplicationUserRoleRepository _applicationUserRoleRepository;
        private readonly IApplicationRoleRepository _applicationRoleRepository;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IECRTypeRepository _ECRTypeRepository;
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly ITruckModelRepository _truckModelRepository;
        private readonly IUserManagementService _userManagementService;
        private readonly IProductionOrdersStatusRepository _prodOSRepo;
        private readonly IJobCardRepository _jobCardRepo;
        private readonly IReasonRepository _reasonRepo;
        private readonly IApplicationConfigRepository _applicationConfig;
        private readonly IAndOnCategoryRepository _andOnCategoryRepository;
        private readonly IAndOnIssueLevelRepository _andOnColorRepository;
        private readonly IAndOnLocationRepository _andOnLocationRepository;
        private readonly ICellProviderRepository _cellProviderRepository;

        private readonly IAndOnStationStatusRepository _andOnStationStatusRepository;
        private readonly IAndOnEventRepository _andOnEventRepository;
        private readonly IMISShiftEventRepository _MISShiftEventRepository;
        private readonly IUserNotificationMatrixRepository _userNotificationMatrixRepository;
        private readonly IAndOnStationRepository _andOnStationRepository;
        private readonly ISendEmailService _sendEmailService;
        private readonly IAndOnService _andOnService;
        private readonly IAndOnStationBulbRepository _andOnStationbulbRepository;
        private readonly IAndOnBulbService _andOnBulbService;
        public CommonService(IApplicationUserRepository applicationUserRepository,
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IECRTypeRepository ECRTypeRepository,
            ITruckModelRepository truckModelRepository,
            IUserManagementService userManagementService,
            IProductionOrdersStatusRepository prodOSRepo,
            IJobCardRepository jobCardRepo,
            IReasonRepository reasonRepo,
            IApplicationConfigRepository applicationConfig,
            IAndOnCategoryRepository andOnCategoryRepository,
            IAndOnIssueLevelRepository andOnColorRepository,
            IAndOnLocationRepository andOnLocationRepository,
             ICellProviderRepository cellProviderRepository,
             IAndOnStationStatusRepository andOnStationStatusRepository,
             IAndOnEventRepository andOnEventRepository,
             IMISShiftEventRepository MISShiftEventRepository,
             IApplicationUserRoleRepository applicationUserRoleRepository,
             IApplicationRoleRepository applicationRoleRepository,
             IUserNotificationMatrixRepository userNotificationMatrixRepository,
             IAndOnStationRepository andOnStationRepository,
             ISendEmailService sendEmailService,
             IAndOnService andOnService,
            IAndOnStationBulbRepository andOnStationBulbRepository,
            IAndOnBulbService andOnBulbService
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            this._ECRTypeRepository = ECRTypeRepository;
            this._applicationUserRepository = applicationUserRepository;
            this._truckModelRepository = truckModelRepository;
            this._userManagementService = userManagementService;
            this._prodOSRepo = prodOSRepo;
            this._jobCardRepo = jobCardRepo;
            this._reasonRepo = reasonRepo;
            this._applicationConfig = applicationConfig;
            this._andOnCategoryRepository = andOnCategoryRepository;
            this._andOnColorRepository = andOnColorRepository;
            this._andOnLocationRepository = andOnLocationRepository;
            this._cellProviderRepository = cellProviderRepository;
            this._andOnStationStatusRepository = andOnStationStatusRepository;
            this._andOnEventRepository = andOnEventRepository;
            this._MISShiftEventRepository = MISShiftEventRepository;
            this._applicationUserRoleRepository = applicationUserRoleRepository;
            this._applicationRoleRepository = applicationRoleRepository;
            this._userNotificationMatrixRepository = userNotificationMatrixRepository;
            this._andOnStationRepository = andOnStationRepository;
            this._sendEmailService = sendEmailService;
            this._andOnService = andOnService;
            this._andOnStationbulbRepository = andOnStationBulbRepository;
            this._andOnBulbService = andOnBulbService;
        }

        public IQueryable<ApplicationConfig> GetAllConfiguration()
        {
            return this._applicationConfig.TableAsNoTracking;
        }
        public IQueryable<ProductionOrdersStatus> GetAllProductionOrderStatus()
        {
            return this._prodOSRepo.TableAsNoTracking;
        }

        public IQueryable<JobCard> GetAllJobCard()
        {
            return this._jobCardRepo.TableAsNoTracking;
        }

        public IQueryable<Reason> GetAllReason()
        {
            return this._reasonRepo.TableAsNoTracking;
        }

        public List<string> GetHolidayList()
        {
            string conString = WebConfigurationManager.ConnectionStrings["HolidayDataConStr"].ConnectionString;
            using (SqlConnection con =
            new SqlConnection(conString))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    var lastyear = DateTime.Now.Year - 1;

                    cmd.CommandText = "SELECT * FROM Holiday WHERE YEAR(HolidayDate) >= '" + lastyear + "'";

                    SqlDataAdapter sdaDealers = new SqlDataAdapter(cmd);
                    DataTable dtTruckData = new DataTable();
                    sdaDealers.Fill(dtTruckData);
                    List<string> dateList = new List<string>();

                    foreach (DataRow row in dtTruckData.Rows)
                    {
                        var date = DateTime.Parse(row["HolidayDate"].ToString());
                        dateList.Add(date.ToString("MM/dd/yyyy"));
                    }

                    return dateList;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

        }

        public ValidationDTO UpdateConfigNumberOfDays(int day)
        {
            var result = new ValidationDTO();
            try
            {
                if (day > 0)
                {
                    var model = _applicationConfig.GetAllQueryable().Where(q => q.KeySystemName == "NumberofDays").FirstOrDefault();
                    model.KeyValue = day.ToString();

                    _applicationConfig.Update(model);

                    result.Output = _unitOfWork.Commit();
                    result.Message = "Configuration Number of Days was successfully updated.";
                }
                else
                {
                    result.Output = false;
                    result.Message = "Configuration Number of Days entered was not valid.";
                }
                return result;
            }
            catch (Exception ex)
            {
                result.Output = false;
                result.Message = ex.Message;
                return result;
            }
        }

        public IQueryable<AndOnCategory> GetAllAndOnCategories()
        {
            return _andOnCategoryRepository.TableAsNoTracking.Where(q => q.IsActive == true).OrderBy(q => q.Category);
        }
        public IQueryable<AndOnIssueLevel> GetAllAndOnColor()
        {
            return this._andOnColorRepository.TableAsNoTracking.OrderBy(q => q.IssueLevelOrder);
        }
        public IQueryable<AndOnLocation> GetAllAndOnLocation()
        {
            return _andOnLocationRepository.TableAsNoTracking.Where(q => q.IsActive == true).OrderBy(q => q.AndOnLines);
        }
        public IQueryable<CellProvider> GetAllCellProvider()
        {
            return _cellProviderRepository.TableAsNoTracking.Where(q => q.IsActive == true).OrderBy(q => q.CellphoneProviderName);
        }

        public ValidationDTO ReportAndOnIssue(AndOnIssueLevelDTO model)
        {
            var result = new ValidationDTO();
            result.Output = true;
            if (model.IssueLevelId == Guid.Empty)
            {
                result.Output = false;
                result.Message = "Issue level should be selected";
                return result;
            }
            if (this.GetEndShiftTime() != null)
            {
                result.Output = false;
                result.Message = "The shift has ended. Please start the shift to raise and issue";
                return result;
            }
            var issueTime = DateTime.Now;

            var issuelevel = _andOnColorRepository.GetAllQueryable().OrderBy(q => q.IssueLevelOrder).FirstOrDefault();
            var selectedIssueLevel = _andOnColorRepository.TableAsNoTracking.Where(q => q.Id == model.IssueLevelId).Select(q => q.IssueLevelName).FirstOrDefault();
            var selectedStation = _andOnStationRepository.TableAsNoTracking.Where(q => q.Id == model.AndOnStationId).Select(q => q.Code).FirstOrDefault();
            var andOnStationStatus = _andOnStationStatusRepository.GetAllQueryable().Where(q => q.AndOnStationId == model.AndOnStationId);
            var andOnEvent = _andOnEventRepository.GetAllQueryable().Where(q => q.AndOnStationId == model.AndOnStationId && EntityFunctions.TruncateTime(q.IssueStartTime) == EntityFunctions.TruncateTime(DateTime.Now) && (q.IsResolved == false || q.IsResolved == null)).FirstOrDefault();
            if (andOnEvent == null)
            {
                if (model.IssueLevelId == issuelevel.Id)
                {
                    result.Output = false;
                    result.Message = "Issue level green cannot recorded";
                    return result;
                }

                var newEvent = new AndOnEvent();
                newEvent.Id = Guid.NewGuid();
                newEvent.IssueStartTime = DateTime.Now;
                newEvent.AndOnCategoryId = model.Category;
                newEvent.AndOnIssueLevelId = model.IssueLevelId;
                newEvent.AndOnStationId = model.AndOnStationId;
                newEvent.CreatedDate = DateTime.Now;
                newEvent.ModifiedDate = DateTime.Now;
                newEvent.Comments = model.Comment;
                _andOnEventRepository.Insert(newEvent);
                issueTime = newEvent.IssueStartTime;
                //_unitOfWork.Commit();
            }
            else
            {
                if (andOnEvent.AndOnIssueLevelId == issuelevel.Id)
                {
                    result.Output = false;
                    result.Message = "The station is already green";
                    return result;
                }

                if (model.IssueLevelId == issuelevel.Id)
                {
                    if (model.Category == null || model.Category == Guid.Empty)
                    {
                        result.Output = false;
                        result.Message = "Please enter Category before closing the issue";
                        return result;
                    }

                    issueTime = andOnEvent.IssueStartTime;
                    andOnEvent.IssueEndTime = DateTime.Now;
                    andOnEvent.IsResolved = true;
                    andOnEvent.AndOnCategoryId = model.Category;
                    andOnEvent.Comments = model.Comment;
                    _andOnEventRepository.Update(andOnEvent);

                }
                else
                {
                    andOnEvent.AndOnIssueLevelId = model.IssueLevelId;
                    andOnEvent.IssueEndTime = null;
                    andOnEvent.AndOnCategoryId = model.Category;
                    andOnEvent.ModifiedDate = DateTime.Now;
                    andOnEvent.Comments = model.Comment;
                    _andOnEventRepository.Update(andOnEvent);

                    issueTime = andOnEvent.IssueStartTime;
                }
            }

            if (andOnStationStatus.Any())
            {
                var status = andOnStationStatus.FirstOrDefault();
                status.AndOnIssueLevelId = model.IssueLevelId;
                status.IssueStartTime = DateTime.Now;

                status.ModifiedDate = DateTime.Now;
                status.AndOnCategoryId = model.Category;

                _andOnStationStatusRepository.Update(status);
                //_unitOfWork.Commit();
            }
            else
            {
                var andOnStationStatusNew = new AndOnStationStatus();
                andOnStationStatusNew.Id = Guid.NewGuid();
                andOnStationStatusNew.AndOnIssueLevelId = model.IssueLevelId;
                andOnStationStatusNew.AndOnStationId = model.AndOnStationId;
                andOnStationStatusNew.IssueStartTime = DateTime.Now;
                andOnStationStatusNew.CreatedDate = DateTime.Now;
                andOnStationStatusNew.ModifiedDate = DateTime.Now;
                andOnStationStatusNew.AndOnCategoryId = model.Category;

                _andOnStationStatusRepository.Insert(andOnStationStatusNew);
                //_unitOfWork.Commit();
            }

            result.Output = _unitOfWork.Commit();
            if (result.Output)
            {

                bool a = _andOnBulbService.ExecuteAction(model.AndOnStationId, model.IssueLevelId, BulbAction.TurnOn);
                if (model.IssueLevelId != issuelevel.Id)
                {
                    var lineId = _andOnStationRepository.TableAsNoTracking.Where(q => q.Id == model.AndOnStationId).Select(q => q.AndOnLocationId).FirstOrDefault();
                    var userList = new List<UserNotificationMatrixDTO>();
                    var userListForSms = new List<UserNotificationMatrixDTO>();
                    var category = string.Empty;
                    var subject = "Issue";
                    var body = "Station: " + selectedStation + " down. Andon level: " + selectedIssueLevel;
                    if (model.Category != null)
                    {
                        category = _andOnCategoryRepository.GetAllQueryable().Where(q => q.Id == model.Category).Select(q => q.Category).FirstOrDefault();
                        body += " Category: " + category;
                    }

                    userListForSms = this.GetUserNotificationMatrix(model.IssueLevelId, model.Category, lineId);
                    if (Int32.Parse(ConfigurationManager.AppSettings["IsProductionEnvironment"]) != 1)
                    {
                        var mailToList = ConfigurationManager.AppSettings["EmailRecipient"].ToString().Split(',');
                        foreach (var mailTo in mailToList)
                        {
                            var defaultUser = new UserNotificationMatrixDTO();
                            defaultUser.Email = mailTo;
                            userList.Add(defaultUser);
                        }
                    }
                    else
                    {
                        userList = this.GetUserNotificationMatrix(model.IssueLevelId, model.Category, lineId);
                    }

                    Parallel.ForEach(userList, item =>
                    {
                        this._sendEmailService.SendEmail(
                            to: item.Email,
                            subject: subject,
                            message: body);
                    });
                    var cellproviders = _cellProviderRepository.TableAsNoTracking.ToList();
                    var users = (from q in userListForSms.AsQueryable()
                                 join c in cellproviders on q.CellphoneProvider equals c.Id
                                 where q.CellphoneProvider != null && q.PhoneNumber != null
                                 select new
                                 {
                                     phoneNumber = q.PhoneNumber,
                                     cellprovider = c.SMSDomain
                                 }).ToList();

                    Parallel.ForEach(users, item =>
                    {
                        this._sendEmailService.SendSMS(
                            phoneNumber: item.phoneNumber,
                            cellProvider: item.cellprovider,
                            subject: subject,
                            body: body);
                    });
                }
            }
            var getLocation=_andOnStationRepository.GetAllQueryable().Where(s=>s.Id==model.AndOnStationId).FirstOrDefault();
            LocationMapDTO locationMap = _andOnService.GetAllAndOnStation().Where(s => s.LocationId == getLocation.AndOnLocationId).FirstOrDefault();
            var station = locationMap.Station.Where(s => s.AndOnStationId == model.AndOnStationId).FirstOrDefault();
            srLocationMapDTO signalRValue = new srLocationMapDTO()
            {
                Color = station.Color,
                LocationName=locationMap.LocationName,
                Duration = locationMap.Duration,
                FullCycleCount = locationMap.FullCycleCount,
                IssueCategory = station.IssueCategory,
                IssueLevel = "blink" + station.IssueLevel,
                //IssueStartTime = "/Date(" + station.IssueStartTime.Millisecond+ ")/",
                IssueStartTime = Convert.ToString(issueTime),
                LocationId = locationMap.LocationId,
                ShowCategoryAndTimer = station.ShowCategoryAndTimer,
                StationId = station.AndOnStationId,
                //StationCode=station.StationCode,
                //ShowStationName=station.ShowStationName
                
            };
            List<LatestColorCodeDTO> ColorBlink = _andOnService.GetColorCodeForBlink();
            result.srLocationDTO = signalRValue;
            result.srColorBlink = ColorBlink;
            return result;
        }

        public List<UserNotificationMatrixDTO> GetUserNotificationMatrix(Guid issueId, Guid? categoryId, Guid lineId)
        {
            var result = new List<UserNotificationMatrixDTO>();
            //
            if (lineId != Guid.Empty)
            {
                var cellLeadList = (from q in _applicationUserRepository.TableAsNoTracking
                                    join ru in _applicationUserRoleRepository.TableAsNoTracking
                                    on q.Id equals ru.UserId
                                    join r in _applicationRoleRepository.TableAsNoTracking
                                    on ru.RoleId equals r.Id
                                    where r.Description == "celllead"
                                    select new UserNotificationMatrixDTO
                                    {
                                        PhoneNumber = q.PhoneNumber,
                                        CellphoneProvider = q.CellProviders,
                                        Name = q.FirstName + " " + q.LastName,
                                        UserId = q.Id,
                                        Email = q.Email
                                    }).ToList();

                var cellLeadUserList = cellLeadList.Select(q => q.UserId).ToList();

                var userNotificationMatrix = (from q in _userNotificationMatrixRepository.TableAsNoTracking
                                              join u in _applicationUserRepository.TableAsNoTracking
                                              on q.UserId equals u.Id
                                              where (q.AndOnIssueLevelId == issueId && q.AndOnLocationId == lineId) && (categoryId != null && q.AndOnCategoryId == categoryId)
                                              && !(cellLeadUserList.Contains(q.UserId))
                                              select new UserNotificationMatrixDTO
                                              {
                                                  PhoneNumber = u.PhoneNumber,
                                                  CellphoneProvider = u.CellProviders,
                                                  UserId = u.Id,
                                                  Name = u.FirstName + " " + u.LastName,
                                                  Email = u.Email
                                              }).ToList();

                result = cellLeadList.Concat(userNotificationMatrix).ToList();
            }

            return result;
        }

        public ValidationDTO StartEndShift(bool isStartShift)
        {
            var result = new ValidationDTO();
            var isUpdated = false;
            var eventShift = _MISShiftEventRepository.GetAllQueryable().Where(q => EntityFunctions.TruncateTime(q.Date) == EntityFunctions.TruncateTime(DateTime.Now)).FirstOrDefault();
            if (eventShift == null)
            {
                if (isStartShift)
                {
                    var startEventShift = new MISShiftEvent();
                    startEventShift.Id = Guid.NewGuid();
                    startEventShift.Date = DateTime.Now;
                    startEventShift.StartDate = DateTime.Now;
                    startEventShift.CreatedDate = DateTime.Now;
                    startEventShift.CreatedById = _userManagementService.GetAllUser().Where(q => q.UserName == "admin").Select(q => q.Id).FirstOrDefault();
                    _MISShiftEventRepository.Insert(startEventShift);
                    isUpdated = true;
                    var startPendingEvents = StartAllPendingEvents();
                    isUpdated = isUpdated || startPendingEvents;
                }
                else
                {
                    var previousShift = _MISShiftEventRepository.GetAllQueryable().Where(q => EntityFunctions.TruncateTime(q.Date) < EntityFunctions.TruncateTime(DateTime.Now))
                        .OrderByDescending(q => q.Date)
                        .FirstOrDefault();
                    if (previousShift != null)
                    {
                        previousShift.EndDate = DateTime.Now;
                        _MISShiftEventRepository.Update(previousShift);
                    }
                    else
                    {
                        var startEventShift = new MISShiftEvent();
                        startEventShift.Id = Guid.NewGuid();
                        startEventShift.Date = DateTime.Now;
                        startEventShift.StartDate = DateTime.Now;
                        startEventShift.EndDate = DateTime.Now;
                        startEventShift.CreatedDate = DateTime.Now;
                        startEventShift.CreatedById = _userManagementService.GetAllUser().Where(q => q.UserName == "admin").Select(q => q.Id).FirstOrDefault();
                        _MISShiftEventRepository.Insert(startEventShift);
                    }
                    isUpdated = true;
                    var stopAllExistingEvents = StopAllExistingEvents();
                    isUpdated = isUpdated || stopAllExistingEvents;
                }
            }
            else
            {
                if (eventShift.StartDate != null)
                {
                    if (eventShift.EndDate == null)
                    {
                        isUpdated = true;
                        eventShift.EndDate = DateTime.Now;
                        eventShift.ModifiedDate = DateTime.Now;
                        _MISShiftEventRepository.Update(eventShift);
                        var stopAllExistingEvents = StopAllExistingEvents();
                        isUpdated = isUpdated || stopAllExistingEvents;
                    }
                    else
                    {
                        isUpdated = true;
                        eventShift.EndDate = null;
                        eventShift.ModifiedDate = null;
                        _MISShiftEventRepository.Update(eventShift);
                        var startPendingEvents = StartTodaysClosedEvents();
                        isUpdated = isUpdated || startPendingEvents;
                    }
                }
                else
                {
                    isUpdated = true;
                    eventShift.StartDate = DateTime.Now;
                    _MISShiftEventRepository.Update(eventShift);
                    var startPendingEvents = StartAllPendingEvents();
                    isUpdated = isUpdated || startPendingEvents;
                }
            }

            if (isUpdated)
            {
                result.Output = _unitOfWork.Commit();
            }
            var endShiftTime  = _andOnService.GetEndShiftTime();
            result.srEndShiftTime = endShiftTime;
            return result;
        }

        public bool StartTodaysClosedEvents()
        {
            var result = new ValidationDTO();
            result.Output = false;
            var todaysEvent = _andOnEventRepository.TableAsNoTracking.Where(q => EntityFunctions.TruncateTime(q.IssueStartTime) == EntityFunctions.TruncateTime(DateTime.Now)
                                    && q.IsResolvedOnSameDay == false).ToList();
            foreach (var item in todaysEvent)
            {
                item.IssueEndTime = null;
                item.IsResolvedOnSameDay = null;
                item.ModifiedDate = DateTime.Now;
                _andOnEventRepository.Update(item);

                var stationStatus = _andOnStationStatusRepository.GetAllQueryable().Where(q => q.AndOnStationId == item.AndOnStationId).FirstOrDefault();
                stationStatus.AndOnIssueLevelId = item.AndOnIssueLevelId;
                stationStatus.IssueStartTime = item.IssueStartTime;
                stationStatus.AndOnCategoryId = item.AndOnCategoryId;
                _andOnStationStatusRepository.Update(stationStatus);
            }

            if (todaysEvent.Count() > 0)
            {
                result.Output = true;
            }

            return result.Output;
        }

        public bool StartAllPendingEvents()
        {
            var result = new ValidationDTO();
            result.Output = false;

            var previousDaysEvent = (from q in _andOnEventRepository.TableAsNoTracking
                           where (q.IssueStartTime < DateTime.Today)
                           && q.IsResolvedOnSameDay == false
                           && !(from o in _andOnEventRepository.TableAsNoTracking
                                select o.ParentAndOnEventId).Contains(q.Id)
                           select q).ToList();
            foreach (var item in previousDaysEvent)
            {
                var newEvent = new AndOnEvent();
                newEvent.Id = Guid.NewGuid();
                newEvent.IssueStartTime = DateTime.Now;
                newEvent.AndOnCategoryId = item.AndOnCategoryId;
                newEvent.AndOnIssueLevelId = item.AndOnIssueLevelId;
                newEvent.AndOnStationId = item.AndOnStationId;
                newEvent.CreatedDate = DateTime.Now;
                newEvent.ModifiedDate = DateTime.Now;
                newEvent.ParentAndOnEventId = item.Id;
                _andOnEventRepository.Insert(newEvent);

                var stationStatus = _andOnStationStatusRepository.GetAllQueryable().Where(q => q.AndOnStationId == item.AndOnStationId).FirstOrDefault();
                stationStatus.AndOnIssueLevelId = newEvent.AndOnIssueLevelId;
                stationStatus.IssueStartTime = DateTime.Now;
                stationStatus.AndOnCategoryId = newEvent.AndOnCategoryId;
                _andOnStationStatusRepository.Update(stationStatus);
            }

            if (previousDaysEvent.Count() > 0)
            {
                result.Output = true;
            }

            return result.Output;
        }
        public bool StopAllExistingEvents()
        {
            var result = new ValidationDTO();
            result.Output = false;
            var todaysPendingEvent = _andOnEventRepository.TableAsNoTracking.Where(q => EntityFunctions.TruncateTime(q.IssueStartTime) <= EntityFunctions.TruncateTime(DateTime.Now)
                                        && q.IssueEndTime == null).ToList();
            foreach (var item in todaysPendingEvent)
            {
                item.IssueEndTime = DateTime.Now;
                item.IsResolved = false;
                item.IsResolvedOnSameDay = false;
                item.ModifiedDate = DateTime.Now;
                _andOnEventRepository.Update(item);

                var stationStatus = _andOnStationStatusRepository.GetAllQueryable().Where(q => q.AndOnStationId == item.AndOnStationId).FirstOrDefault();
                stationStatus.AndOnIssueLevelId = item.AndOnIssueLevelId;
                stationStatus.IssueStartTime = DateTime.Now;
                stationStatus.AndOnCategoryId = item.AndOnCategoryId;
                _andOnStationStatusRepository.Update(stationStatus);
            }
            if (todaysPendingEvent.Count() > 0)
            {
                result.Output = true;
            }
            return result.Output;
        }

        public bool IsStartShift()
        {
            var eventShift = _MISShiftEventRepository.GetAllQueryable().Where(q => EntityFunctions.TruncateTime(q.Date) == EntityFunctions.TruncateTime(DateTime.Now)).FirstOrDefault();

            if (eventShift == null)
            {
                var previousDaysEvent = _MISShiftEventRepository.GetAllQueryable().Where(q => EntityFunctions.TruncateTime(q.Date) < EntityFunctions.TruncateTime(DateTime.Now)).OrderByDescending(q => q.StartDate).FirstOrDefault();
                if (previousDaysEvent != null)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                if (eventShift.EndDate != null)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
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

        public bool StartShiftSchedular()
        {
            var today = DateTime.Now.ToString("MM/dd/yyyy");
            var holidayList = this.GetHolidayList();
            if (!holidayList.Contains(today))
            {
                var data = StartEndShift(true);
                return data.Output;
            }
            else
            {
                return true;
            }
        }

        public bool EndShiftSchedular()
        {
            var data = StartEndShift(false);
            return data.Output;
        }
        private bool TriggerAndOnBulb(Guid StationId, Guid IssueLevelId, bool isTurnOn)
        {
            try
            {
                var andOnStationbulbData = _andOnStationbulbRepository.TableAsNoTracking.Where(x => x.AndOnStationId == StationId).FirstOrDefault();
                var issuelevel = _andOnColorRepository.GetAllQueryable().Where(x => x.Id == IssueLevelId).FirstOrDefault();
                var issueLevelDescription = issuelevel.IssueLevelDescription;
                issueLevelDescription = isTurnOn == true ? issueLevelDescription.Replace("false", "true") : issueLevelDescription.Replace("true", "false");
                var json = JsonConvert.SerializeObject(issueLevelDescription);
                var httpContent = new StringContent(json, Encoding.UTF8, "application/json");
                using (var client = new System.Net.WebClient())
                {
                    byte[] myData = System.Text.Encoding.UTF8.GetBytes(issueLevelDescription);
                    var response = client.UploadData("http://" + andOnStationbulbData.IP + "/api/" + andOnStationbulbData.UserName + "/lights/" + andOnStationbulbData.BulbId.ToString() + "/state", "PUT", myData);
                }
                return true;
            }
            catch(Exception ex)
            {
                return false;
            }
              
        }
        //Also sync last issuelevel bulb
        private bool TurnOffOnAllBulb(bool isTurnOn)
        {
            try
            {
                var andOnStationbulbData = _andOnStationbulbRepository.TableAsNoTracking;
                foreach (var stationData in andOnStationbulbData)
                {
                    var currentIssueLevel = _andOnStationStatusRepository.GetAllQueryable().Where(x => x.AndOnStationId == stationData.AndOnStationId).FirstOrDefault().AndOnIssueLevelId;
                    var issuelevel = _andOnColorRepository.GetAllQueryable().Where(x => x.Id == currentIssueLevel).FirstOrDefault();
                    var issueLevelDescription = issuelevel.IssueLevelDescription;
                    issueLevelDescription = isTurnOn == true ? issueLevelDescription.Replace("false", "true") : issueLevelDescription.Replace("true", "false");
                    var json = JsonConvert.SerializeObject(issueLevelDescription);
                    var httpContent = new StringContent(json, Encoding.UTF8, "application/json");
                    using (var client = new System.Net.WebClient())
                    {
                        byte[] myData = System.Text.Encoding.UTF8.GetBytes(issueLevelDescription);
                        var response = client.UploadData("http://" + stationData.IP + "/api/" + stationData.UserName + "/lights/" + stationData.BulbId.ToString() + "/state", "PUT", myData);
                    }
                }
                return true;
            }
            catch(Exception ex)
            {
                return false;
            }

        }

        private bool CurrentStateOfAllBulb(string IP, string UserName)
        {
            try
            {
                
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }
        
    }
}
