using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Identity;
using Repository.Pattern.Infrastructure.Core;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity.Core.Objects;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;

namespace Service.Pattern
{
    public class CommonService : ICommonService
    {
        private readonly IApplicationUserRepository _applicationUserRepository;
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
             IAndOnEventRepository andOnEventRepository
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            this._ECRTypeRepository = ECRTypeRepository;
            this._applicationUserRepository = applicationUserRepository;
            this._truckModelRepository = truckModelRepository;
            this._userManagementService = userManagementService;
            this._prodOSRepo=prodOSRepo;
            this._jobCardRepo = jobCardRepo;
            this._reasonRepo = reasonRepo;
            this._applicationConfig = applicationConfig;
            this._andOnCategoryRepository = andOnCategoryRepository;
            this._andOnColorRepository = andOnColorRepository;
            this._andOnLocationRepository = andOnLocationRepository;
            this._cellProviderRepository = cellProviderRepository;
            this._andOnStationStatusRepository = andOnStationStatusRepository;
            this._andOnEventRepository = andOnEventRepository;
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
            return this._andOnColorRepository.TableAsNoTracking.OrderBy(q =>q.IssueLevelOrder);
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
            var issuelevel = _andOnColorRepository.GetAllQueryable().OrderBy(q => q.IssueLevelOrder).FirstOrDefault();
            var andOnStationStatus = _andOnStationStatusRepository.GetAllQueryable().Where(q => q.AndOnStationId == model.AndOnStationId);
            var andOnEvent = _andOnEventRepository.GetAllQueryable().Where(q => q.AndOnStationId == model.AndOnStationId && EntityFunctions.TruncateTime(q.IssueStartTime) == EntityFunctions.TruncateTime(DateTime.Now) && (q.IsResolved == false || q.IsResolved == null)).FirstOrDefault();
            if(andOnEvent == null)
            {
                var newEvent = new AndOnEvent();
                newEvent.Id = Guid.NewGuid();
                newEvent.IssueStartTime = DateTime.Now;
                newEvent.AndOnCategoryId = model.Category;
                newEvent.AndOnIssueLevelId = model.IssueLevelId;
                newEvent.AndOnStationId = model.AndOnStationId;
                newEvent.CreatedDate = DateTime.Now;
                newEvent.ModifiedDate = DateTime.Now;
                _andOnEventRepository.Insert(newEvent);
                //_unitOfWork.Commit();
            }
            else
            {
                if(andOnEvent.AndOnIssueLevelId == issuelevel.Id)
                {
                    result.Output = false;
                    result.Message = "The station is already green";
                    return result;
                }

                if(model.IssueLevelId == issuelevel.Id)
                {
                    if(model.Category == null || model.Category == Guid.Empty)
                    {
                        result.Output = false;
                        result.Message = "Please enter Category before closing the issue";
                        return result;
                    }

                    andOnEvent.IssueEndTime = DateTime.Now;
                    andOnEvent.IsResolved = true;
                    andOnEvent.AndOnCategoryId = model.Category;
                    _andOnEventRepository.Update(andOnEvent);

                }
                else
                {
                    andOnEvent.AndOnIssueLevelId = model.IssueLevelId;
                    andOnEvent.AndOnCategoryId = model.Category;
                    andOnEvent.ModifiedDate = DateTime.Now;
                    _andOnEventRepository.Update(andOnEvent);
                }
            }

            if(andOnStationStatus.Any())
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

            _unitOfWork.Commit();
            return result;
        }
    }
}
