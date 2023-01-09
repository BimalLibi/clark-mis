using ManufacturingInformationSystem.Entities.Constants;
using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.Helper;
using Newtonsoft.Json;
using Repository.Identity;
using Repository.Pattern.Infrastructure.Core;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;
using Service.Pattern.Service;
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
        private readonly IAndOnEventStoppageRepository _andOnEventStoppageRepository;
        private readonly IAndOnBulbService _andOnBulbService;
        private readonly IQualityCheckResultRepository _qualityResultCheckRepository;
        private readonly IAndonIssueResponseTypeRepository _andonIssueResponseTypeRepository;
        private readonly IAndonEventResponseRepository _andonEventResponseRepository;
        private readonly IAndonEventResponseFlashRepository _andonEventResponseFlashRepository;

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
            IAndOnEventStoppageRepository andOnEventStoppageRepository,
            IAndOnBulbService andOnBulbService,
            IQualityCheckResultRepository qualityResultCheckRepository,
            IAndonIssueResponseTypeRepository andonIssueResponseTypeRepository,
            IAndonEventResponseRepository andonEventResponseRepository,
            IAndonEventResponseFlashRepository andonEventResponseFlashRepository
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
            this._andOnEventStoppageRepository = andOnEventStoppageRepository;
            this._andOnBulbService = andOnBulbService;
            this._qualityResultCheckRepository = qualityResultCheckRepository;
            this._andonIssueResponseTypeRepository = andonIssueResponseTypeRepository;
            this._andonEventResponseRepository = andonEventResponseRepository;
            this._andonEventResponseFlashRepository = andonEventResponseFlashRepository;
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

        public IQueryable<QualityCheckResult> GetQualityCheckResults()
        {
            return this._qualityResultCheckRepository.TableAsNoTracking;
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

        public DateTime AddDaysToGetEndWorkingDate(int days, DateTime _date)
        {
            var holidayDateList = GetHolidayList();

            for (int i = 0; i < days; i++)
            {
                _date = _date.AddDays(1);
                if (holidayDateList.Contains(_date.ToString("MM/dd/yyyy")))
                    _date = _date.AddDays(1);
                if ((int)_date.DayOfWeek == 6)
                    _date = _date.AddDays(1);
                if ((int)_date.DayOfWeek == 0)
                    _date = _date.AddDays(1);
            }
            return _date;
        }

        public ValidationDTO UpdateConfigOfflineNumberOfDays(string keySystemName, int day)
        {
            var result = new ValidationDTO();
            try
            {
                if (day > 0)
                {
                    var model = _applicationConfig.GetAllQueryable().Where(q => q.KeySystemName.ToLower() == keySystemName.ToLower()).FirstOrDefault();
                    model.KeyValue = day.ToString();

                    _applicationConfig.Update(model);

                    result.Output = _unitOfWork.Commit();
                    result.Message = "Offline Number of Days was successfully updated.";
                }
                else
                {
                    result.Output = false;
                    result.Message = "Offline Number of Days entered was not valid.";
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

        public ValidationDTO UpdateConfigSubScheduleDays(string keySystemName, int day)
        {
            var result = new ValidationDTO();
            try
            {
                if (day > 0)
                {
                    var model = _applicationConfig.GetAllQueryable().Where(q => q.KeySystemName.ToLower() == keySystemName.ToLower()).FirstOrDefault();
                    model.KeyValue = day.ToString();

                    _applicationConfig.Update(model);

                    result.Output = _unitOfWork.Commit();
                    result.Message = "Sub-Schedule Days was successfully updated.";
                }
                else
                {
                    result.Output = false;
                    result.Message = "Sub-Schedule Days entered was not valid.";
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
            if (!this.IsStartShift())
            {
                result.Output = false;
                result.Message = "The shift has ended. Please start the shift to raise an issue";
                return result;
            }

            var issueTime = DateTime.Now;

            var issuelevel = _andOnColorRepository.TableAsNoTracking.OrderBy(q => q.IssueLevelOrder).FirstOrDefault();
            var selectedIssueLevel = _andOnColorRepository.TableAsNoTracking.Where(q => q.Id == model.IssueLevelId).Select(q => q.IssueLevelName).FirstOrDefault();
            var selectedStation = _andOnStationRepository.TableAsNoTracking.Where(q => q.Id == model.AndOnStationId).Select(q => q.Code).FirstOrDefault();
            var andOnStationStatus = _andOnStationStatusRepository.GetAllQueryable().Where(q => q.AndOnStationId == model.AndOnStationId);
            var andOnEvent = _andOnEventRepository.GetAllQueryable().Where(q => q.AndOnStationId == model.AndOnStationId && EntityFunctions.TruncateTime(q.IssueStartTime) == EntityFunctions.TruncateTime(DateTime.Today) && (q.IsResolved == false || q.IsResolved == null)).FirstOrDefault();

            // if andonevent exists get previous data
            var previousCategoryId = new Guid?();
            if (andOnEvent != null)
            {
                previousCategoryId = andOnEvent.AndOnCategoryId;
            }

            // if no outstanding issue i.e. new issue raised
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

                // insert into AndonEventResponse;
                var andonEventResponse = new AndonEventResponse
                {
                    Id = Guid.NewGuid(),
                    AndonEventId = newEvent.Id,
                    ResponseAwaitingFromDateTime = DateTime.Now,
                    AndOnCategoryId = model.Category,
                    AndOnIssueLevelId = model.IssueLevelId
                };
                _andonEventResponseRepository.Insert(andonEventResponse);

                // check if andoneventresponseflash record is available for this station
                var andonEventResponseFlashRecords = _andonEventResponseFlashRepository.GetAllQueryable().Where(f => f.AndonStationId == model.AndOnStationId);

                // update into AndonEventResponseflash.
                if (andonEventResponseFlashRecords.Any())
                {
                    var andonEventResponseFlash = andonEventResponseFlashRecords.FirstOrDefault();
                    andonEventResponseFlash.ShouldFlash = true;
                    _andonEventResponseFlashRepository.Update(andonEventResponseFlash);
                }
                else
                {
                    var andonEventResponseFlash = new AndonEventResponseFlash
                    {
                        Id = Guid.NewGuid(),
                        AndonStationId = model.AndOnStationId,
                        ShouldFlash = true
                    };
                    _andonEventResponseFlashRepository.Insert(andonEventResponseFlash);
                }
            }
            // if issue exists
            else
            {
                if (andOnEvent.AndOnIssueLevelId == issuelevel.Id)
                {
                    result.Output = false;
                    result.Message = "The station is already green";
                    return result;
                }

                // if issue is being closed i.e. Green button is pressed.
                if (model.IssueLevelId == issuelevel.Id)
                {
                    if (model.Category == null || model.Category == Guid.Empty)
                    {
                        result.Output = false;
                        result.Message = "Please enter Category before closing this issue";
                        return result;
                    }

                    issueTime = andOnEvent.IssueStartTime;
                    andOnEvent.IssueEndTime = DateTime.Now;
                    andOnEvent.IsResolved = true;
                    andOnEvent.AndOnCategoryId = model.Category;
                    andOnEvent.Comments = model.Comment;
                    _andOnEventRepository.Update(andOnEvent);

                    // update into AndonEventResponse;
                    var problemResolvedAndonIssueResponseType = _andonIssueResponseTypeRepository.TableAsNoTracking.Where(t => t.Name == AndonIssueResponseTypeConstant.PROBLEM_RESOLVED).FirstOrDefault();
                    var andonEventResponses = _andonEventResponseRepository.GetAllQueryable().Where(r => r.AndonEventId == andOnEvent.Id && r.RespondedAtDateTime == null);
                    if (andonEventResponses.Any())
                    {
                        var andonEventResponse = andonEventResponses.FirstOrDefault();
                        andonEventResponse.AndOnCategoryId = model.Category;
                        andonEventResponse.AndOnIssueLevelId = model.IssueLevelId;
                        andonEventResponse.AndonIssueResponseTypeId = problemResolvedAndonIssueResponseType.Id;
                        andonEventResponse.RespondedAtDateTime = DateTime.Now;
                        _andonEventResponseRepository.Update(andonEventResponse);
                    }

                    // check if andoneventresponseflash record is available for this station
                    var andonEventResponseFlashRecords = _andonEventResponseFlashRepository.GetAllQueryable().Where(f => f.AndonStationId == model.AndOnStationId);

                    // update into AndonEventResponseflash.
                    if (andonEventResponseFlashRecords.Any())
                    {
                        var andonEventResponseFlash = andonEventResponseFlashRecords.FirstOrDefault();
                        andonEventResponseFlash.ShouldFlash = false;
                        _andonEventResponseFlashRepository.Update(andonEventResponseFlash);
                    }
                    else
                    {
                        var andonEventResponseFlash = new AndonEventResponseFlash
                        {
                            Id = Guid.NewGuid(),
                            AndonStationId = model.AndOnStationId,
                            ShouldFlash = false
                        };
                        _andonEventResponseFlashRepository.Insert(andonEventResponseFlash);
                    }
                }
                // if issue exists and Category / Issue Level is being changed.
                else
                {
                    andOnEvent.AndOnIssueLevelId = model.IssueLevelId;
                    andOnEvent.IssueEndTime = null;
                    andOnEvent.AndOnCategoryId = model.Category;
                    andOnEvent.ModifiedDate = DateTime.Now;
                    andOnEvent.Comments = model.Comment;
                    _andOnEventRepository.Update(andOnEvent);

                    issueTime = andOnEvent.IssueStartTime;

                    // if category has changed.
                    if (previousCategoryId != model.Category)
                    {
                        // update into AndonEventResponse.
                        var AndonIssueResponseType = _andonIssueResponseTypeRepository.TableAsNoTracking.ToList();
                        var categoryChangedAndonIssueResponseType = AndonIssueResponseType.Where(t => t.Name == AndonIssueResponseTypeConstant.CATEGORY_CHANGED).FirstOrDefault();
                        var andonEventResponse = _andonEventResponseRepository.GetAllQueryable().Where(r => r.AndonEventId == andOnEvent.Id && r.RespondedAtDateTime == null).FirstOrDefault();
                        if (andonEventResponse != null)
                        {
                            //andonEventResponse.AndOnCategoryId = model.Category;
                            //andonEventResponse.AndOnIssueLevelId = model.IssueLevelId;
                            andonEventResponse.AndonIssueResponseTypeId = categoryChangedAndonIssueResponseType.Id;
                            andonEventResponse.RespondedAtDateTime = DateTime.Now;
                            _andonEventResponseRepository.Update(andonEventResponse);
                        }

                        var newandonEventResponse = new AndonEventResponse
                        {
                            Id = Guid.NewGuid(),
                            AndonEventId = andOnEvent.Id,
                            AndOnCategoryId = model.Category,
                            AndOnIssueLevelId = model.IssueLevelId,
                            ResponseAwaitingFromDateTime = DateTime.Now
                        };
                        _andonEventResponseRepository.Insert(newandonEventResponse);

                        // check if andoneventresponseflash record is available for this station
                        var andonEventResponseFlash = _andonEventResponseFlashRepository.GetAllQueryable().Where(f => f.AndonStationId == model.AndOnStationId).FirstOrDefault();

                        // update into AndonEventResponseflash.
                        if (andonEventResponseFlash != null)
                        {
                            andonEventResponseFlash.ShouldFlash = true;
                            _andonEventResponseFlashRepository.Update(andonEventResponseFlash);
                        }
                        else
                        {
                            var newandonEventResponseFlash = new AndonEventResponseFlash
                            {
                                Id = Guid.NewGuid(),
                                AndonStationId = model.AndOnStationId,
                                ShouldFlash = true
                            };
                            _andonEventResponseFlashRepository.Insert(newandonEventResponseFlash);
                        }
                    }
                    else
                    {
                        // update into AndonEventResponse.
                        var AndonIssueResponseType = _andonIssueResponseTypeRepository.TableAsNoTracking.ToList();
                        var categoryChangedAndonIssueResponseType = AndonIssueResponseType.Where(t => t.Name == AndonIssueResponseTypeConstant.MANUAL_RESPONSE).FirstOrDefault();
                        var andonEventResponse = _andonEventResponseRepository.GetAllQueryable().Where(r => r.AndonEventId == andOnEvent.Id && r.RespondedAtDateTime == null).FirstOrDefault();
                        if (andonEventResponse != null)
                        {
                            //andonEventResponse.AndOnCategoryId = model.Category;
                            andonEventResponse.AndOnIssueLevelId = model.IssueLevelId;
                            andonEventResponse.AndonIssueResponseTypeId = categoryChangedAndonIssueResponseType.Id;
                            andonEventResponse.RespondedAtDateTime = DateTime.Now;
                            _andonEventResponseRepository.Update(andonEventResponse);
                        }

                        // check if andoneventresponseflash record is available for this station
                        var andonEventResponseFlash = _andonEventResponseFlashRepository.GetAllQueryable().Where(f => f.AndonStationId == model.AndOnStationId).FirstOrDefault();

                        // update into AndonEventResponseflash.
                        if (andonEventResponseFlash != null)
                        {
                            andonEventResponseFlash.ShouldFlash = false;
                            _andonEventResponseFlashRepository.Update(andonEventResponseFlash);
                        }
                        else
                        {
                            var newandonEventResponseFlash = new AndonEventResponseFlash
                            {
                                Id = Guid.NewGuid(),
                                AndonStationId = model.AndOnStationId,
                                ShouldFlash = false
                            };
                            _andonEventResponseFlashRepository.Insert(newandonEventResponseFlash);
                        }
                    }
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
                var switchOnOffBulb = Convert.ToBoolean(ConfigurationManager.AppSettings["SwitchOnOffBulb"]);
                if (switchOnOffBulb)
                {
                    bool triggerAndonBulb = _andOnBulbService.ExecuteAction(model.AndOnStationId, model.IssueLevelId, BulbAction.TurnOn);
                }

                var sendEmailAndSMS = Convert.ToBoolean(ConfigurationManager.AppSettings["SendEmailAndSMS"]);
                if (sendEmailAndSMS)
                {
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
                            category = _andOnCategoryRepository.TableAsNoTracking.Where(q => q.Id == model.Category).Select(q => q.Category).FirstOrDefault();
                            body += " Category: " + category;
                        }

                        if (!string.IsNullOrEmpty(model.Comment))
                        {
                            body += " <br />Comment: " + model.Comment;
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
                            var mailToList = ConfigurationManager.AppSettings["EmailRecipient"].ToString().Split(',');
                            foreach (var mailTo in mailToList)
                            {
                                var defaultUser = new UserNotificationMatrixDTO();
                                defaultUser.Email = mailTo;
                                userList.Add(defaultUser);
                            }

                            userList = userList.Concat(this.GetUserNotificationMatrix(model.IssueLevelId, model.Category, lineId)).ToList();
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

                        var smsMode = ConfigurationManager.AppSettings["smsmode"];
                        var isProductionMode = Int32.Parse(ConfigurationManager.AppSettings["IsProductionEnvironment"]);
                        var smsTestReceipient = ConfigurationManager.AppSettings["SmsTestReceipient"];
                        if (smsMode != "twilio")
                        {
                            Parallel.ForEach(users, item =>
                            {
                                this._sendEmailService.SendSMS(
                                    phoneNumber: item.phoneNumber,
                                    cellProvider: item.cellprovider,
                                    subject: subject,
                                    body: body);
                            });
                        }
                        else
                        {
                            if (isProductionMode != 1 && !string.IsNullOrEmpty(smsTestReceipient) && users.Any())
                            {
                                this._sendEmailService.SendSMSFromTwilio(
                                    phoneNumber: "+1" + users.First().phoneNumber,
                                    body: body, 
                                    sendRealSMSInNonProductionMode: true);
                            }
                            Parallel.ForEach(users, item =>
                            {
                                this._sendEmailService.SendSMSFromTwilio(
                                    phoneNumber: "+1" + item.phoneNumber,
                                    body: body);
                            });
                        }
                    }
                }
            }
            var getLocation = _andOnStationRepository.GetAllQueryable().Where(s => s.Id == model.AndOnStationId).FirstOrDefault();
            LocationMapDTO locationMap = _andOnService.GetAllAndOnStationDataByLocationId(getLocation.AndOnLocationId);
            var station = locationMap.Station.Where(s => s.AndOnStationId == model.AndOnStationId).FirstOrDefault();
            var flashData = _andonEventResponseFlashRepository.TableAsNoTracking.Where(f => f.AndonStationId == model.AndOnStationId).FirstOrDefault();
            srLocationMapDTO signalRValue = new srLocationMapDTO()
            {
                Color = station.Color + ((flashData == null) ? "" : flashData.ShouldFlash ? " flashit" : ""),
                LocationName = locationMap.LocationName,
                Duration = locationMap.Duration,
                FullCycleCount = locationMap.FullCycleCount,
                IssueCategory = station.IssueCategory,
                IssueLevel = "blink" + station.IssueLevel,
                IssueStartTime = Convert.ToString(issueTime),
                LocationId = locationMap.LocationId,
                ShowCategoryAndTimer = station.ShowCategoryAndTimer,
                StationId = station.AndOnStationId,
                LastIssueLevelRedDuration = locationMap.DurationForLastIssueLevelRed,
                LastIssueLevelRedFullCycleCount = locationMap.FullCycleCountForLastIssueLevelRed,
                ShouldFlashForPendingResponse = flashData == null ? false : flashData.ShouldFlash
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
            var eventShift = _MISShiftEventRepository.GetAllQueryable().Where(q => EntityFunctions.TruncateTime(q.Date) == EntityFunctions.TruncateTime(DateTime.Today)).FirstOrDefault();
            // if no shift start/end data for today
            if (eventShift == null)
            {
                // if shift is being started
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
                // if shift is being ended
                else
                {
                    var previousShift = _MISShiftEventRepository.GetAllQueryable().Where(q => EntityFunctions.TruncateTime(q.Date) < EntityFunctions.TruncateTime(DateTime.Now))
                        .OrderByDescending(q => q.Date)
                        .FirstOrDefault();
                    // previous shift exists before today
                    if (previousShift != null)
                    {
                        // previous shift before today had not ended then end it now
                        if (previousShift.EndDate == null)
                        {
                            previousShift.EndDate = DateTime.Now;
                            _MISShiftEventRepository.Update(previousShift);
                        }
                    }
                    // previous shift does not exist before today
                    else
                    {
                        //var startEventShift = new MISShiftEvent();
                        //startEventShift.Id = Guid.NewGuid();
                        //startEventShift.Date = DateTime.Now;
                        //startEventShift.StartDate = DateTime.Now;
                        //startEventShift.EndDate = DateTime.Now;
                        //startEventShift.CreatedDate = DateTime.Now;
                        //startEventShift.CreatedById = _userManagementService.GetAllUser().Where(q => q.UserName == "admin").Select(q => q.Id).FirstOrDefault();
                        //_MISShiftEventRepository.Insert(startEventShift);
                    }
                    isUpdated = true;
                    var stopAllExistingEvents = StopAllExistingEvents();
                    isUpdated = isUpdated || stopAllExistingEvents;
                }
            }
            // if shift start/end data for exists today
            else
            {
                // if shift is being started
                if (isStartShift)
                {
                    if (eventShift.EndDate != null)
                    {
                        isUpdated = true;
                        eventShift.EndDate = null;
                        eventShift.ModifiedDate = null;
                        _MISShiftEventRepository.Update(eventShift);
                        var startPendingEvents = StartTodaysClosedEvents();
                        isUpdated = isUpdated || startPendingEvents;
                    }
                }
                // if shift is being ended
                else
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
                }
            }

            if (isUpdated)
            {
                result.Output = _unitOfWork.Commit();
            }
            var endShiftTime = _andOnService.GetEndShiftTime();
            result.srEndShiftTime = endShiftTime;
            return result;
        }

        public bool StartTodaysClosedEvents()
        {
            var result = new ValidationDTO();
            result.Output = false;
            var todaysEvent = _andOnEventRepository.TableAsNoTracking.Where(q => EntityFunctions.TruncateTime(q.IssueStartTime) == EntityFunctions.TruncateTime(DateTime.Now)
                                    && q.IsResolvedOnSameDay == false).ToList();

            IEnumerable<AndOnEventStoppage> andOnEventStoppage = todaysEvent.Select(s => new AndOnEventStoppage()
            {
                Id = Guid.NewGuid(),
                AndonEventId = s.Id,
                IssueStartTime = s.IssueEndTime.Value,
                IssueEndTime = DateTime.Now,
                CreatedDate = DateTime.Now,
                CreatedById = s.CreatedById
            }).ToList();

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

                var pendingAndonEventResponse = _andonEventResponseRepository.GetAllQueryable().Where(r => r.AndonEventId == item.Id && r.RespondedAtDateTime == null).FirstOrDefault();
                if (pendingAndonEventResponse != null)
                {
                    var andonEventResponse = pendingAndonEventResponse;
                    andonEventResponse.AndonStoppageDuration = Convert.ToInt64((DateTime.Now - andonEventResponse.ResponseAwaitingFromDateTime).TotalMilliseconds);
                    _andonEventResponseRepository.Update(andonEventResponse);
                }
            }
            foreach (var item in andOnEventStoppage)
            {
                _andOnEventStoppageRepository.Insert(item);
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
                newEvent.Comments = item.Comments;
                newEvent.CreatedDate = DateTime.Now;
                newEvent.ModifiedDate = DateTime.Now;
                newEvent.ParentAndOnEventId = item.Id;
                _andOnEventRepository.Insert(newEvent);

                var stationStatus = _andOnStationStatusRepository.GetAllQueryable().Where(q => q.AndOnStationId == item.AndOnStationId).FirstOrDefault();
                stationStatus.AndOnIssueLevelId = newEvent.AndOnIssueLevelId;
                stationStatus.IssueStartTime = DateTime.Now;
                stationStatus.AndOnCategoryId = newEvent.AndOnCategoryId;
                _andOnStationStatusRepository.Update(stationStatus);

                var pendingAndonEventResponse = _andonEventResponseRepository.GetAllQueryable().Where(r => r.AndonEventId == item.Id && r.RespondedAtDateTime == null).FirstOrDefault();
                if (pendingAndonEventResponse != null)
                {
                    var andonEventResponse = pendingAndonEventResponse;
                    andonEventResponse.AndonStoppageDuration = Convert.ToInt64((DateTime.Now - andonEventResponse.ResponseAwaitingFromDateTime).TotalMilliseconds);
                    _andonEventResponseRepository.Update(andonEventResponse);
                }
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
            var todaysPendingEvent = _andOnEventRepository.GetAllQueryable().Where(q => EntityFunctions.TruncateTime(q.IssueStartTime) <= EntityFunctions.TruncateTime(DateTime.Now)
                                        && q.IssueEndTime == null).ToList();
            var prodCategory = _andOnCategoryRepository.TableAsNoTracking.Where(q => q.Name.ToLower() == "prod").Select(q => q.Id).FirstOrDefault();
            foreach (var item in todaysPendingEvent)
            {
                if (item.AndOnCategoryId == null)
                {
                    item.AndOnCategoryId = prodCategory;
                }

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

                var pendingAndonEventResponse = _andonEventResponseRepository.GetAllQueryable().Where(r => r.AndonEventId == item.Id && r.RespondedAtDateTime == null).FirstOrDefault();
                if (pendingAndonEventResponse != null)
                {
                    var andonEventResponse = pendingAndonEventResponse;
                    andonEventResponse.AndonIssueResponseTypeId = _andonIssueResponseTypeRepository.TableAsNoTracking.Where(t => t.Name == AndonIssueResponseTypeConstant.SHIFT_END).FirstOrDefault().Id;
                    andonEventResponse.RespondedAtDateTime = DateTime.Now;
                    _andonEventResponseRepository.Update(andonEventResponse);

                    var newandonEventResponse = new AndonEventResponse
                    {
                        Id = Guid.NewGuid(),
                        AndOnCategoryId = andonEventResponse.AndOnCategoryId,
                        AndOnIssueLevelId = andonEventResponse.AndOnIssueLevelId,
                        AndonEventId = andonEventResponse.AndonEventId,
                        ResponseAwaitingFromDateTime = DateTime.Now,
                    };
                    _andonEventResponseRepository.Insert(newandonEventResponse);
                }
            }
            if (todaysPendingEvent.Count() > 0)
            {
                result.Output = true;
            }
            return result.Output;
        }

        public bool IsStartShift()
        {
            var eventShift = _MISShiftEventRepository.TableAsNoTracking.Where(q => EntityFunctions.TruncateTime(q.Date) == EntityFunctions.TruncateTime(DateTime.Today)).FirstOrDefault();

            if (eventShift == null)
            {
                var previousDaysEvent = _MISShiftEventRepository.TableAsNoTracking.Where(q => EntityFunctions.TruncateTime(q.Date) < EntityFunctions.TruncateTime(DateTime.Today)).OrderByDescending(q => q.Date).FirstOrDefault();
                if (previousDaysEvent != null)
                {
                    if (previousDaysEvent.EndDate == null)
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
                    return false;
                }
            }
            else
            {
                if (eventShift.EndDate != null)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }

        public ValidationDTO StartShiftSchedular()
        {
            var data = new ValidationDTO();
            var today = DateTime.Now.ToString("MM/dd/yyyy");
            var holidayList = this.GetHolidayList();
            if (!holidayList.Contains(today))
            {
                data = StartEndShift(true);
                return data;
            }
            else
            {
                return data;
            }
        }

        public ValidationDTO EndShiftSchedular()
        {
            var data = StartEndShift(false);
            return data;
        }
        public ValidationDTO RespondAndOnIssue(Guid andOnStationId)
        {
            var result = new ValidationDTO();
            result.Output = true;
            //Todo:Respond 
            if (andOnStationId == Guid.Empty)
            {
                result.Output = false;
                result.Message = "Invalid Request";
                return result;
            }
            if (!this.IsStartShift())
            {
                result.Output = false;
                result.Message = "The shift has ended. Please start the shift to raise an issue";
                return result;
            }
            //var selectedStation = _andOnStationRepository.TableAsNoTracking.Where(q => q.Id == andOnStationId).FirstOrDefault();
            //check outstanding issue
            var andOnEvent = _andOnEventRepository.TableAsNoTracking.Where(q => q.AndOnStationId == andOnStationId && EntityFunctions.TruncateTime(q.IssueStartTime) == EntityFunctions.TruncateTime(DateTime.Today) && (q.IsResolved == false || q.IsResolved == null)).FirstOrDefault();
            if (andOnEvent == null)
            {
                result.Output = false;
                result.Message = "There is no outstanding event to respond.";
                return result;
            }
            var andonEventResponse = _andonEventResponseRepository.GetAllQueryable().Where(q => q.AndonEventId == andOnEvent.Id && EntityFunctions.TruncateTime(q.RespondedAtDateTime) == null).FirstOrDefault();
            var manualResponseType = _andonIssueResponseTypeRepository.TableAsNoTracking.Where(q => q.Name == AndonIssueResponseTypeConstant.MANUAL_RESPONSE).FirstOrDefault();
            if (andonEventResponse == null)
            {
                result.Output = false;
                result.Message = "There is no outstanding issue to respond.";
                return result;
            }
            else
            {
                andonEventResponse.RespondedAtDateTime = DateTime.Now;
                andonEventResponse.AndonIssueResponseTypeId = manualResponseType.Id;
                _andonEventResponseRepository.Update(andonEventResponse);
            }

            // check if andoneventresponseflash record is available for this station
            var andonEventResponseFlashData = _andonEventResponseFlashRepository.GetAllQueryable().Where(f => f.AndonStationId == andOnStationId).FirstOrDefault();
            // update into AndonEventResponseflash.
            if (andonEventResponseFlashData != null)
            {
                var andonEventResponseFlash = andonEventResponseFlashData;
                andonEventResponseFlash.ShouldFlash = false;
                _andonEventResponseFlashRepository.Update(andonEventResponseFlash);
            }
            else
            {
                var andonEventResponseFlash = new AndonEventResponseFlash
                {
                    Id = Guid.NewGuid(),
                    AndonStationId = andOnStationId,
                    ShouldFlash = false
                };
                _andonEventResponseFlashRepository.Insert(andonEventResponseFlash);
            }
            _unitOfWork.Commit();
            var getLocation = _andOnStationRepository.TableAsNoTracking.Where(s => s.Id == andOnStationId).FirstOrDefault();
            LocationMapDTO locationMap = _andOnService.GetAllAndOnStationDataByLocationId(getLocation.AndOnLocationId);
            var station = locationMap.Station.Where(s => s.AndOnStationId == andOnStationId).FirstOrDefault();

            result.srLocationDTO = new srLocationMapDTO
            {
                Color = station.Color,
                LocationName = locationMap.LocationName,
                Duration = locationMap.Duration,
                FullCycleCount = locationMap.FullCycleCount,
                IssueCategory = station.IssueCategory,
                IssueLevel = "blink" + station.IssueLevel,
                IssueStartTime = station.IssueStartTime.ToString(),
                LocationId = locationMap.LocationId,
                ShowCategoryAndTimer = station.ShowCategoryAndTimer,
                StationId = station.AndOnStationId,
                LastIssueLevelRedDuration = locationMap.DurationForLastIssueLevelRed,
                LastIssueLevelRedFullCycleCount = locationMap.FullCycleCountForLastIssueLevelRed,
                ShouldFlashForPendingResponse = false
            };
            result.Message = "Successfully Responded.";

            return result;
        }
    }
}
