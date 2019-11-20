using System;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Linq;
using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Pattern.Infrastructure.Core;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;

namespace Service.Pattern.Service.LineStopGoals
{
    public class LineStopGoalService : ILineStopGoalService
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly ILineStopGoalRepository _lineStopGoalRepository;
        private readonly IAndOnLocationRepository _andonLocationRepository;

        public LineStopGoalService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            ILineStopGoalRepository lineStopGoalRepository,
            IAndOnLocationRepository andonLocationRepository
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            _lineStopGoalRepository = lineStopGoalRepository;
            _andonLocationRepository = andonLocationRepository;
        }
        public ValidationDTO Create(LineStopGoalCreateDTO entity, bool continueWithAnotherOperation = false)
        {
            var result = new ValidationDTO();

            try
            {
                var validateData = new LineStopGoalEditDTO
                {
                    HVLineTarget = entity.HVLineTarget,
                    LVLineTarget = entity.LVLineTarget,
                    TaktTimeDate = entity.TaktTimeDate.ToString("MM/dd/yyyy")
                };
                result = ValidateLineStopGoal(validateData);
                LineStopGoal lineStopGoalHV = new LineStopGoal();
                LineStopGoal lineStopGoalLV = new LineStopGoal();

                if (result.Output)
                {
                    var loggedInUser = _authenticationHelper.LoggedInUserID;
                    var andonLocation = _andonLocationRepository.TableAsNoTracking;
                    //For HV Line 
                    lineStopGoalHV.Id = Guid.NewGuid();
                    lineStopGoalHV.CreatedBy = loggedInUser;
                    lineStopGoalHV.CreatedDate = DateTime.Now;
                    lineStopGoalHV.ModifiedDate = DateTime.Now;
                    lineStopGoalHV.ModifiedBy = loggedInUser;
                    lineStopGoalHV.TaktTimeDate = entity.TaktTimeDate;
                    lineStopGoalHV.Target = entity.HVLineTarget;
                    lineStopGoalHV.AndonLocationId = andonLocation.Where(x => x.Name.ToLower() == "hv").FirstOrDefault().Id;

                    _lineStopGoalRepository.Insert(lineStopGoalHV);

                    //For LV Line 
                    lineStopGoalLV.Id = Guid.NewGuid();
                    lineStopGoalLV.CreatedBy = loggedInUser;
                    lineStopGoalLV.CreatedDate = DateTime.Now;
                    lineStopGoalLV.ModifiedDate = DateTime.Now;
                    lineStopGoalLV.ModifiedBy = loggedInUser;
                    lineStopGoalLV.TaktTimeDate = entity.TaktTimeDate;
                    lineStopGoalLV.Target = entity.LVLineTarget;
                    lineStopGoalLV.AndonLocationId = andonLocation.Where(x => x.Name.ToLower() == "lv").FirstOrDefault().Id;

                    _lineStopGoalRepository.Insert(lineStopGoalLV);

                    //result.Output = _unitOfWork.Commit();

                    if (!continueWithAnotherOperation)
                    {
                        this._unitOfWork.Commit();
                    }

                    result.Output = true;
                    result.AdditionalMessage = "Create Mode";
                    result.Message = "Line Stop Goal Successfully Created.";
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

        public ValidationDTO Delete(Guid hvLineStopGoalId, Guid lvLineStopGoalId)
        {
            var ok = new ValidationDTO();
            try
            {
                var hvLineStopGoal = this._lineStopGoalRepository.Find(hvLineStopGoalId);
                var lvLineStopGoal = this._lineStopGoalRepository.Find(lvLineStopGoalId);

                if (hvLineStopGoal != null)
                {
                    this._lineStopGoalRepository.Delete(hvLineStopGoalId);
                }
                if (lvLineStopGoal != null)
                {
                    this._lineStopGoalRepository.Delete(lvLineStopGoalId);
                }
                ok.Output = _unitOfWork.Commit();
                ok.Message = "Line Stop Goal deleted successfully.";
                return ok;
            }
            catch (DbUpdateException ex)
            {
                ok.Output = false;
                ok.Message = "Cannot delete this Line Stop Goal because of dependencies.";
                return ok;
            }
            catch (Exception ex)
            {
                ok.Output = false;
                ok.Message = ex.Message;
                return ok;
            }
        }

        public ValidationDTO Edit(LineStopGoalEditDTO entity)
        {
            var result = new ValidationDTO();

            try
            {
                if (entity.HVLineStopGoalId == Guid.Empty)
                {
                    result.Output = false;
                    result.Message = "Invalid Request.";
                }
                if (entity.LVLineStopGoalId == Guid.Empty)
                {
                    result.Output = false;
                    result.Message = "Invalid Request.";
                }

                var getData = _lineStopGoalRepository.GetAllQueryable();
                var lineStopGoalHV = getData.Where(x => x.Id == entity.HVLineStopGoalId).FirstOrDefault();
                var lineStopGoalLV = getData.Where(x => x.Id == entity.LVLineStopGoalId).FirstOrDefault();
                if (lineStopGoalHV == null || lineStopGoalLV == null)
                {
                    result.Output = false;
                    result.Message = "Invalid Request.";
                }
                result = ValidateLineStopGoal(entity);

                if (result.Output)
                {
                    var loggedInUser = _authenticationHelper.LoggedInUserID;
                    var andonLocation = _andonLocationRepository.TableAsNoTracking;
                    //For HV Line 
                    lineStopGoalHV.ModifiedDate = DateTime.Now;
                    lineStopGoalHV.ModifiedBy = loggedInUser;
                    lineStopGoalHV.TaktTimeDate = Convert.ToDateTime(entity.TaktTimeDate);
                    lineStopGoalHV.Target = entity.HVLineTarget;

                    _lineStopGoalRepository.Update(lineStopGoalHV);

                    //For LV Line 
                    lineStopGoalLV.ModifiedDate = DateTime.Now;
                    lineStopGoalLV.ModifiedBy = loggedInUser;
                    lineStopGoalLV.TaktTimeDate = Convert.ToDateTime(entity.TaktTimeDate);
                    lineStopGoalLV.Target = entity.LVLineTarget;

                    _lineStopGoalRepository.Update(lineStopGoalLV);

                    this._unitOfWork.Commit();
                    result.Output = true;
                    result.AdditionalMessage = "Edit Mode";
                    result.Message = "Line Stop Goal Successfully Updated.";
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

        public IQueryable<LineStopGoal> GetAllLineStopGoal()
        {
            return _lineStopGoalRepository.TableAsNoTracking;
        }

        public LineStopGoal GetById(Guid id)
        {
            return _lineStopGoalRepository.TableAsNoTracking.Where(x => x.Id == id).FirstOrDefault();
        }

        private ValidationDTO ValidateLineStopGoal(LineStopGoalEditDTO entity)
        {
            var res = new ValidationDTO();
            if (entity.TaktTimeDate == null)
            {
                res.Output = false;
                res.Message = "Date field is required";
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
            var date = Convert.ToDateTime(entity.TaktTimeDate);
            //Check the duplicate condition..
            var getData = _lineStopGoalRepository.TableAsNoTracking.Where(q => EntityFunctions.TruncateTime(q.TaktTimeDate) == EntityFunctions.TruncateTime(date)).ToList();
            if (getData.Any())
            {
                if (!getData.Exists(x => x.Id == entity.HVLineStopGoalId) || !getData.Exists(x => x.Id == entity.LVLineStopGoalId))
                {
                    res.Output = false;
                    res.Message = "Duplicate Line Stop Goal";
                    return res;
                }
            }
            res.Output = true;
            return res;
        }

    }
}
