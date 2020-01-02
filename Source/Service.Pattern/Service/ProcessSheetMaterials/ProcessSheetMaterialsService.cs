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
    public class ProcessSheetMaterialsService : IProcessSheetMaterialsService
    {
        #region Initialization
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IStoredProcedureRepository _storeProcedureRepository;
        private readonly IProcessSheetMaterialsRepository _processSheetMaterialsRepo;
        private readonly IMaterialsProcessingStageRepository _materialsStageRepo;
        private readonly IProcessSheetMaterialsProcessingStageStatusRepository _materialsProcessingStageStatusRepo;
        private readonly IProcessSheetMaterialsProcessingStageRepository _materialsProcessingStageRepo;
        private readonly IProcessSheetMaterialsProcessingStageLogRepository _materialsProcessingStageLogRepo;
        private readonly IUserManagementService _userManagementService;
        private readonly ICommonService _commonService;
        private readonly IProjectSheetScheduleService _projectSheetScheduleService;

        public ProcessSheetMaterialsService(
            IAuthenticationHelper authenticationHelper,
            IUnitOfWorkAsync unitOfWork,
            IStoredProcedureRepository storeProcedureRepository,
            IProcessSheetMaterialsRepository processSheetMaterialsRepo,
            IMaterialsProcessingStageRepository materialsStageRepo,
            IProcessSheetMaterialsProcessingStageStatusRepository materialsProcessingStageStatusRepo,
            IProcessSheetMaterialsProcessingStageRepository materialsProcessingStageRepo,
            IProcessSheetMaterialsProcessingStageLogRepository materialsProcessingStageLogRepo,
            IUserManagementService userManagementService,
            IProjectSheetScheduleService projectSheetScheduleService,
            ICommonService commonService)
        {
            _authenticationHelper = authenticationHelper;
            _unitOfWork = unitOfWork;
            _storeProcedureRepository = storeProcedureRepository;
            _processSheetMaterialsRepo = processSheetMaterialsRepo;
            _materialsStageRepo = materialsStageRepo;
            _materialsProcessingStageStatusRepo = materialsProcessingStageStatusRepo;
            _materialsProcessingStageRepo = materialsProcessingStageRepo;
            _materialsProcessingStageLogRepo = materialsProcessingStageLogRepo;
            _userManagementService = userManagementService;
            _commonService = commonService;
            _projectSheetScheduleService = projectSheetScheduleService;
        }

        #endregion

        #region Materials Services
        public bool SyncProjectSheetWithMaterials(bool suppressUnitOfWork = false)
        {
            try
            {
                Guid userId = GetUserId();
                List<GetMaterialsDTO> _lstProjectSheet = _storeProcedureRepository.QueueMaterialsData();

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

                foreach (ProcessSheetMaterials materials in from ps in _lstProjectSheet
                                                            let materials = new ProcessSheetMaterials
                                                            {
                                                                Id = Guid.NewGuid(),
                                                                ProjectSheetId = ps.Id,
                                                                CreatedBy = userId,
                                                                CreatedDate = DateTime.Now,
                                                                ScheduledDate = DateTime.Now,
                                                                IsDisplayed = true
                                                            }
                                                            select materials)
                {
                    _processSheetMaterialsRepo.Insert(materials);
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

        public List<ProcessSheetMaterialsDTO> GetMaterials()
        {
            var _lstMaterials = _storeProcedureRepository.GetMaterials();

            foreach (var item in _lstMaterials)
            {
                IQueryable<MaterialsProcessingStage> _materialStages;

                if (item.ClassLine.Trim().ToLower() == AppConstants.HVLine)
                {
                    _materialStages = _materialsStageRepo.TableAsNoTracking.Where(x => x.IsActive == true);
                }
                else
                {
                    _materialStages = _materialsStageRepo.TableAsNoTracking.Where(x => x.IsActive == true && x.Caption.Trim() != AppConstants.CTWTStageCP);
                }

                item.Stages = _materialStages
               .GroupJoin(_materialsProcessingStageStatusRepo.TableAsNoTracking, ss => ss.Id, sp => sp.MaterialsProcessingStageId,
               (ss, sp) => new { ss, sp = sp.Where(o => o.ProjectSheetId == item.ProjectSheetId).FirstOrDefault() })
               .Select(y => new MaterialsProcessingStagesDTO
               {
                   Id = y.ss.Id,
                   Name = y.ss.Caption,
                   OrderNumber = y.ss.SequenceNumber,
                   Color = y.sp == null ? "" : AppConstants.StatusCompleteClass,
                   Status = y.sp == null ? AppConstants.StatusInProcess : AppConstants.StatusComplete
               }).OrderBy(z => z.OrderNumber).ToList();
            }

            return _lstMaterials;
        }

        public List<Guid> RemoveCompletedProjectNumbersFromMaterials()
        {
            var userId = GetUserId();
            var _lstMaterials = _storeProcedureRepository.GetMaterials();

            var _completedHVlineMaterialList = _lstMaterials
                .Join(_materialsProcessingStageStatusRepo.TableAsNoTracking, m => m.ProjectSheetId, psm => psm.ProjectSheetId, (m, psm) => new { m, psm })
                .Join(_materialsStageRepo.TableAsNoTracking, xmps => xmps.psm.MaterialsProcessingStageId, ms => ms.Id, (xmps, ms) => new { xmps, ms })
                .Where(x => x.xmps.m.ClassLine.Trim().ToLower() == AppConstants.HVLine)
                .GroupBy(a => a.xmps.psm.ProjectSheetId)
                .Where(grp => grp.Count() == (_materialsStageRepo.TableAsNoTracking.Count()))
                .Select(res => res.FirstOrDefault().xmps.psm);

            var _completedOtherlinesMaterialList = _lstMaterials
               .Join(_materialsProcessingStageStatusRepo.TableAsNoTracking, m => m.ProjectSheetId, psm => psm.ProjectSheetId, (m, psm) => new { m, psm })
               .Join(_materialsStageRepo.TableAsNoTracking, xmps => xmps.psm.MaterialsProcessingStageId, ms => ms.Id, (xmps, ms) => new { xmps, ms })
               .Where(x => x.xmps.m.ClassLine.Trim().ToLower() != AppConstants.HVLine)
               .GroupBy(a => a.xmps.psm.ProjectSheetId)
               .Where(grp => grp.Count() == (_materialsStageRepo.TableAsNoTracking.Count()) - 1)
               .Select(res => res.FirstOrDefault().xmps.psm);

            var allCompletedMaterialList = _completedHVlineMaterialList.Concat(_completedOtherlinesMaterialList)
                .Join(_processSheetMaterialsRepo.GetAllQueryable(), com => com.ProjectSheetId, pm => pm.ProjectSheetId, (com, pm) => new { com, pm })
                .Distinct()
                .Select(x => x.pm).ToList();

            allCompletedMaterialList.ForEach(row =>
            {
                row.IsDisplayed = false;
                row.ModifiedBy = userId;
                row.ModifiedDate = DateTime.Now;
                _processSheetMaterialsRepo.Update(row);
            });

            _unitOfWork.Commit();

            return allCompletedMaterialList.Select(x => x.ProjectSheetId).ToList();
        }

        public void UpdateMaterialsProcessingStage(Guid projectSheetId, Guid userId, string stageName, bool isDelete)
        {
            var materialsStage = _materialsStageRepo.GetAllQueryable()
                .Where(x => x.Caption.Trim().ToLower() == stageName.ToLower()).FirstOrDefault();
            var materialsProcessingStageStatus = _materialsProcessingStageStatusRepo.GetAllQueryable()
                .Where(x => x.ProjectSheetId == projectSheetId && x.MaterialsProcessingStageId == materialsStage.Id)
                .FirstOrDefault();

            if (materialsProcessingStageStatus == null && !isDelete)
            {
                ProcessSheetMaterialsProcessingStageStatus _materialsProcessingStageStatus = new ProcessSheetMaterialsProcessingStageStatus
                {
                    Id = Guid.NewGuid(),
                    ProjectSheetId = projectSheetId,
                    MaterialsProcessingStageId = materialsStage.Id,
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now
                };
                _materialsProcessingStageStatusRepo.Insert(_materialsProcessingStageStatus);
            }
            else
            {
                if (materialsProcessingStageStatus != null && isDelete)
                {
                    _materialsProcessingStageStatusRepo.Delete(materialsProcessingStageStatus);
                }
            }
        }

        public string CheckMaterialsChangeStatus(MaterialsProcessStageDTO materialStatus)
        {
            var _curMaterialsStatus = _materialsProcessingStageRepo.TableAsNoTracking
                .Where(x => x.Id == materialStatus.Id).FirstOrDefault();

            if (_curMaterialsStatus.IsCompleted == materialStatus.IsCompleted)
            {
                return "Status unchanged.";
            }

            return "";
        }

        public MaterialsProcessStageDTO GetMaterialStageStatus(MaterialsProcessStageDTO materialStatus)
        {
            var _materialsProcessStage = _materialsProcessingStageRepo.GetAllQueryable()
                .Where(x => x.MaterialsProcessingStageId == materialStatus.MaterialsProcessingStageId && x.ProjectSheetId == materialStatus.ProjectSheetId)
                .FirstOrDefault();

            if (_materialsProcessStage == null)
            {
                var userId = GetUserId();
                _materialsProcessStage = new ProcessSheetMaterialsProcessingStage
                {
                    Id = Guid.NewGuid(),
                    ProjectSheetId = materialStatus.ProjectSheetId,
                    MaterialsProcessingStageId = materialStatus.MaterialsProcessingStageId,
                    IsCompleted = false,
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now
                };

                _materialsProcessingStageRepo.Insert(_materialsProcessStage);
                _unitOfWork.Commit();
            }

            materialStatus.Id = _materialsProcessStage.Id;
            materialStatus.IsCompleted = _materialsProcessStage.IsCompleted;

            return materialStatus;
        }

        public MaterialsProcessStageDTO UpdateMaterialsProcessingStage(MaterialsProcessStageDTO materialStatus)
        {
            var userId = GetUserId(materialStatus.Passcode);
            var _materialsProcessingStage = _materialsProcessingStageRepo.GetAllQueryable()
                .Where(x => x.ProjectSheetId == materialStatus.ProjectSheetId && x.MaterialsProcessingStageId == materialStatus.MaterialsProcessingStageId)
                .FirstOrDefault();

            if (_materialsProcessingStage == null)
            {
                var _materials = new ProcessSheetMaterialsProcessingStage
                {
                    Id = Guid.NewGuid(),
                    MaterialsProcessingStageId = materialStatus.MaterialsProcessingStageId,
                    ProjectSheetId = materialStatus.ProjectSheetId,
                    CreatedDate = DateTime.Now,
                    CreatedBy = userId,
                    IsCompleted = materialStatus.IsCompleted
                };

                _materialsProcessingStageRepo.Insert(_materials);
            }
            else
            {
                _materialsProcessingStage.ModifiedBy = userId;
                _materialsProcessingStage.ModifiedDate = DateTime.Now;
                _materialsProcessingStage.IsCompleted = materialStatus.IsCompleted;
                _materialsProcessingStageRepo.Update(_materialsProcessingStage);
            }

            // Insert to log
            var _materialsLog = new ProcessSheetMaterialsProcessingStageLog
            {
                Id = Guid.NewGuid(),
                ProcessSheetMaterialsProcessingStageId = materialStatus.Id,
                ModifiedDate = DateTime.Now,
                CreatedBy = userId,
                IsCompleted = materialStatus.IsCompleted
            };
            _materialsProcessingStageLogRepo.Insert(_materialsLog);


            var _materialsProcessingStageStatus = _materialsProcessingStageStatusRepo.GetAllQueryable()
                .Where(x => x.ProjectSheetId == materialStatus.ProjectSheetId && x.MaterialsProcessingStageId == materialStatus.MaterialsProcessingStageId)
                .FirstOrDefault();

            if (_materialsProcessingStageStatus == null && materialStatus.IsCompleted)
            {
                var objMaterialsProcessingStage = new ProcessSheetMaterialsProcessingStageStatus
                {
                    Id = Guid.NewGuid(),
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    ProjectSheetId = materialStatus.ProjectSheetId,
                    MaterialsProcessingStageId = materialStatus.MaterialsProcessingStageId
                };
                _materialsProcessingStageStatusRepo.Insert(objMaterialsProcessingStage);
            }
            else if (_materialsProcessingStageStatus != null && !materialStatus.IsCompleted)
            {
                _materialsProcessingStageStatusRepo.Delete(_materialsProcessingStageStatus);
            }
            else
            {
                _materialsProcessingStageStatus.ModifiedBy = userId;
                _materialsProcessingStageStatus.ModifiedDate = DateTime.Now;
                _materialsProcessingStageStatusRepo.Update(_materialsProcessingStageStatus);
            }

            _unitOfWork.Commit();

            return materialStatus;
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
