using ManufacturingInformationSystem.Entities.DTOModel;
using Repository.Pattern.Infrastructure.Core;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service
{
    public class TaktTimeService : ITaktTimeService
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly ITaktTimeRepository _taktTimeRepository;
        private readonly IAndOnLocationRepository _andonLocationRepository;

        public TaktTimeService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            ITaktTimeRepository taktTimeRepository,
            IAndOnLocationRepository andonLocationRepository
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            _taktTimeRepository = taktTimeRepository;
            _andonLocationRepository = andonLocationRepository;
        }
        public IQueryable<ManufacturingInformationSystem.Entities.Model.TaktTime> GetAllTaktTime()
        {
            return _taktTimeRepository.TableAsNoTracking;
        }
        public ValidationDTO Create(TaktTimeCreateDTO entity, bool continueWithAnotherOperation = false)
        {
            var result = new ValidationDTO();

            try
            {
                var validateData = new TaktTimeEditDTO
                {
                    HVLineTarget = entity.HVLineTarget,
                    LVLineTarget = entity.LVLineTarget,
                    Month = (int)entity.Month,
                    Year = entity.Year,
                    HVRate = entity.HVRate,
                    LVRate = entity.LVRate,
                    HVLineStopGoal = entity.HVLineStopGoal,
                    LVLineStopGoal = entity.LVLineStopGoal,
                    ShiftDuration = entity.ShiftDuration,
                    ProductionDays = entity.ProductionDays
                };
                result = ValidateTaktTime(validateData);
                ManufacturingInformationSystem.Entities.Model.TaktTime taktTimeHV = new ManufacturingInformationSystem.Entities.Model.TaktTime();
                ManufacturingInformationSystem.Entities.Model.TaktTime taktTimeLV = new ManufacturingInformationSystem.Entities.Model.TaktTime();

                if (result.Output)
                {
                    var loggedInUser = _authenticationHelper.LoggedInUserID;
                    var andonLocation = _andonLocationRepository.TableAsNoTracking;
                    //For HV Line 
                    taktTimeHV.Id = Guid.NewGuid();
                    taktTimeHV.CreatedBy = loggedInUser;
                    taktTimeHV.CreatedDate = DateTime.Now;
                    taktTimeHV.ModifiedDate = DateTime.Now;
                    taktTimeHV.ModifiedBy = loggedInUser;
                    taktTimeHV.TaktTimeDate = new DateTime(entity.Year, (int)entity.Month, 1);
                    taktTimeHV.Target = entity.HVLineTarget;
                    taktTimeHV.Rate = entity.HVRate;
                    taktTimeHV.LineStopGoal = entity.HVLineStopGoal;
                    taktTimeHV.ShiftDuration = entity.ShiftDuration;
                    taktTimeHV.ProductionDays = entity.ProductionDays;
                    taktTimeHV.AndonLocationId = andonLocation.Where(x => x.Name.ToLower() == "hv").FirstOrDefault().Id;

                    _taktTimeRepository.Insert(taktTimeHV);

                    //For LV Line 
                    taktTimeLV.Id = Guid.NewGuid();
                    taktTimeLV.CreatedBy = loggedInUser;
                    taktTimeLV.CreatedDate = DateTime.Now;
                    taktTimeLV.ModifiedDate = DateTime.Now;
                    taktTimeLV.ModifiedBy = loggedInUser;
                    taktTimeLV.TaktTimeDate = new DateTime(entity.Year, (int)entity.Month, 1);
                    taktTimeLV.Target = entity.LVLineTarget;
                    taktTimeLV.Rate = entity.LVRate;
                    taktTimeLV.LineStopGoal = entity.LVLineStopGoal;
                    taktTimeLV.ShiftDuration = entity.ShiftDuration;
                    taktTimeLV.ProductionDays = entity.ProductionDays;
                    taktTimeLV.AndonLocationId = andonLocation.Where(x => x.Name.ToLower() == "lv").FirstOrDefault().Id;

                    _taktTimeRepository.Insert(taktTimeLV);

                    if (!continueWithAnotherOperation)
                    {
                        this._unitOfWork.Commit();
                    }

                    result.Output = true;
                    result.AdditionalMessage = "Create Mode";
                    result.Message = "Line Operation Control Successfully Created.";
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
        private ValidationDTO ValidateTaktTime(TaktTimeEditDTO entity)
        {
            var res = new ValidationDTO();
            if (entity.ShiftDuration == 0)
            {
                res.Output = false;
                res.Message = "Shift Duration field is required";
                return res;
            }
            else if (entity.Year == 0)
            {
                res.Output = false;
                res.Message = "Year field is required";
                return res;
            }
            else if (entity.Month == 0)
            {
                res.Output = false;
                res.Message = "Month field is required";
                return res;
            }
            else if (entity.HVLineTarget == 0)
            {
                res.Output = false;
                res.Message = "HV Line Target field is required";
                return res;
            }
            else if (entity.LVLineTarget == 0)
            {
                res.Output = false;
                res.Message = "LV Line Target field is required";
                return res;
            }
            else if (entity.HVRate == 0)
            {
                res.Output = false;
                res.Message = "HV Line Rate field is required";
                return res;
            }
            else if (entity.LVRate == 0)
            {
                res.Output = false;
                res.Message = "LV Line Rate field is required";
                return res;
            }
            else if (entity.HVLineStopGoal == 0)
            {
                res.Output = false;
                res.Message = "HV Line Stop Goal field is required";
                return res;
            }
            else if (entity.LVLineStopGoal == 0)
            {
                res.Output = false;
                res.Message = "LV Line Stop Goal field is required";
                return res;
            }

            //Check the duplicate condition..
            var taktTimeDate = new DateTime(entity.Year, (int)entity.Month, 1);
            var getData = _taktTimeRepository.TableAsNoTracking.Where(q => EntityFunctions.TruncateTime(q.TaktTimeDate) == EntityFunctions.TruncateTime(taktTimeDate)).ToList();
            if (getData.Any())
            {
                if (!getData.Exists(x => x.Id == entity.HVLineTaktTimeId) || !getData.Exists(x => x.Id == entity.LVLineTaktTimeId))
                {
                    res.Output = false;
                    res.Message = "Duplicate Line Operation Control";
                    return res;
                }
            }
           
            res.Output = true;
            return res;
        }
        public ManufacturingInformationSystem.Entities.Model.TaktTime GetById(Guid id)
        {
            return _taktTimeRepository.TableAsNoTracking.Where(x => x.Id == id).FirstOrDefault();
        }

        public ValidationDTO Edit(TaktTimeEditDTO entity)
        {
            var result = new ValidationDTO();

            try
            {
                if (entity.HVLineTaktTimeId == Guid.Empty)
                {
                    result.Output = false;
                    result.Message = "Invalid Request.";
                }
                if (entity.LVLineTaktTimeId == Guid.Empty)
                {
                    result.Output = false;
                    result.Message = "Invalid Request.";
                }

                var getData = _taktTimeRepository.GetAllQueryable();
                var taktTimeHV = getData.Where(x => x.Id == entity.HVLineTaktTimeId).FirstOrDefault();
                var taktTimeLV = getData.Where(x => x.Id == entity.LVLineTaktTimeId).FirstOrDefault();
                if (taktTimeHV == null || taktTimeLV == null)
                {
                    result.Output = false;
                    result.Message = "Invalid Request.";
                }
                result = ValidateTaktTime(entity);

                if (result.Output)
                {
                    var loggedInUser = _authenticationHelper.LoggedInUserID;
                    var andonLocation = _andonLocationRepository.TableAsNoTracking;
                    //For HV Line 
                    taktTimeHV.ModifiedDate = DateTime.Now;
                    taktTimeHV.ModifiedBy = loggedInUser;
                    taktTimeHV.TaktTimeDate = new DateTime(entity.Year, (int)entity.Month, 1);
                    taktTimeHV.Target = entity.HVLineTarget;
                    taktTimeHV.ShiftDuration = entity.ShiftDuration;
                    taktTimeHV.Rate = entity.HVRate;
                    taktTimeHV.LineStopGoal = entity.HVLineStopGoal;
                    taktTimeHV.ProductionDays = entity.ProductionDays;
                    _taktTimeRepository.Update(taktTimeHV);

                    //For LV Line 
                    taktTimeLV.ModifiedDate = DateTime.Now;
                    taktTimeLV.ModifiedBy = loggedInUser;
                    taktTimeLV.TaktTimeDate = new DateTime(entity.Year, (int)entity.Month, 1);
                    taktTimeLV.Target = entity.LVLineTarget;
                    taktTimeLV.ShiftDuration = entity.ShiftDuration;
                    taktTimeLV.Rate = entity.LVRate;
                    taktTimeLV.LineStopGoal = entity.LVLineStopGoal;
                    taktTimeLV.ProductionDays = entity.ProductionDays;
                    _taktTimeRepository.Update(taktTimeLV);

                    this._unitOfWork.Commit();
                    result.Output = true;
                    result.AdditionalMessage = "Edit Mode";
                    result.Message = "Line Operation Control Successfully Updated.";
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

        public ValidationDTO Delete(Guid hvTaktTimeid, Guid lvTaktTimeid)
        {
            var ok = new ValidationDTO();
            try
            {
                var hvTaktTime = this._taktTimeRepository.Find(hvTaktTimeid);
                var lvTaktTime = this._taktTimeRepository.Find(lvTaktTimeid);

                if (hvTaktTime != null)
                {
                    this._taktTimeRepository.Delete(hvTaktTimeid);
                }
                if (lvTaktTime != null)
                {
                    this._taktTimeRepository.Delete(lvTaktTimeid);
                }
                ok.Output = _unitOfWork.Commit();
                ok.Message = "Line Operation Control deleted successfully.";
                return ok;
            }
            catch (DbUpdateException ex)
            {
                ok.Output = false;
                ok.Message = "Cannot delete this Line Operation Control because of dependencies.";
                return ok;
            }
            catch (Exception ex)
            {
                ok.Output = false;
                ok.Message = ex.Message;
                return ok;
            }
        }

    }
}
