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

        public ProjectSheetScheduleService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IProjectSheetScheduleRepository projectSheetScheduleRepository,
            IProjectSheetStationScanLogRepository projectSheetStationScanLogRepository,
            IProcessingStageRepository processStageRepo,
            IProjectSheetService projectSheetService
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            this._projectSheetScheduleRepository = projectSheetScheduleRepository;
            this._projectSheetStationScanLogRepository = projectSheetStationScanLogRepository;
            this._processStageRepo = processStageRepo;
            this._projectSheetService = projectSheetService;
        }

        #endregion

        #region ProjectSheetSchedule

        public ValidationDTO SaveProjectScheduleList(List<ProjectSheetSchedule> entity)
        {
            var result = new ValidationDTO();
            try
            {
                List<Guid> ids = new List<Guid>();
                var processStageId = entity[0].ProcessingStageId.Value;
                foreach (var item in entity)
                {
                    //if (!this.ISProjectAlreadyScheduledToday(item.ProjectSheetId, item.ProcessingStageId.Value))
                    //{
                        item.Id = Guid.NewGuid();
                        item.CreatedBy = _authenticationHelper.LoggedInUserID;
                        item.CreatedDate = DateTime.Now;
                        item.ModifiedBy = _authenticationHelper.LoggedInUserID;
                        item.ModifiedDate = DateTime.Now;
                        item.ScheduledDate = DateTime.Now;

                        _projectSheetScheduleRepository.Insert(item);
                        ids.Add(item.ProjectSheetId);

                    //}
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

        //private bool ISProjectAlreadyScheduledToday(Guid projectSheetId,Guid processStageId)
        //{
        //    return _projectSheetScheduleRepository.TableAsNoTracking.Where(x => DbFunctions.TruncateTime(x.ScheduledDate) == DbFunctions.TruncateTime(DateTime.Now) && x.ProjectSheetId == projectSheetId && x.ProcessingStageId == processStageId).Any();
        //}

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
