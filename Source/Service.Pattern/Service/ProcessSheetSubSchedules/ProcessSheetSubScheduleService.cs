using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Enum;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Pattern.Infrastructure.Core;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;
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
        private readonly IProjectSheetScheduleRepository _projectSheetScheduleRepository;
        private readonly IStoredProcedureRepository _storeProcedureRepository;
        private readonly IProcessSheetSubSchedulesRepository _processSheetSubSchedulesRepo;
        private readonly ISubScheduleProcessingStageRepository _subScheduleStageRepo;
        private readonly IProcessSheetSubScheduleProcessingStageStatusRepository _subScheduleProcessingStageRepo;
        private readonly IProcessSheetSubSchedulePicklistRepository _subSchedulePickListRepo;
        private readonly IProcessSheetSubSchedulePicklistProcessingStageRepository _subSchedulePickListProcessingStageRepo;
        private readonly IProcessSheetSubSchedulePicklistProcessingStageLogRepository _subSchedulePickListProcessingStageLogRepo;

        public ProcessSheetSubScheduleService(
            IAuthenticationHelper authenticationHelper,
            IUnitOfWorkAsync unitOfWork,
            IStoredProcedureRepository storedProcedureRepository,
            IProcessSheetSubSchedulesRepository processSheetSubSchedulesRepo,
            IProjectSheetScheduleRepository projectSheetScheduleRepository,
            ISubScheduleProcessingStageRepository subScheduleStageRepo,
            IProjectSheetRepository projectSheetRepository,
            IProcessSheetSubScheduleProcessingStageStatusRepository subScheduleProcessingStageRepo,
            IProcessSheetSubSchedulePicklistRepository subSchedulePickListRepo,
            IProcessSheetSubSchedulePicklistProcessingStageRepository subSchedulePickListProcessingStageRepo,
            IProcessSheetSubSchedulePicklistProcessingStageLogRepository subSchedulePickListProcessingStageLogRepo
            )
        {
            _authenticationHelper = authenticationHelper;
            _unitOfWork = unitOfWork;
            _storeProcedureRepository = storedProcedureRepository;
            _processSheetSubSchedulesRepo = processSheetSubSchedulesRepo;
            _projectSheetScheduleRepository = projectSheetScheduleRepository;
            _subScheduleStageRepo = subScheduleStageRepo;
            _projectSheetRepository = projectSheetRepository;
            _subScheduleProcessingStageRepo = subScheduleProcessingStageRepo;
            _subSchedulePickListRepo = subSchedulePickListRepo;
            _subSchedulePickListProcessingStageRepo = subSchedulePickListProcessingStageRepo;
            _subSchedulePickListProcessingStageLogRepo = subSchedulePickListProcessingStageLogRepo;
        }
        #endregion

        #region SubSchedule Services
        public bool SyncProjectSheetWithSubScheduleProcess()
        {
            try
            {
                var _lstProjectSheet = _storeProcedureRepository.QueueSubScheduleData();
                var _lstSubSchedules = _processSheetSubSchedulesRepo.GetAllQueryable().ToList();
                foreach (ProcessSheetSubSchedules subSchedule in from ps in _lstProjectSheet
                                                                 where !_lstSubSchedules.Any(x => x.ProjectSheetId == ps)
                                                                 let subSchedule = new ProcessSheetSubSchedules
                                                                 {
                                                                     Id = Guid.NewGuid(),
                                                                     ProjectSheetId = ps,
                                                                     CreatedBy = _authenticationHelper.LoggedInUserID,
                                                                     CreatedDate = DateTime.Now,
                                                                     ScheduledDate = DateTime.Now,
                                                                     IsDisplayed = true
                                                                 }
                                                                 select subSchedule)
                {
                    _processSheetSubSchedulesRepo.Insert(subSchedule);
                }

                _unitOfWork.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public List<ProcessSheetSubSchedulesDTO> GetSubSchedules()
        {
            var _lstSubSchedules = _storeProcedureRepository.GetSubSchedules();
            var _lstSubSchedulesStages = _subScheduleStageRepo.GetAllQueryable().Where(x => x.IsActive == true)
                .Select(y => new SubSchedulesProcessingStagesDTO
                {
                    Id = y.Id,
                    Name = y.Name,
                    OrderNumber = y.SequenceNumber,
                    Color = "",
                    Status = ""
                })
                .OrderBy(o => o.OrderNumber)
                .ToList();
            foreach (ProcessSheetSubSchedulesDTO ss in _lstSubSchedules)
            {
                var subScheduleStatusComplete = _subSchedulePickListRepo.GetAllQueryable()
                    .Join(_subSchedulePickListProcessingStageRepo.GetAllQueryable(), pl => pl.Id, ps => ps.ProcessSheetSubSchedulePicklistId, (pl, ps) => new { pl, ps })
                    .Where(x => x.pl.ProjectSheetId == ss.ProjectSheetId)
                    .Select(y => new SubSchedulePickListStagesDTO
                    {
                        IsCompleted = y.ps.IsCompleted,
                        SubScheduleProcessingStageId = y.ps.SubScheduleProcessingStageId
                    })
                    .ToList();

                foreach (var stage in _lstSubSchedulesStages)
                {
                    if (subScheduleStatusComplete.Where(y => y.SubScheduleProcessingStageId == stage.Id).All(x => x.IsCompleted == true))
                    {
                        stage.Color = "Green";
                        stage.Status = "Complete";
                    }
                    else
                    {
                        stage.Color = "Light Grey";
                        stage.Status = "Inprocess";
                    }
                    ss.Stages.Add(stage);
                }
            }
            return _lstSubSchedules;
        }

        public ProcessSheetSubSchedulePickListDTO GetSubSchedulePicklistByProjectSheet(Guid projectSheetId)
        {
            var processSubSchedule = _processSheetSubSchedulesRepo.GetAllQueryable().Where(x => x.ProjectSheetId == projectSheetId).FirstOrDefault();
            if (processSubSchedule == null)
            {
                return null;
            }
            var processPickList = _subSchedulePickListRepo.GetAllQueryable().Where(x => x.ProjectSheetId == projectSheetId).ToList();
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

        public SubSchedulePickListStagesDTO ChangeSubSchedulePickListStatus(ChangeSubSchedulePickListStatusDTO pickListStatus)
        {
            var _curPickListStatus = _subSchedulePickListProcessingStageRepo.GetAllQueryable().Where(x => x.Id == pickListStatus.Id).FirstOrDefault();
            _curPickListStatus.IsCompleted = pickListStatus.IsCompleted;
            _curPickListStatus.ModifiedBy = _authenticationHelper.LoggedInUserID;
            _curPickListStatus.ModifiedDate = DateTime.Now;
            _subSchedulePickListProcessingStageRepo.Update(_curPickListStatus); // Update isCompleted status.

            // Insert to ProcessSheetSubSchedulePicklistProcessingStageLog table.
            var _subSchedulePickListStageLog = new ProcessSheetSubSchedulePicklistProcessingStageLog
            {
                Id = Guid.NewGuid(),
                CreatedBy = _authenticationHelper.LoggedInUserID,
                ModifiedDate = DateTime.Now,
                IsCompleted = pickListStatus.IsCompleted,
                ProcessSheetSubSchedulePicklistProcessingStageId = _curPickListStatus.Id
            };
            _subSchedulePickListProcessingStageLogRepo.Insert(_subSchedulePickListStageLog);

            // Check and update ProcessSheetSubScheduleProcessingStageStatus table.
            var _subScheduleProcessingStage = _subScheduleProcessingStageRepo.GetAllQueryable()
                .Where(x => x.ProjectSheetId == pickListStatus.ProjectSheetId && x.SubScheduleProcessingStageId == pickListStatus.SubScheduleProcessingStageId)
                .FirstOrDefault();
            if (_subScheduleProcessingStage == null)
            {
                var objSSProcessingStage = new ProcessSheetSubScheduleProcessingStageStatus
                {
                    Id = Guid.NewGuid(),
                    CreatedBy = _authenticationHelper.LoggedInUserID,
                    CreatedDate = DateTime.Now,
                    ProjectSheetId = pickListStatus.ProjectSheetId,
                    SubScheduleProcessingStageId = pickListStatus.SubScheduleProcessingStageId
                };
                _subScheduleProcessingStageRepo.Insert(objSSProcessingStage);
            }
            else
            {
                _subScheduleProcessingStage.ModifiedBy = _authenticationHelper.LoggedInUserID;
                _subScheduleProcessingStage.ModifiedDate = DateTime.Now;
                _subScheduleProcessingStageRepo.Update(_subScheduleProcessingStage);
            }

            _unitOfWork.SaveChanges(); // Save to update IsCompleted field.

            // check if all processes are complete and update ProjectSheet & ProcessSheetSubSchedules tables if true
            var subScheduleStatusComplete = _subSchedulePickListRepo.GetAllQueryable()
                   .Join(_subSchedulePickListProcessingStageRepo.GetAllQueryable(), pl => pl.Id, ps => ps.ProcessSheetSubSchedulePicklistId, (pl, ps) => new { pl, ps })
                   .Where(x => x.pl.ProjectSheetId == pickListStatus.ProjectSheetId && x.ps.IsCompleted == false)
                   .Select(y => y.ps)
                   .ToList();
            if (subScheduleStatusComplete.Count == 0)
            {
                var processSheetSubSchedule = _processSheetSubSchedulesRepo.GetAllQueryable()
                    .Where(x => x.ProjectSheetId == pickListStatus.ProjectSheetId)
                    .FirstOrDefault();
                processSheetSubSchedule.IsDisplayed = false;
                processSheetSubSchedule.ModifiedBy = _authenticationHelper.LoggedInUserID;
                processSheetSubSchedule.ModifiedDate = DateTime.Now;
                _processSheetSubSchedulesRepo.Update(processSheetSubSchedule);

                var projectSheet = _projectSheetScheduleRepository.GetAllQueryable()
                    .Where(x => x.ProjectSheetId == pickListStatus.ProjectSheetId)
                    .FirstOrDefault();
                projectSheet.IsDisplayed = true;
                projectSheet.ModifiedBy = _authenticationHelper.LoggedInUserID;
                projectSheet.ModifiedDate = DateTime.Now;
                _projectSheetScheduleRepository.Update(projectSheet);
            }

            _unitOfWork.SaveChanges();

            return new SubSchedulePickListStagesDTO
            {
                Id = pickListStatus.Id,
                IsCompleted = pickListStatus.IsCompleted,
                IsRequired = pickListStatus.IsRequired,
                SubScheduleProcessingStageId = pickListStatus.SubScheduleProcessingStageId,
                SubScheduleProcessingStageName = pickListStatus.SubScheduleProcessingStageName
            };
        }

        public string CheckPickListChangeStatus(ChangeSubSchedulePickListStatusDTO pickListStatus)
        {
            var _curPickListStatus = _subSchedulePickListProcessingStageRepo.GetAllQueryable()
                .Where(x => x.Id == pickListStatus.Id).FirstOrDefault();
            if (_curPickListStatus.IsCompleted == pickListStatus.IsCompleted)
            {
                return "Change the status first.";
            }
            if (pickListStatus.IsCompleted && !_curPickListStatus.IsRequired)
            {
                return $"You cannot complete the {pickListStatus.SubScheduleProcessingStageName} process as its not required.";
            }
            if (pickListStatus.SubScheduleProcessingStageName.Trim().ToLower() == "paint" && pickListStatus.IsCompleted)
            {
                var wldStatus = _subSchedulePickListRepo.GetAllQueryable()
                    .Join(_subSchedulePickListProcessingStageRepo.GetAllQueryable(), pl => pl.Id, ps => ps.ProcessSheetSubSchedulePicklistId, (pl, ps) => new { pl, ps })
                    .Join(_subScheduleStageRepo.GetAllQueryable(), xps => xps.ps.SubScheduleProcessingStageId, s => s.Id, (xps, s) => new { xps, s })
                    .Where(y => y.s.Name.Trim().ToLower() == "weld" && y.xps.pl.Id == _curPickListStatus.ProcessSheetSubSchedulePicklistId)
                    .Select(z => z.xps.ps)
                    .FirstOrDefault();
                if (wldStatus.IsRequired && !wldStatus.IsCompleted)
                {
                    return "Please complete the weld process first.";
                }
            }
            //if (pickListStatus.SubScheduleProcessingStageName.Trim().ToLower() == "weld" && !pickListStatus.IsCompleted)
            //{
            //    var pntStatus = _subSchedulePickListRepo.GetAllQueryable()
            //        .Join(_subSchedulePickListProcessingStageRepo.GetAllQueryable(), pl => pl.Id, ps => ps.ProcessSheetSubSchedulePicklistId, (pl, ps) => new { pl, ps })
            //        .Join(_subScheduleStageRepo.GetAllQueryable(), xps => xps.ps.SubScheduleProcessingStageId, s => s.Id, (xps, s) => new { xps, s })
            //        .Where(y => y.s.Name.Trim().ToLower() == "paint" && y.xps.pl.Id == _curPickListStatus.ProcessSheetSubSchedulePicklistId)
            //        .Select(z => z.xps.ps)
            //        .FirstOrDefault();
            //    if (pntStatus.IsRequired && pntStatus.IsCompleted)
            //    {
            //        return "Please complete the weld process first.";
            //    }
            //}
            return "";
        }

        private ProcessSheetSubSchedulePickListDTO GetSubSchedulePickList(Guid projectSheetId)
        {
            var pickList = _projectSheetRepository.GetAllQueryable()
                .GroupJoin(_subSchedulePickListRepo.GetAllQueryable(), ps => ps.Id, sp => sp.ProjectSheetId, (ps, sp) => new { ps, sp })
                .Where(y => y.ps.Id == projectSheetId)
                .Select(x => new ProcessSheetSubSchedulePickListDTO
                {
                    ProjectSheet = new GetProjectSheetPickListDTO
                    {
                        Id = x.ps.Id,
                        ProjectNumber = x.ps.ProjectNumber,
                        SequenceNumber = x.ps.SequenceNumber,
                        SerialNumber = x.ps.SerialNumber
                    },
                    PickList = x.sp.Select(pp => new SubSchedulePickListDTO
                    {
                        Id = pp.Id,
                        Description = pp.Description,
                        PartNumber = pp.PartNumber
                    }).ToList()
                }).FirstOrDefault();

            foreach (SubSchedulePickListDTO item in pickList.PickList)
            {
                var pickListStage = _subSchedulePickListProcessingStageRepo.GetAllQueryable()
                    .Join(_subScheduleStageRepo.GetAllQueryable(), pl => pl.SubScheduleProcessingStageId, s => s.Id, (pl, s) => new { pl, s })
                    .Where(x => x.pl.ProcessSheetSubSchedulePicklistId == item.Id)
                    .Select(y => new SubSchedulePickListStagesDTO
                    {
                        Id = y.pl.Id,
                        IsCompleted = y.pl.IsCompleted,
                        IsRequired = y.pl.IsRequired,
                        SubScheduleProcessingStageId = y.s.Id,
                        SubScheduleProcessingStageName = y.s.Name
                    }).ToList();

                item.Stages = pickListStage;
            }

            return pickList;
        }

        private bool SavePickListItems(Guid projectSheetId)
        {
            try
            {
                string projectNumber = _processSheetSubSchedulesRepo.GetAllQueryable()
                        .Join(_projectSheetRepository.GetAllQueryable(), sub => sub.ProjectSheetId, ps => ps.Id, (sub, ps) => new { sub, ps })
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
                            CreatedBy = _authenticationHelper.LoggedInUserID,
                            CreatedDate = DateTime.Now,
                            ProjectSheetId = projectSheetId,
                            PartNumber = item.Item,
                            Description = item.Description
                        };
                        switch (Enum.Parse(typeof(ItemPartServiceCodeEnum), item.ItemType, true))
                        {
                            case ItemPartServiceCodeEnum.WLD:
                                _objPickList.ColorOption = "BLACK";
                                _subSchedulePickListRepo.Insert(_objPickList);
                                SavePickListProcessingStage(_objPickList.Id, true, true);
                                break;
                            case ItemPartServiceCodeEnum.PNT:
                                var variantOption = _storeProcedureRepository.GetVariantOptionByProjectSheet(projectNumber)
                                    .Where(x => x.ProductFeature.Trim().ToLower() == "pain").FirstOrDefault();
                                _objPickList.ColorOption = variantOption == null ? "GREEN" : variantOption.OptionDescription.Trim();
                                _subSchedulePickListRepo.Insert(_objPickList);
                                SavePickListProcessingStage(_objPickList.Id, false, true);
                                break;
                        }
                    }

                    _unitOfWork.SaveChanges();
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
            var subScheduleProcessingStage = _subScheduleStageRepo.GetAllQueryable().ToList();
            foreach (SubScheduleProcessingStage stage in subScheduleProcessingStage)
            {
                ProcessSheetSubSchedulePicklistProcessingStage _objPickListStage = new ProcessSheetSubSchedulePicklistProcessingStage
                {
                    Id = Guid.NewGuid(),
                    ProcessSheetSubSchedulePicklistId = pickListId,
                    CreatedBy = _authenticationHelper.LoggedInUserID,
                    CreatedDate = DateTime.Now,
                    SubScheduleProcessingStageId = stage.Id
                };
                if (stage.Name.Trim().ToLower() == "weld")
                {
                    _objPickListStage.IsRequired = isWeldRequired;
                    _objPickListStage.IsCompleted = isWeldRequired ? false : true;
                }
                else if (stage.Name.Trim().ToLower() == "paint")
                {
                    _objPickListStage.IsRequired = isPaintRequired;
                    _objPickListStage.IsCompleted = false;
                }
                _subSchedulePickListProcessingStageRepo.Insert(_objPickListStage);
            }
        }

        #endregion
    }
}
