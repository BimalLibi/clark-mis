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
    public class ProcessSheetCTWTScheduleService : IProcessSheetCTWTScheduleService
    {
        #region Initialization
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IProjectSheetRepository _projectSheetRepository;
        private readonly IStoredProcedureRepository _storeProcedureRepository;
        private readonly IProcessSheetCTWTSchedulesRepository _processSheetCTWTSchedulesRepo;
        private readonly ICTWTScheduleProcessingStageRepository _ctwtScheduleStageRepo;
        private readonly IProcessSheetCTWTScheduleProcessingStageStatusRepository _ctwtScheduleProcessingStageRepo;
        private readonly IProcessSheetCTWTSchedulePicklistRepository _ctwtSchedulePickListRepo;
        private readonly IProcessSheetCTWTSchedulePicklistProcessingStageRepository _ctwtSchedulePickListProcessingStageRepo;
        private readonly IProcessSheetCTWTSchedulePicklistProcessingStageLogRepository _ctwtSchedulePickListProcessingStageLogRepo;
        private readonly IUserManagementService _userManagementService;
        private readonly ICommonService _commonService;
        private readonly IProcessSheetMaterialsService _processSheetMaterialsService;

        public ProcessSheetCTWTScheduleService(
            IAuthenticationHelper authenticationHelper,
            IUnitOfWorkAsync unitOfWork,
            IProjectSheetRepository projectSheetRepository,
            IStoredProcedureRepository storeProcedureRepository,
            IProcessSheetCTWTSchedulesRepository processSheetCTWTSchedulesRepo,
            ICTWTScheduleProcessingStageRepository ctwtScheduleStageRepo,
            IProcessSheetCTWTScheduleProcessingStageStatusRepository ctwtScheduleProcessingStageRepo,
            IProcessSheetCTWTSchedulePicklistRepository ctwtSchedulePickListRepo,
            IProcessSheetCTWTSchedulePicklistProcessingStageRepository ctwtSchedulePickListProcessingStageRepo,
            IProcessSheetCTWTSchedulePicklistProcessingStageLogRepository ctwtSchedulePickListProcessingStageLogRepo,
            IUserManagementService userManagementService,
            ICommonService commonService,
            IProcessSheetMaterialsService processSheetMaterialsService)
        {
            _authenticationHelper = authenticationHelper;
            _unitOfWork = unitOfWork;
            _projectSheetRepository = projectSheetRepository;
            _storeProcedureRepository = storeProcedureRepository;
            _processSheetCTWTSchedulesRepo = processSheetCTWTSchedulesRepo;
            _ctwtScheduleStageRepo = ctwtScheduleStageRepo;
            _ctwtScheduleProcessingStageRepo = ctwtScheduleProcessingStageRepo;
            _ctwtSchedulePickListRepo = ctwtSchedulePickListRepo;
            _ctwtSchedulePickListProcessingStageRepo = ctwtSchedulePickListProcessingStageRepo;
            _ctwtSchedulePickListProcessingStageLogRepo = ctwtSchedulePickListProcessingStageLogRepo;
            _userManagementService = userManagementService;
            _commonService = commonService;
            _processSheetMaterialsService = processSheetMaterialsService;
        }

        #endregion

        #region CTWT Schedule Services
        public bool SyncProjectSheetWithCTWTScheduleProcess(bool suppressUnitOfWork = false)
        {
            try
            {
                Guid userId = GetUserId();
                List<GetCTWTSchedulesDTO> _lstProjectSheet = _storeProcedureRepository.QueueCTWTScheduleData();

                // Get Sub-Schedules Class Line date from Application Config
                var configurations = _commonService.GetAllConfiguration();
                var HVLineSubScheduleDays = Convert.ToInt32(configurations
                    .FirstOrDefault(x => x.KeySystemName.ToLower().Equals(AppConstants.HVLineSubScheduleDays.ToLower()))
                    .KeyValue);

                var HVLineSubScheduleDate = _commonService.AddDaysToGetEndWorkingDate(HVLineSubScheduleDays, DateTime.Now).Date;

                _lstProjectSheet = _lstProjectSheet
                    .Where(x => x.ClassLine.Trim().ToLower() == AppConstants.HVLine && x.PlannedSetDate <= HVLineSubScheduleDate)
                    .ToList();

                foreach (ProcessSheetCTWTSchedules ctwtSchedule in from ps in _lstProjectSheet
                                                                   let ctwtSchedule = new ProcessSheetCTWTSchedules
                                                                   {
                                                                       Id = Guid.NewGuid(),
                                                                       ProjectSheetId = ps.Id,
                                                                       CreatedBy = userId,
                                                                       CreatedDate = DateTime.Now,
                                                                       ScheduledDate = DateTime.Now,
                                                                       IsDisplayed = true
                                                                   }
                                                                   select ctwtSchedule)
                {
                    _processSheetCTWTSchedulesRepo.Insert(ctwtSchedule);
                }

                if (!suppressUnitOfWork)
                {
                    _unitOfWork.Commit();
                }

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<ProcessSheetCTWTSchedulesDTO> GetCTWTSchedules()
        {
            var _lstCTWTSchedules = _storeProcedureRepository.GetCTWTSchedules();

            foreach (var item in _lstCTWTSchedules)
            {
                item.Stages = _ctwtScheduleStageRepo.TableAsNoTracking.Where(x => x.IsActive == true)
               .GroupJoin(_ctwtScheduleProcessingStageRepo.TableAsNoTracking, ss => ss.Id, sp => sp.CTWTScheduleProcessingStageId,
               (ss, sp) => new { ss, sp = sp.Where(o => o.ProjectSheetId == item.ProjectSheetId).FirstOrDefault() })
               .Select(y => new CTWTSchedulesProcessingStagesDTO
               {
                   Id = y.ss.Id,
                   Name = y.ss.Caption,
                   OrderNumber = y.ss.SequenceNumber,
                   Color = y.sp == null ? "" : AppConstants.StatusCompleteClass,
                   Status = y.sp == null ? AppConstants.StatusInProcess : AppConstants.StatusComplete
               }).OrderBy(z => z.OrderNumber).ToList();
            }

            return _lstCTWTSchedules;
        }

        public ProcessSheetCTWTSchedulePickListDTO GetCTWTSchedulePicklistByProjectSheet(Guid projectSheetId)
        {
            var processCTWTSchedule = _processSheetCTWTSchedulesRepo.TableAsNoTracking.Where(x => x.ProjectSheetId == projectSheetId).FirstOrDefault();
            if (processCTWTSchedule == null)
            {
                return null;
            }
            var processPickList = _ctwtSchedulePickListRepo.TableAsNoTracking.Where(x => x.ProjectSheetId == projectSheetId).ToList();
            if (processPickList.Count == 0)
            {
                bool isSaved = SaveCTWTPickListItems(projectSheetId); // Get picklist item from Baan and save.
                if (!isSaved)
                {
                    return null;
                }
                return GetCTWTSchedulePickList(projectSheetId);
            }
            else
            {
                return GetCTWTSchedulePickList(projectSheetId); ;
            }
        }

        public void UnScheduleFromCTWTSchedules(Guid projectSheetId, Guid userId)
        {
            var processSheetCTWTSchedule = _processSheetCTWTSchedulesRepo.GetAllQueryable()
                          .Where(x => x.ProjectSheetId == projectSheetId)
                          .FirstOrDefault();
            if (processSheetCTWTSchedule != null)
            {
                processSheetCTWTSchedule.IsDisplayed = false;
                processSheetCTWTSchedule.ModifiedBy = userId;
                processSheetCTWTSchedule.ModifiedDate = DateTime.Now;
                _processSheetCTWTSchedulesRepo.Update(processSheetCTWTSchedule);
            }
        }

        public void UpdateCTWTScheduleProcessingStage(Guid projectSheetId, Guid userId, string stageName, bool isDelete)
        {
            var ctwtStage = _ctwtScheduleStageRepo.TableAsNoTracking
                .Where(x => x.Caption.Trim().ToLower() == stageName.ToLower()).FirstOrDefault();
            var ctwtProcessingStage = _ctwtScheduleProcessingStageRepo.GetAllQueryable()
                .Where(x => x.ProjectSheetId == projectSheetId && x.CTWTScheduleProcessingStageId == ctwtStage.Id)
                .FirstOrDefault();

            if (ctwtProcessingStage == null && !isDelete)
            {
                ProcessSheetCTWTScheduleProcessingStageStatus _ctwtProcessingStage = new ProcessSheetCTWTScheduleProcessingStageStatus
                {
                    Id = Guid.NewGuid(),
                    ProjectSheetId = projectSheetId,
                    CTWTScheduleProcessingStageId = ctwtStage.Id,
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now
                };
                _ctwtScheduleProcessingStageRepo.Insert(_ctwtProcessingStage);
            }
            else
            {
                if (ctwtProcessingStage != null && isDelete)
                {
                    _ctwtScheduleProcessingStageRepo.Delete(ctwtProcessingStage);
                }
            }
        }

        private bool SaveCTWTPickListItems(Guid projectSheetId)
        {
            try
            {
                Guid userId = GetUserId();
                string projectNumber = _processSheetCTWTSchedulesRepo.TableAsNoTracking
                        .Join(_projectSheetRepository.TableAsNoTracking, ctw => ctw.ProjectSheetId, ps => ps.Id, (ctw, ps) => new { ctw, ps })
                        .Where(p => p.ps.Id == projectSheetId)
                        .Select(x => x.ps.ProjectNumber)
                        .FirstOrDefault();

                if (projectNumber == null)
                {
                    return false;
                }
                else
                {
                    var _lstItems = _storeProcedureRepository.GetWLD_PNT_PickList(projectNumber)
                        .Where(x => (ItemPartServiceCodeEnum)Enum.Parse(typeof(ItemPartServiceCodeEnum), x.ItemType.Trim(), true) == ItemPartServiceCodeEnum.CTW)
                        .ToList();

                    var ctwtStageCP = _ctwtScheduleStageRepo.TableAsNoTracking
                            .Where(x => x.Caption.Trim().ToLower() == AppConstants.CTWTStageCP.ToLower()).FirstOrDefault();

                    foreach (var item in _lstItems)
                    {
                        ProcessSheetCTWTSchedulePicklist _objPickList = new ProcessSheetCTWTSchedulePicklist
                        {
                            Id = Guid.NewGuid(),
                            CreatedBy = userId,
                            CreatedDate = DateTime.Now,
                            ProjectSheetId = projectSheetId,
                            PartNumber = item.Item,
                            Description = item.Description
                        };

                        var variantOption = _storeProcedureRepository.GetVariantOptionByProjectSheet(projectNumber)
                                    .Where(x => x.ProductFeature.Trim().ToLower() == AppConstants.VariantOptionProductFeaturePain).FirstOrDefault();
                        _objPickList.ColorOption = variantOption == null ? AppConstants.VariantOptionColorOptionGreen : variantOption.OptionDescription.Trim();
                        _ctwtSchedulePickListRepo.Insert(_objPickList);

                        ProcessSheetCTWTSchedulePicklistProcessingStage _objPickListStage = new ProcessSheetCTWTSchedulePicklistProcessingStage
                        {
                            Id = Guid.NewGuid(),
                            ProcessSheetCTWTSchedulePicklistId = _objPickList.Id,
                            CreatedBy = userId,
                            CreatedDate = DateTime.Now,
                            IsCompleted = false,
                            CTWTScheduleProcessingStageId = ctwtStageCP.Id
                        };

                        _ctwtSchedulePickListProcessingStageRepo.Insert(_objPickListStage);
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

        private ProcessSheetCTWTSchedulePickListDTO GetCTWTSchedulePickList(Guid projectSheetId)
        {
            var pickList = (from ps in _projectSheetRepository.TableAsNoTracking
                            join spl in _ctwtSchedulePickListRepo.TableAsNoTracking on ps.Id equals spl.ProjectSheetId into plist
                            from spl in plist.DefaultIfEmpty()
                            where ps.Id == projectSheetId
                            select new ProcessSheetCTWTSchedulePickListDTO
                            {
                                ProjectSheet = new GetProjectSheetPickListDTO
                                {
                                    Id = ps.Id,
                                    ProjectNumber = ps.ProjectNumber,
                                    SequenceNumber = ps.SequenceNumber,
                                    SerialNumber = ps.SerialNumber
                                },
                                PickList = plist.Select(x => new CTWTSchedulePickListDTO
                                {
                                    Id = x.Id,
                                    Description = x.Description,
                                    PartNumber = x.PartNumber,
                                    ColorOption = x.ColorOption,
                                    Stages = (from pps in _ctwtSchedulePickListProcessingStageRepo.TableAsNoTracking
                                              join sstage in _ctwtScheduleStageRepo.TableAsNoTracking on pps.CTWTScheduleProcessingStageId equals sstage.Id
                                              where pps.ProcessSheetCTWTSchedulePicklistId == x.Id
                                              orderby sstage.SequenceNumber
                                              select new CTWTSchedulePickListStagesDTO
                                              {
                                                  Id = pps.Id,
                                                  IsCompleted = pps.IsCompleted,
                                                  OrderNumber = sstage.SequenceNumber,
                                                  CTWTScheduleProcessingStageId = sstage.Id,
                                                  CTWTScheduleProcessingStageName = sstage.Name
                                              }).ToList()
                                }).OrderBy(z => z.PartNumber).ToList()
                            }).FirstOrDefault();

            return pickList;
        }

        public string CheckCTWTPickListChangeStatus(ChangeCTWTSchedulePickListStatusDTO pickListStatus)
        {
            var _curPickListStatus = _ctwtSchedulePickListProcessingStageRepo.TableAsNoTracking
                .Where(x => x.Id == pickListStatus.Id).FirstOrDefault();

            if (_curPickListStatus.IsCompleted == pickListStatus.IsCompleted)
            {
                return "Status unchanged.";
            }

            return "";
        }

        public CTWTSchedulePickListStagesDTO ChangeCTWTSchedulePickListStatus(ChangeCTWTSchedulePickListStatusDTO pickListStatus, out bool isAllComplete)
        {
            Guid userId = GetUserId(pickListStatus.PassCode);
            isAllComplete = false;

            var _curPickListStatus = _ctwtSchedulePickListProcessingStageRepo.GetAllQueryable()
                .Where(x => x.Id == pickListStatus.Id).FirstOrDefault();
            _curPickListStatus.IsCompleted = pickListStatus.IsCompleted;
            _curPickListStatus.ModifiedBy = userId;
            _curPickListStatus.ModifiedDate = DateTime.Now;
            _ctwtSchedulePickListProcessingStageRepo.Update(_curPickListStatus); // Update isCompleted status.

            // Insert to ProcessSheetSubSchedulePicklistProcessingStageLog table.
            var _ctwtSchedulePickListStageLog = new ProcessSheetCTWTSchedulePicklistProcessingStageLog
            {
                Id = Guid.NewGuid(),
                CreatedBy = userId,
                ModifiedDate = DateTime.Now,
                IsCompleted = pickListStatus.IsCompleted,
                ProcessSheetCTWTSchedulePicklistProcessingStageId = _curPickListStatus.Id
            };
            _ctwtSchedulePickListProcessingStageLogRepo.Insert(_ctwtSchedulePickListStageLog);

            // check if all processes are complete 
            var allCTWTScheduleStatusComplete = _ctwtSchedulePickListRepo.TableAsNoTracking
                   .Join(_ctwtSchedulePickListProcessingStageRepo.TableAsNoTracking, pl => pl.Id, ps => ps.ProcessSheetCTWTSchedulePicklistId, (pl, ps) => new { pl, ps })
                   .Where(x => x.pl.ProjectSheetId == pickListStatus.ProjectSheetId && !x.ps.IsCompleted
                    && x.ps.Id != pickListStatus.Id && x.ps.CTWTScheduleProcessingStageId == pickListStatus.CTWTScheduleProcessingStageId)
                   .Select(y => y.ps)
                   .ToList();

            if (allCTWTScheduleStatusComplete.Count == 0)
            {
                // Check and update ProcessSheetCTWTScheduleProcessingStageStatus table.
                UpdateCTWTScheduleProcessingStage(pickListStatus, userId);
                isAllComplete = true;

                if (pickListStatus.IsCompleted)
                {
                    _processSheetMaterialsService.UpdateMaterialsProcessingStage(pickListStatus.ProjectSheetId, userId, AppConstants.CTWTStageCP, false);
                }
                else
                {
                    _processSheetMaterialsService.UpdateMaterialsProcessingStage(pickListStatus.ProjectSheetId, userId, AppConstants.CTWTStageCP, true);
                }
            }

            _unitOfWork.Commit();

            return new CTWTSchedulePickListStagesDTO
            {
                Id = pickListStatus.Id,
                IsCompleted = pickListStatus.IsCompleted,
                CTWTScheduleProcessingStageId = pickListStatus.CTWTScheduleProcessingStageId,
                CTWTScheduleProcessingStageName = pickListStatus.CTWTScheduleProcessingStageName
            };
        }

        private void UpdateCTWTScheduleProcessingStage(ChangeCTWTSchedulePickListStatusDTO pickListStatus, Guid userId)
        {
            var _ctwtScheduleProcessingStage = _ctwtScheduleProcessingStageRepo.GetAllQueryable()
                .Where(x => x.ProjectSheetId == pickListStatus.ProjectSheetId && x.CTWTScheduleProcessingStageId == pickListStatus.CTWTScheduleProcessingStageId)
                .FirstOrDefault();
            if (_ctwtScheduleProcessingStage == null && pickListStatus.IsCompleted)
            {
                var objSSProcessingStage = new ProcessSheetCTWTScheduleProcessingStageStatus
                {
                    Id = Guid.NewGuid(),
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    ProjectSheetId = pickListStatus.ProjectSheetId,
                    CTWTScheduleProcessingStageId = pickListStatus.CTWTScheduleProcessingStageId
                };
                _ctwtScheduleProcessingStageRepo.Insert(objSSProcessingStage);
            }
            else if (_ctwtScheduleProcessingStage != null && !pickListStatus.IsCompleted)
            {
                _ctwtScheduleProcessingStageRepo.Delete(_ctwtScheduleProcessingStage);
            }
            else
            {
                _ctwtScheduleProcessingStage.ModifiedBy = userId;
                _ctwtScheduleProcessingStage.ModifiedDate = DateTime.Now;
                _ctwtScheduleProcessingStageRepo.Update(_ctwtScheduleProcessingStage);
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
        #endregion
    }
}
