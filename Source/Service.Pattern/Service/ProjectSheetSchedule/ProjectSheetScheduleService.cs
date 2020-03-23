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
using System.Data.Entity;
using Newtonsoft.Json;

namespace Service.Pattern.Service
{
    public class ProjectSheetScheduleService : IProjectSheetScheduleService
    {
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IProjectSheetScheduleRepository _projectSheetScheduleRepository;
        private readonly IProjectSheetStationScanLogRepository _projectSheetStationScanLogRepository;
        private readonly IProcessingStageRepository _processStageRepo;
        private readonly IProjectSheetService _projectSheetService;
        private readonly IProjectSheetRepository _projectSheetRepo;
        private readonly IProjectSheetStationScanLogRepository _projectSheetScanLogRepo;

        public ProjectSheetScheduleService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IProjectSheetScheduleRepository projectSheetScheduleRepository,
            IProjectSheetStationScanLogRepository projectSheetStationScanLogRepository,
            IProcessingStageRepository processStageRepo,
            IProjectSheetService projectSheetService,
            IProjectSheetRepository projectSheetRepo,
            IProjectSheetStationScanLogRepository projectSheetScanLogRepo
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            this._projectSheetScheduleRepository = projectSheetScheduleRepository;
            this._projectSheetStationScanLogRepository = projectSheetStationScanLogRepository;
            this._processStageRepo = processStageRepo;
            this._projectSheetService = projectSheetService;
            this._projectSheetRepo = projectSheetRepo;
            this._projectSheetScanLogRepo = projectSheetScanLogRepo;
        }

        #endregion

        #region ProjectSheetSchedule

        public ValidationDTO SaveProjectScheduleList(List<ProjectSheetSchedule> entity)
        {
            var result = new ValidationDTO();

            try
            {
                List<Guid> ids = new List<Guid>();
                //var processStageId = entity[0].ProcessingStageId.Value;
                foreach (var item in entity)
                {
                    var validate = ValidateProjectSchedule(item);
                    if (!validate.Output)
                    {
                        result.Output = false;
                        result.Message = validate.Message;
                        return result;
                    }

                    if (!this.ISProjectAlreadyScheduled(item.ProjectSheetId))
                    {
                        item.Id = Guid.NewGuid();
                        item.CreatedBy = _authenticationHelper.LoggedInUserID;
                        item.CreatedDate = DateTime.Now;
                        item.ModifiedBy = _authenticationHelper.LoggedInUserID;
                        item.ModifiedDate = DateTime.Now;
                        item.ScheduledDate = DateTime.Now;
                        item.IsDisplayed = item.IsDisplayed;


                        _projectSheetScheduleRepository.Insert(item);
                        ids.Add(item.ProjectSheetId);
                    }
                    else
                    {
                        var _itemToUpdate = _projectSheetScheduleRepository.GetAllQueryable().FirstOrDefault(x => x.ProjectSheetId == item.ProjectSheetId);
                        _itemToUpdate.IsDisplayed = item.IsDisplayed;
                        _itemToUpdate.ModifiedBy = _authenticationHelper.LoggedInUserID;
                        _itemToUpdate.ModifiedDate = DateTime.Now;
                        _itemToUpdate.ScheduledDate = DateTime.Now;


                        _projectSheetScheduleRepository.Update(_itemToUpdate);
                        ids.Add(item.ProjectSheetId);
                    }
                }
                result.Output = _unitOfWork.Commit();
                if (result.Output)
                {
                    var data = _projectSheetService.GetGoalsByIds(ids);//, processStageId);
                    result.Data = JsonConvert.SerializeObject(data);

                }
                result.Message = result.Output ? "Projects scheduled successfully." : "The query cannnot be processed because of error.";
                return result;
            }
            catch
            {
                result.Output = false;
                result.Message = "The query cannnot be processed because of error.";
                return result;
            }
        }

        public ValidationDTO SaveProjectSchedule(ProjectSheetSchedule entity, bool supressUnitOfWork = false)
        {
            var result = new ValidationDTO();
            var message = "";

            try
            {
                List<Guid> ids = new List<Guid>();
                //var processStageId = entity[0].ProcessingStageId.Value;

                var validate = ValidateProjectSchedule(entity);
                if (!validate.Output)
                {
                    result.Output = false;
                    result.Message = validate.Message;
                    return result;
                }

                if (!this.ISProjectAlreadyScheduled(entity.ProjectSheetId))
                {
                    entity.Id = Guid.NewGuid();
                    if (!supressUnitOfWork)
                    {
                        entity.CreatedBy = _authenticationHelper.LoggedInUserID;
                    }
                    entity.CreatedDate = DateTime.Now;
                    if (!supressUnitOfWork)
                    {
                        entity.ModifiedBy = _authenticationHelper.LoggedInUserID;
                    }
                    entity.ModifiedDate = DateTime.Now;
                    entity.ScheduledDate = DateTime.Now;
                    _projectSheetScheduleRepository.Insert(entity);
                    ids.Add(entity.ProjectSheetId);
                }
                else
                {
                    var _itemToUpdate = _projectSheetScheduleRepository.GetAllQueryable().FirstOrDefault(x => x.ProjectSheetId == entity.ProjectSheetId);
                    _itemToUpdate.IsDisplayed = entity.IsDisplayed;
                    if (!supressUnitOfWork)
                    {
                        _itemToUpdate.ModifiedBy = _authenticationHelper.LoggedInUserID;
                    }
                    _itemToUpdate.ModifiedDate = DateTime.Now;
                    _itemToUpdate.ScheduledDate = DateTime.Now;

                    _projectSheetScheduleRepository.Update(_itemToUpdate);
                    ids.Add(entity.ProjectSheetId);
                }

                if (supressUnitOfWork)
                {
                    return result;
                }
                else
                {
                    result.Output = _unitOfWork.Commit();
                    if (result.Output)
                    {
                        if (entity.IsDisplayed)
                        {
                            var data = _projectSheetService.GetGoalsByIds(ids);//, processStageId);
                            result.Data = JsonConvert.SerializeObject(data);
                            message = "Project scheduled successfully.";
                        }
                        else
                        {
                            var data = _projectSheetRepo.TableAsNoTracking.FirstOrDefault(x => x.Id == entity.ProjectSheetId);//, processStageId);
                            result.Data = data.ProjectNumber;
                            message = "Project unscheduled successfully.";
                        }

                    }
                    result.Message = result.Output ? message : "The query cannnot be processed because of error.";
                    return result;
                }                
            }            
            catch (Exception ex)
            {
                result.Output = false;
                if (supressUnitOfWork)
                {
                    result.Message = $"{ex.Message} ==> {ex.StackTrace}";
                    return result;
                }
                result.Message = "The query cannnot be processed because of error.";
                return result;
            }
        }

        private bool ISProjectAlreadyScheduled(Guid projectSheetId)
        {
            //return _projectSheetScheduleRepository.TableAsNoTracking.Where(x => DbFunctions.TruncateTime(x.ScheduledDate) == DbFunctions.TruncateTime(DateTime.Now) && x.ProjectSheetId == projectSheetId && x.ProcessingStageId == processStageId).Any();
            return _projectSheetScheduleRepository.TableAsNoTracking.Where(x => x.ProjectSheetId == projectSheetId).Any();
        }

        private ValidationDTO ValidateProjectSchedule(ProjectSheetSchedule entity)
        {
            var validate = new ValidationDTO();
            validate.Output = true;
            var lastStage = _processStageRepo.TableAsNoTracking.OrderByDescending(x => x.SequenceNumber).FirstOrDefault();


            if (!_projectSheetRepo.TableAsNoTracking.Where(x => x.Id == entity.ProjectSheetId && x.SequenceNumber > 0).Any())
            {
                validate.Output = false;
                validate.Message = String.Format("Sequence number for the project {0} cannot be zero.", _projectSheetRepo.TableAsNoTracking.FirstOrDefault(x => x.Id == entity.ProjectSheetId).ProjectNumber);

                return validate;
            }
            if (_projectSheetScanLogRepo.TableAsNoTracking.Where(x => x.ProjectSheetId == entity.ProjectSheetId
                //&& x.Station.ProcessingStageId != lastStage.Id
                ).Any())
            {
                if (!entity.IsDisplayed)
                {
                    validate.Message = String.Format("The project {0} cannot be unscheduled because it is already scanned at differenct scan stations.", _projectSheetRepo.TableAsNoTracking.FirstOrDefault(x => x.Id == entity.ProjectSheetId).ProjectNumber);
                    validate.Output = false;
                    return validate;
                }
                //else
                //{
                //    validate.Message = String.Format("The project {0} cannot be rescheduled because it is already scanned at differenct scan stations.", _projectSheetRepo.TableAsNoTracking.FirstOrDefault(x => x.Id == entity.ProjectSheetId).ProjectNumber);
                //}

                //if (!entity.IsDisplayed)
                //{

                //}
            }
            return validate;
        }

        public IQueryable<ProjectSheetSchedule> GetAllProjectSheetSchedule()
        {

            return _projectSheetScheduleRepository.TableAsNoTracking;
        }

        public ValidationDTO UndoSchedule(Guid projectSheetId, Guid processStageId)
        {
            var result = new ValidationDTO();
            var projectSheetToUnSchedule = _projectSheetScheduleRepository.TableAsNoTracking.Where(x => DbFunctions.TruncateTime(x.ScheduledDate) == DbFunctions.TruncateTime(DateTime.Now) && x.ProjectSheetId == projectSheetId && x.ProcessingStageId == processStageId);
            if (projectSheetToUnSchedule.Any())
            {
                _projectSheetScheduleRepository.Delete(projectSheetToUnSchedule.FirstOrDefault().Id);
                result.Data = projectSheetToUnSchedule.FirstOrDefault().ProjectSheet.ProjectNumber;
                result.Output = _unitOfWork.Commit();
            }
            result.Message = result.Output ? "Project unscheduled successfully" : "The query cannot be processed because of error";

            return result;
        }

        #endregion


    }
}
