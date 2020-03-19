using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Enum;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Pattern.Infrastructure.Core;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;
using Service.Pattern.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service
{
    public class ProcessSheetSubScheduleService : IProcessSheetSubScheduleService
    {
        #region Initialization
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IProjectSheetRepository _projectSheetRepository;
        private readonly IStoredProcedureRepository _storeProcedureRepository;
        private readonly IProcessSheetSubSchedulesRepository _processSheetSubSchedulesRepo;
        private readonly ISubScheduleProcessingStageRepository _subScheduleStageRepo;
        private readonly IProcessSheetSubScheduleProcessingStageStatusRepository _subScheduleProcessingStageRepo;
        private readonly IProcessSheetSubSchedulePicklistRepository _subSchedulePickListRepo;
        private readonly IProcessSheetSubSchedulePicklistProcessingStageRepository _subSchedulePickListProcessingStageRepo;
        private readonly IProcessSheetSubSchedulePicklistProcessingStageLogRepository _subSchedulePickListProcessingStageLogRepo;
        private readonly IUserManagementService _userManagementService;
        private readonly ICommonService _commonService;
        private readonly IProjectSheetScheduleService _projectSheetScheduleService;
        private readonly IProcessSheetCTWTScheduleService _processSheetCTWTSchedulesService;
        private readonly IProcessSheetMaterialsService _processSheetMaterialsService;

        public ProcessSheetSubScheduleService(
            IAuthenticationHelper authenticationHelper,
            IUnitOfWorkAsync unitOfWork,
            IStoredProcedureRepository storedProcedureRepository,
            IProcessSheetSubSchedulesRepository processSheetSubSchedulesRepo,
            ISubScheduleProcessingStageRepository subScheduleStageRepo,
            IProjectSheetRepository projectSheetRepository,
            IProcessSheetSubScheduleProcessingStageStatusRepository subScheduleProcessingStageRepo,
            IProcessSheetSubSchedulePicklistRepository subSchedulePickListRepo,
            IProcessSheetSubSchedulePicklistProcessingStageRepository subSchedulePickListProcessingStageRepo,
            IProcessSheetSubSchedulePicklistProcessingStageLogRepository subSchedulePickListProcessingStageLogRepo,
            IUserManagementService userManagementService,
            ICommonService commonService,
            IProjectSheetScheduleService projectSheetScheduleService,
            IProcessSheetCTWTScheduleService processSheetCTWTSchedulesService,
            IProcessSheetMaterialsService processSheetMaterialsService
            )
        {
            _authenticationHelper = authenticationHelper;
            _unitOfWork = unitOfWork;
            _storeProcedureRepository = storedProcedureRepository;
            _processSheetSubSchedulesRepo = processSheetSubSchedulesRepo;
            _subScheduleStageRepo = subScheduleStageRepo;
            _projectSheetRepository = projectSheetRepository;
            _subScheduleProcessingStageRepo = subScheduleProcessingStageRepo;
            _subSchedulePickListRepo = subSchedulePickListRepo;
            _subSchedulePickListProcessingStageRepo = subSchedulePickListProcessingStageRepo;
            _subSchedulePickListProcessingStageLogRepo = subSchedulePickListProcessingStageLogRepo;
            _userManagementService = userManagementService;
            _commonService = commonService;
            _projectSheetScheduleService = projectSheetScheduleService;
            _processSheetCTWTSchedulesService = processSheetCTWTSchedulesService;
            _processSheetMaterialsService = processSheetMaterialsService;
        }
        #endregion

        #region SubSchedule Services
        public bool SyncProjectSheetWithSubScheduleProcess(bool fromConsole = false)
        {
            try
            {
                Guid userId = GetUserId();
                List<GetSubSchedulesDTO> _lstProjectSheet = _storeProcedureRepository.QueueSubScheduleData();

                // Get Sub-Schedules Class Line date from Application Config
                var configurations = _commonService.GetAllConfiguration();
                var HVLineSubScheduleDays = Convert.ToInt32(configurations
                    .FirstOrDefault(x => x.KeySystemName.ToLower().Equals(AppConstants.HVLineSubScheduleDays.ToLower()))
                    .KeyValue);
                var LVLineSubScheduleDays = Convert.ToInt32(configurations
                    .FirstOrDefault(x => x.KeySystemName.ToLower().Equals(AppConstants.LVLineSubScheduleDays.ToLower()))
                    .KeyValue);
                var CL3LineSubScheduleDays = Convert.ToInt32(configurations
                    .FirstOrDefault(x => x.KeySystemName.ToLower().Equals(AppConstants.CL3LineSubScheduleDays.ToLower()))
                    .KeyValue);

                var HVLineSubScheduleDate = _commonService.AddDaysToGetEndWorkingDate(HVLineSubScheduleDays, DateTime.Now).Date;
                var LVLineSubScheduleDate = _commonService.AddDaysToGetEndWorkingDate(LVLineSubScheduleDays, DateTime.Now).Date;
                var CL3LineSubScheduleDate = _commonService.AddDaysToGetEndWorkingDate(CL3LineSubScheduleDays, DateTime.Now).Date;

                _lstProjectSheet = _lstProjectSheet
                    .Where(x => x.ClassLine.Trim().ToLower() == AppConstants.HVLine && x.PlannedSetDate <= HVLineSubScheduleDate)
                    .Union(_lstProjectSheet.Where(x => x.ClassLine.Trim().ToLower() == AppConstants.LVLine && x.PlannedSetDate <= LVLineSubScheduleDate))
                    .Union(_lstProjectSheet.Where(x => x.ClassLine.Trim().ToLower() == AppConstants.Class3Line && x.PlannedSetDate <= CL3LineSubScheduleDate))
                    .ToList();

                foreach (ProcessSheetSubSchedules subSchedule in from ps in _lstProjectSheet
                                                                 let subSchedule = new ProcessSheetSubSchedules
                                                                 {
                                                                     Id = Guid.NewGuid(),
                                                                     ProjectSheetId = ps.Id,
                                                                     CreatedBy = userId,
                                                                     CreatedDate = DateTime.Now,
                                                                     ScheduledDate = DateTime.Now,
                                                                     IsDisplayed = true
                                                                 }
                                                                 select subSchedule)
                {
                    _processSheetSubSchedulesRepo.Insert(subSchedule);
                }

                if (!fromConsole)
                {
                    // Sync CTWT Schedules
                    _processSheetCTWTSchedulesService.SyncProjectSheetWithCTWTScheduleProcess(true);

                    // Sync Materials Schedules
                    _processSheetMaterialsService.SyncProjectSheetWithMaterials(true);
                }

                _unitOfWork.Commit();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private Guid GetUserId(string passcode = "")
        {
            if (passcode != "")
            {
                var user = _userManagementService.GetAllUser().Where(q => q.Passcode == passcode).FirstOrDefault();
                if (user != null && user.Id != Guid.Empty)
                {
                    return user.Id;
                }
                throw new Exception("Passcode is invalid");
            }
            if (string.IsNullOrEmpty(_authenticationHelper.LoggedInUserName))
            {
                return _userManagementService.GetAllUser().Where(q => q.UserName == AppConstants.AdminDefaultUserName).Select(q => q.Id).FirstOrDefault();
            }
            else
            {
                return _authenticationHelper.LoggedInUserID;
            }
        }

        public List<ProcessSheetSubSchedulesDTO> GetSubSchedules()
        {
            var _lstSubSchedules = _storeProcedureRepository.GetSubSchedules();

            foreach (var item in _lstSubSchedules)
            {
                item.Stages = _subScheduleStageRepo.TableAsNoTracking.Where(x => x.IsActive == true)
               .GroupJoin(_subScheduleProcessingStageRepo.TableAsNoTracking, ss => ss.Id, sp => sp.SubScheduleProcessingStageId,
               (ss, sp) => new { ss, sp = sp.Where(o => o.ProjectSheetId == item.ProjectSheetId).FirstOrDefault() })
               .Select(y => new SubSchedulesProcessingStagesDTO
               {
                   Id = y.ss.Id,
                   Name = y.ss.Name,
                   OrderNumber = y.ss.SequenceNumber,
                   Color = y.sp == null ? "" : y.sp.IsNotRequired ? AppConstants.StatusNotRequiredClass : AppConstants.StatusCompleteClass,
                   Status = y.sp == null ? AppConstants.StatusInProcess : AppConstants.StatusComplete
               }).OrderBy(z => z.OrderNumber).ToList();
            }

            return _lstSubSchedules;
        }

        public void UnScheduleFromSubSchedules(Guid projectSheetId, Guid userId)
        {
            var processSheetSubSchedule = _processSheetSubSchedulesRepo.GetAllQueryable()
                          .Where(x => x.ProjectSheetId == projectSheetId)
                          .FirstOrDefault();
            if (processSheetSubSchedule != null)
            {
                processSheetSubSchedule.IsDisplayed = false;
                processSheetSubSchedule.ModifiedBy = userId;
                processSheetSubSchedule.ModifiedDate = DateTime.Now;
                _processSheetSubSchedulesRepo.Update(processSheetSubSchedule);
            }
        }

        public ProcessSheetSubSchedulePickListDTO GetSubSchedulePicklistByProjectSheet(Guid projectSheetId)
        {
            var processSubSchedule = _processSheetSubSchedulesRepo.TableAsNoTracking.Where(x => x.ProjectSheetId == projectSheetId).FirstOrDefault();
            if (processSubSchedule == null)
            {
                return null;
            }
            var processPickList = _subSchedulePickListRepo.TableAsNoTracking.Where(x => x.ProjectSheetId == projectSheetId).ToList();
            if (processPickList.Count == 0)
            {
                bool isSaved = SavePickListItems(projectSheetId); // Get picklist item from Baan and save.
                if (!isSaved)
                {
                    return null;
                }
                return GetSubSchedulePickList(projectSheetId);
            }
            else
            {
                return GetSubSchedulePickList(projectSheetId); ;
            }
        }

        public SubSchedulePickListStagesDTO ChangeSubSchedulePickListStatus(ChangeSubSchedulePickListStatusDTO pickListStatus, out bool? isAllComplete)
        {
            try
            {
                Guid userId = GetUserId(pickListStatus.PassCode);
                isAllComplete = false;
                var _curPickListStatus = _subSchedulePickListProcessingStageRepo.GetAllQueryable()
                    .Where(x => x.Id == pickListStatus.Id).FirstOrDefault();
                _curPickListStatus.IsCompleted = pickListStatus.IsCompleted;
                _curPickListStatus.ModifiedBy = userId;
                _curPickListStatus.ModifiedDate = DateTime.Now;
                _subSchedulePickListProcessingStageRepo.Update(_curPickListStatus); // Update isCompleted status.

                // Insert to ProcessSheetSubSchedulePicklistProcessingStageLog table.
                var _subSchedulePickListStageLog = new ProcessSheetSubSchedulePicklistProcessingStageLog
                {
                    Id = Guid.NewGuid(),
                    CreatedBy = userId,
                    ModifiedDate = DateTime.Now,
                    IsCompleted = pickListStatus.IsCompleted,
                    ProcessSheetSubSchedulePicklistProcessingStageId = _curPickListStatus.Id
                };
                _subSchedulePickListProcessingStageLogRepo.Insert(_subSchedulePickListStageLog);

                // check if all processes are complete 
                var allSubScheduleStatusComplete = _subSchedulePickListRepo.TableAsNoTracking
                       .Join(_subSchedulePickListProcessingStageRepo.TableAsNoTracking, pl => pl.Id, ps => ps.ProcessSheetSubSchedulePicklistId, (pl, ps) => new { pl, ps })
                       .Where(x => x.pl.ProjectSheetId == pickListStatus.ProjectSheetId && (!x.ps.IsCompleted && x.ps.IsRequired) && x.ps.Id != pickListStatus.Id)
                       .Select(y => y.ps)
                       .ToList();

                if (allSubScheduleStatusComplete.Count == 0)
                {
                    // Check and update ProcessSheetSubScheduleProcessingStageStatus table.
                    UpdateSubScheduleProcessingStage(pickListStatus, userId);

                    if (pickListStatus.IsCompleted)
                    {
                        // Check and update remaining not required stages in ProcessSheetSubScheduleProcessingStageStatus if any.
                        var _subScheduleStage = _subScheduleStageRepo.TableAsNoTracking
                            .Where(x => x.Id != pickListStatus.SubScheduleProcessingStageId).ToList();
                        foreach (var sstage in _subScheduleStage)
                        {
                            pickListStatus.IsCompleted = true;
                            pickListStatus.SubScheduleProcessingStageId = sstage.Id;
                            UpdateSubScheduleProcessingStage(pickListStatus, userId, true);

                            // Materials Weld/Paint stage update
                            _processSheetMaterialsService.UpdateMaterialsProcessingStage(pickListStatus.ProjectSheetId, userId, sstage.Name, false, true);
                        }

                        // CTWT Schedules OP stage update
                        _processSheetCTWTSchedulesService.UpdateCTWTScheduleProcessingStage(pickListStatus.ProjectSheetId, userId, AppConstants.CTWTStageOP, false);

                        // Materials Weld/Paint stage update
                        _processSheetMaterialsService.UpdateMaterialsProcessingStage(pickListStatus.ProjectSheetId, userId, pickListStatus.SubScheduleProcessingStageName, false);

                        // Set IsDisplayed to true to show in Production status page.
                        var result = _projectSheetScheduleService.SaveProjectSchedule(new ProjectSheetSchedule { IsDisplayed = true, ProjectSheetId = pickListStatus.ProjectSheetId }, true);
                        if (result.Message != null && result.Message != "")
                        {
                            throw new Exception(result.Message);
                        }
                        isAllComplete = true;
                    }
                    else
                    {
                        // CTWT Schedules OP stage update
                        _processSheetCTWTSchedulesService.UpdateCTWTScheduleProcessingStage(pickListStatus.ProjectSheetId, userId, AppConstants.CTWTStageOP, true);

                        // Materials Weld/Paint stage update
                        _processSheetMaterialsService.UpdateMaterialsProcessingStage(pickListStatus.ProjectSheetId, userId, pickListStatus.SubScheduleProcessingStageName, true);
                        isAllComplete = null;
                    }
                }
                else
                {
                    var singleStageStatus = allSubScheduleStatusComplete.Where(x => x.SubScheduleProcessingStageId == pickListStatus.SubScheduleProcessingStageId).ToList();

                    if (singleStageStatus.Count == 0)
                    {
                        isAllComplete = null;
                        UpdateSubScheduleProcessingStage(pickListStatus, userId);

                        // Update Material Weld/Paint status
                        if (pickListStatus.IsCompleted)
                        {
                            _processSheetMaterialsService.UpdateMaterialsProcessingStage(pickListStatus.ProjectSheetId, userId, pickListStatus.SubScheduleProcessingStageName, false);
                        }
                        else
                        {
                            _processSheetMaterialsService.UpdateMaterialsProcessingStage(pickListStatus.ProjectSheetId, userId, pickListStatus.SubScheduleProcessingStageName, true);
                        }
                    }
                    else
                    {
                        if (!pickListStatus.IsCompleted)
                        {
                            var _subScheduleProcessingStage = _subScheduleProcessingStageRepo.GetAllQueryable()
                            .Where(x => x.ProjectSheetId == pickListStatus.ProjectSheetId && x.SubScheduleProcessingStageId == pickListStatus.SubScheduleProcessingStageId)
                            .FirstOrDefault();
                            if (_subScheduleProcessingStage != null)
                            {
                                _subScheduleProcessingStageRepo.Delete(_subScheduleProcessingStage);
                            }
                        }
                    }
                }

                _unitOfWork.Commit();

                return new SubSchedulePickListStagesDTO
                {
                    Id = pickListStatus.Id,
                    IsCompleted = pickListStatus.IsCompleted,
                    IsRequired = pickListStatus.IsRequired,
                    SubScheduleProcessingStageId = pickListStatus.SubScheduleProcessingStageId,
                    SubScheduleProcessingStageName = pickListStatus.SubScheduleProcessingStageName
                };
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException e)
            {
                string rs = "";
                foreach (var eve in e.EntityValidationErrors)
                {
                    rs = string.Format("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:", eve.Entry.Entity.GetType().Name, eve.Entry.State);
                   // Console.WriteLine(rs);

                    foreach (var ve in eve.ValidationErrors)
                    {
                        rs += "<br />" + string.Format("- Property: \"{0}\", Error: \"{1}\"", ve.PropertyName, ve.ErrorMessage);
                    }
                }
                throw new Exception(rs);
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        private void UpdateSubScheduleProcessingStage(ChangeSubSchedulePickListStatusDTO pickListStatus, Guid userId, bool isNotRequired = false)
        {
            var _subScheduleProcessingStage = _subScheduleProcessingStageRepo.GetAllQueryable()
                .Where(x => x.ProjectSheetId == pickListStatus.ProjectSheetId && x.SubScheduleProcessingStageId == pickListStatus.SubScheduleProcessingStageId)
                .FirstOrDefault();
            if (_subScheduleProcessingStage == null && pickListStatus.IsCompleted)
            {
                var objSSProcessingStage = new ProcessSheetSubScheduleProcessingStageStatus
                {
                    Id = Guid.NewGuid(),
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    ProjectSheetId = pickListStatus.ProjectSheetId,
                    IsNotRequired = isNotRequired,
                    SubScheduleProcessingStageId = pickListStatus.SubScheduleProcessingStageId
                };
                _subScheduleProcessingStageRepo.Insert(objSSProcessingStage);
            }
            else if (_subScheduleProcessingStage != null && !pickListStatus.IsCompleted)
            {
                _subScheduleProcessingStageRepo.Delete(_subScheduleProcessingStage);
            }
        }

        public string CheckPickListChangeStatus(ChangeSubSchedulePickListStatusDTO pickListStatus)
        {
            var _curPickListStatus = _subSchedulePickListProcessingStageRepo.TableAsNoTracking
                .Where(x => x.Id == pickListStatus.Id).FirstOrDefault();
            if (_curPickListStatus.IsCompleted == pickListStatus.IsCompleted)
            {
                return "Status unchanged.";
            }
            if (pickListStatus.IsCompleted && !_curPickListStatus.IsRequired)
            {
                return $"You cannot complete the {pickListStatus.SubScheduleProcessingStageName} as its not required.";
            }
            if (pickListStatus.SubScheduleProcessingStageName.Trim().ToLower() == AppConstants.SubStagePaint && pickListStatus.IsCompleted)
            {
                var wldStatus = _subSchedulePickListRepo.GetAllQueryable()
                    .Join(_subSchedulePickListProcessingStageRepo.GetAllQueryable(), pl => pl.Id, ps => ps.ProcessSheetSubSchedulePicklistId, (pl, ps) => new { pl, ps })
                    .Join(_subScheduleStageRepo.GetAllQueryable(), xps => xps.ps.SubScheduleProcessingStageId, s => s.Id, (xps, s) => new { xps, s })
                    .Where(y => y.s.Name.Trim().ToLower() == AppConstants.SubStageWeld && y.xps.pl.Id == _curPickListStatus.ProcessSheetSubSchedulePicklistId)
                    .Select(z => z.xps.ps)
                    .FirstOrDefault();
                if (wldStatus.IsRequired && !wldStatus.IsCompleted)
                {
                    return "Please complete Weld first.";
                }
            }
            if (pickListStatus.SubScheduleProcessingStageName.Trim().ToLower() == AppConstants.SubStageWeld && !pickListStatus.IsCompleted)
            {
                var pntStatus = _subSchedulePickListRepo.GetAllQueryable()
                    .Join(_subSchedulePickListProcessingStageRepo.GetAllQueryable(), pl => pl.Id, ps => ps.ProcessSheetSubSchedulePicklistId, (pl, ps) => new { pl, ps })
                    .Join(_subScheduleStageRepo.GetAllQueryable(), xps => xps.ps.SubScheduleProcessingStageId, s => s.Id, (xps, s) => new { xps, s })
                    .Where(y => y.s.Name.Trim().ToLower() == AppConstants.SubStagePaint && y.xps.pl.Id == _curPickListStatus.ProcessSheetSubSchedulePicklistId)
                    .Select(z => z.xps.ps)
                    .FirstOrDefault();
                if (pntStatus.IsRequired && pntStatus.IsCompleted)
                {
                    return "Please undo Paint first.";
                }
            }

            return "";
        }

        private ProcessSheetSubSchedulePickListDTO GetSubSchedulePickList(Guid projectSheetId)
        {
            var pickList = (from ps in _projectSheetRepository.TableAsNoTracking
                            join spl in _subSchedulePickListRepo.TableAsNoTracking on ps.Id equals spl.ProjectSheetId into plist
                            from spl in plist.DefaultIfEmpty()
                            where ps.Id == projectSheetId
                            select new ProcessSheetSubSchedulePickListDTO
                            {
                                ProjectSheet = new GetProjectSheetPickListDTO
                                {
                                    Id = ps.Id,
                                    ProjectNumber = ps.ProjectNumber,
                                    SequenceNumber = ps.SequenceNumber,
                                    SerialNumber = ps.SerialNumber
                                },
                                PickList = plist.Select(x => new SubSchedulePickListDTO
                                {
                                    Id = x.Id,
                                    Description = x.Description,
                                    PartNumber = x.PartNumber,
                                    ColorOption = x.ColorOption,
                                    Stages = (from pps in _subSchedulePickListProcessingStageRepo.TableAsNoTracking
                                              join sstage in _subScheduleStageRepo.TableAsNoTracking on pps.SubScheduleProcessingStageId equals sstage.Id
                                              where pps.ProcessSheetSubSchedulePicklistId == x.Id
                                              orderby sstage.SequenceNumber
                                              select new SubSchedulePickListStagesDTO
                                              {
                                                  Id = pps.Id,
                                                  IsCompleted = pps.IsCompleted,
                                                  IsRequired = pps.IsRequired,
                                                  OrderNumber = sstage.SequenceNumber,
                                                  SubScheduleProcessingStageId = sstage.Id,
                                                  SubScheduleProcessingStageName = sstage.Name
                                              }).ToList()
                                }).OrderBy(z => z.PartNumber).ToList()
                            }).FirstOrDefault();

            return pickList;
        }

        private bool SavePickListItems(Guid projectSheetId)
        {
            try
            {
                Guid userId = GetUserId();
                string projectNumber = _processSheetSubSchedulesRepo.TableAsNoTracking
                        .Join(_projectSheetRepository.TableAsNoTracking, sub => sub.ProjectSheetId, ps => ps.Id, (sub, ps) => new { sub, ps })
                        .Where(p => p.ps.Id == projectSheetId)
                        .Select(x => x.ps.ProjectNumber)
                        .FirstOrDefault();

                if (projectNumber == null)
                {
                    return false;
                }
                else
                {
                    var _lstItems = _storeProcedureRepository.GetWLD_PNT_PickList(projectNumber);
                    foreach (SubSchedulePickListItemDTO item in _lstItems)
                    {
                        ProcessSheetSubSchedulePicklist _objPickList = new ProcessSheetSubSchedulePicklist
                        {
                            Id = Guid.NewGuid(),
                            CreatedBy = userId,
                            CreatedDate = DateTime.Now,
                            ProjectSheetId = projectSheetId,
                            PartNumber = item.Item,
                            Description = item.Description
                        };
                        switch (Enum.Parse(typeof(ItemPartServiceCodeEnum), item.ItemType, true))
                        {
                            case ItemPartServiceCodeEnum.WLD:
                                _objPickList.ColorOption = AppConstants.VariantOptionColorOptionBlack;
                                _subSchedulePickListRepo.Insert(_objPickList);
                                SavePickListProcessingStage(_objPickList.Id, true, true);
                                break;
                            case ItemPartServiceCodeEnum.PNT:
                                var variantOption = _storeProcedureRepository.GetVariantOptionByProjectSheet(projectNumber)
                                    .Where(x => x.ProductFeature.Trim().ToLower() == AppConstants.VariantOptionProductFeaturePain).FirstOrDefault();
                                _objPickList.ColorOption = variantOption == null ? AppConstants.VariantOptionColorOptionGreen : variantOption.OptionDescription.Trim();
                                _subSchedulePickListRepo.Insert(_objPickList);
                                SavePickListProcessingStage(_objPickList.Id, false, true);
                                break;
                        }
                    }

                    _unitOfWork.Commit();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private void SavePickListProcessingStage(Guid pickListId, bool isWeldRequired, bool isPaintRequired)
        {
            Guid userId = GetUserId();
            var subScheduleProcessingStage = _subScheduleStageRepo.TableAsNoTracking.ToList();
            foreach (SubScheduleProcessingStage stage in subScheduleProcessingStage)
            {
                ProcessSheetSubSchedulePicklistProcessingStage _objPickListStage = new ProcessSheetSubSchedulePicklistProcessingStage
                {
                    Id = Guid.NewGuid(),
                    ProcessSheetSubSchedulePicklistId = pickListId,
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    IsCompleted = false,
                    SubScheduleProcessingStageId = stage.Id
                };
                switch (stage.Name.Trim().ToLower())
                {
                    case AppConstants.SubStageWeld:
                        _objPickListStage.IsRequired = isWeldRequired;
                        break;
                    case AppConstants.SubStagePaint:
                        _objPickListStage.IsRequired = isPaintRequired;
                        break;
                }
                _subSchedulePickListProcessingStageRepo.Insert(_objPickListStage);
            }
        }

        #endregion
    }
}
