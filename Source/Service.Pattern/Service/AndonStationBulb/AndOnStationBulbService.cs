using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;
using Repository.Pattern.Infrastructure.Core;
using ManufacturingInformationSystem.Entities.DTOModel;
using System.Data.Entity.Infrastructure;

namespace Service.Pattern.Service.AndonStationBulb
{
    public class AndOnStationBulbService : IAndOnStationBulbService
    {
        #region Initialization
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IAndOnStationBulbRepository _andOnStationbulbRepository;
        private readonly IAndOnStationRepository _andOnStationRepository;
        private readonly IAndOnStationStatusRepository _andOnStationStatusRepository;
        private readonly IAndOnEventRepository _andOnEventRepository;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IAndOnIssueLevelRepository _andOnColorRepository;
        private readonly ICommonService _commonService;
        #endregion
        #region AndOnStationBulb
        public AndOnStationBulbService(IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IAndOnStationRepository andOnStationRepository,
            IAndOnStationStatusRepository andOnStationStatusRepository,
            IAndOnStationBulbRepository andOnStationBulbRepository,
            IAndOnEventRepository andOnEventRepository,
            IAndOnIssueLevelRepository andOnColorRepository,
            ICommonService commonService
            )
        {
            this._andOnStationbulbRepository = andOnStationBulbRepository;
            this._authenticationHelper = authenticationHelper;
            _andOnStationRepository = andOnStationRepository;
            this._andOnStationStatusRepository = andOnStationStatusRepository;
            this._andOnEventRepository = andOnEventRepository;
            this._unitOfWork = unitOfWork;
            this._andOnColorRepository = andOnColorRepository;
            this._commonService = commonService;
        }
        #endregion
        public IQueryable<AndOnStation> GetAllAndOnStationId()
        {
            return _andOnStationRepository.TableAsNoTracking;
        }
        public IQueryable<AndOnStationBulbDTO> GetAll()
        {
            try
            {
                var data = _andOnStationbulbRepository.TableAsNoTracking.Select(q => new AndOnStationBulbDTO()
                {
                    Id = q.Id,
                    AndOnStationId = q.AndOnStationId,
                    AndOnStationName = q.AndOnStation.Code,
                    UserName = q.UserName,
                    IP = q.IP,
                    BulbId = q.BulbId,
                    CreatedById = q.CreatedById,
                    CreatedDate = q.CreatedDate,
                    ModifiedById = q.ModifiedById,
                    ModifiedDate = q.ModifiedDate
                });


                return data;
            }
            catch(Exception ex)
            {
                return null;
            }
        }

        public IList<AndOnStationBulbStatusDTO> GetBulbLatestStatus()
        {

            //var LatestStation = _andOnStationStatusRepository.GetAllQueryable().GroupBy(L => new { AndOnStationId = L.AndOnStationId }).Select(g => new
            //{
            //    AndOnStationId = g.Key.AndOnStationId,
            //    LatestIssuedDate = g.Max(s => s.IssueStartTime)
            //}).ToList();

            var LatestStation = _andOnEventRepository.GetAllQueryable().Where(s=>s.IsResolved!=true).GroupBy(L => new { AndOnStationId = L.AndOnStationId }).Select(g => new
            {
                AndOnStationId = g.Key.AndOnStationId,
                LatestIssuedDate = g.Max(s => s.IssueStartTime)
            }).ToList();

            var LatestIssueLevel = LatestStation.GroupJoin(_andOnEventRepository.GetAllQueryable(), a => a.LatestIssuedDate, b => b.IssueStartTime, (a, b) => new
            {
                LatestIssuedDate = a.LatestIssuedDate,
                AndOnStationsId = a.AndOnStationId,
                AndOnStationName = b.Select(s => s.AndOnStation.Name).FirstOrDefault(),
                AndOnIssueLevelId = b.Select(s => s.AndOnIssueLevelId).FirstOrDefault(),
                AndOnIssueLevelColor = b.Select(s => s.AndOnIssueLevel.Color).FirstOrDefault()
                //AndOnCategoryName = b.Select(s=>s.AndOnCategory.Name).FirstOrDefault(),
                //AndOnCategoryId = b.Select(s=>s.AndOnCategoryId).FirstOrDefault()
            }).ToList();
            var Stationbulb = _andOnStationbulbRepository.GetAllQueryable().ToList();
            var LatestStatusOfStationBulb = Stationbulb.GroupJoin(LatestIssueLevel, a => a.AndOnStationId, b => b.AndOnStationsId, (a, b) => new AndOnStationBulbStatusDTO()
            {
                Id = a.Id,
                AndOnStationId = a.AndOnStationId,
                AndOnStationName = a.AndOnStation.Code,
                UserName = a.UserName,
                IP = a.IP,
                BulbId = a.BulbId,
                CreatedById = a.CreatedById,
                CreatedDate = a.CreatedDate,
                ModifiedById = a.ModifiedById,
                ModifiedDate = a.ModifiedDate,
                IssueStartTime = b.Select(s => s.LatestIssuedDate).FirstOrDefault(),

                AndOnIssueLevelId = b.Select(s => s.AndOnIssueLevelId).FirstOrDefault(),
                AndOnIssueLevel = b.Select(s => s.AndOnIssueLevelColor).FirstOrDefault()
                //AndOnCategoryName = b.Select(s=>s.AndOnCategoryName).FirstOrDefault(),
                //AndOnCategoryId = b.Select(s=>s.AndOnCategoryId).FirstOrDefault()
            }).ToList();
            return LatestStatusOfStationBulb;
        }

        public ValidationDTO CreateAndOnStationBulb(AndOnStationBulb entity)
        {
            var result = new ValidationDTO();
            try
            {
                var stationBulbData = GetAll();
                int stationRowCount = stationBulbData.Where(x => x.AndOnStationId == entity.AndOnStationId).Count();
                if (stationRowCount > 0)
                {
                    result.Output = false;
                    result.Message = "This station data is already exist";
                    return result;
                }
                result = ValidateAndOnStationBulb(entity);
                if (result.Output)
                {
                    var loggedInUser = _authenticationHelper.LoggedInUserID;
                    entity.Id = Guid.NewGuid();
                    entity.CreatedById = loggedInUser;
                    entity.CreatedDate = DateTime.Now;

                    _andOnStationbulbRepository.Insert(entity);

                    result.Output = _unitOfWork.Commit();
                    result.Message = "Station bulb Successfully Created";
                    var andOnStationbulbData = _andOnStationbulbRepository.TableAsNoTracking.Where(x => x.AndOnStationId == entity.AndOnStationId).FirstOrDefault();
                    var currentIssueLevel = _andOnStationStatusRepository.GetAllQueryable().Where(x => x.AndOnStationId == entity.AndOnStationId).FirstOrDefault();
                    if (currentIssueLevel != null)
                    {
                        var issuelevel = _andOnColorRepository.GetAllQueryable().Where(x => x.Id == currentIssueLevel.AndOnIssueLevelId).FirstOrDefault();
                        var isStartShift = _commonService.IsStartShift();
                        var staticData = new StaticAndOnBulbDTO()
                        {
                            IP = andOnStationbulbData.IP,
                            UserName = andOnStationbulbData.UserName,
                            BulbId = andOnStationbulbData.BulbId,
                            sat = issuelevel.Saturation,
                            bri = issuelevel.Brightness,
                            hue = issuelevel.Hue,
                            Color = issuelevel.Color,
                            on = isStartShift,
                            StationId = entity.AndOnStationId,
                            IssueLevelId = currentIssueLevel.AndOnIssueLevelId
                        };
                        StaticAndOnBulbList.Edit(staticData);
                    }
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

        public ValidationDTO UpdateAndOnStationBulb(AndOnStationBulb entity)
        {
            var result = new ValidationDTO();
            try
            {
                var stationBulbData = GetAll();
                int stationRowCount = stationBulbData.Where(x => x.AndOnStationId == entity.AndOnStationId && x.Id != entity.Id).Count();
                result = ValidateAndOnStationBulb(entity);
                if (stationRowCount > 0)
                {
                    result.Output = false;
                    result.Message = "This station data is already exist";
                    return result;
                }
                if (result.Output)
                {
                    var loggedInUser = _authenticationHelper.LoggedInUserID;
                    entity.ModifiedDate = DateTime.Now;
                    entity.ModifiedById = loggedInUser;
                    _andOnStationbulbRepository.Update(entity);

                    result.Output = _unitOfWork.Commit();
                    result.Message = "Station bulb Successfully Updated";
                    var andOnStationbulbData = _andOnStationbulbRepository.TableAsNoTracking.Where(x => x.AndOnStationId == entity.AndOnStationId).FirstOrDefault();
                    var currentIssueLevel = _andOnStationStatusRepository.TableAsNoTracking.Where(x => x.AndOnStationId == entity.AndOnStationId).FirstOrDefault();
                   

                    if (currentIssueLevel != null)
                    {
                        var issuelevel = _andOnColorRepository.TableAsNoTracking.Where(x => x.Id == currentIssueLevel.AndOnIssueLevelId);
                        var issueLevelFirst = issuelevel.FirstOrDefault();
                        if(issueLevelFirst!=null)
                        {
                            var isStartShift = _commonService.IsStartShift();
                            var staticData = new StaticAndOnBulbDTO()
                            {
                                IP = andOnStationbulbData.IP,
                                UserName = andOnStationbulbData.UserName,
                                BulbId = andOnStationbulbData.BulbId,
                                sat = issueLevelFirst.Saturation,
                                bri = issueLevelFirst.Brightness,
                                hue = issueLevelFirst.Hue,
                                Color = issueLevelFirst.Color,
                                on = isStartShift,
                                StationId = entity.AndOnStationId,
                                IssueLevelId = issueLevelFirst.Id
                            };
                            StaticAndOnBulbList.Edit(staticData);
                        }
                    }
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

        private ValidationDTO ValidateAndOnStationBulb(AndOnStationBulb entity)
        {
            var res = new ValidationDTO();
            if (string.IsNullOrEmpty(entity.IP))
            {
                res.Output = false;
                res.Message = "Ip field is required";
                return res;
            }

            if (string.IsNullOrEmpty(entity.BulbId.ToString()))
            {
                res.Output = false;
                res.Message = "Bulb Id field is required";
                return res;
            }
            if (entity.AndOnStationId == Guid.Empty)
            {
                res.Output = false;
                res.Message = "Station field is required";
                return res;
            }
            if (string.IsNullOrEmpty(entity.UserName))
            {
                res.Output = false;
                res.Message = "User Name field is required";
                return res;
            }
            res.Output = true;
            return res;
        }


        public ValidationDTO DeleteAndOnStationBulb(Guid id)
        {
            var ok = new ValidationDTO();
            try
            {
                _andOnStationbulbRepository.Delete(id);
                ok.Output = _unitOfWork.Commit();
                StaticAndOnBulbList.RemoveById(id);
                return ok;
            }
            catch (DbUpdateException ex)
            {
                ok.Output = false;
                ok.Message = "Cannot delete this station because of dependencies.";
                return ok;
            }
            catch (Exception ex)
            {
                ok.Output = false;
                ok.Message = ex.Message;
                return ok;
            }
        }


        public AndOnStationBulb GetById(Guid id)
        {
            return _andOnStationbulbRepository.Find(id);
        }
    }
}
