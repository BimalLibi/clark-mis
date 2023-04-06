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
using System.Data.Entity.Infrastructure;
using System.Data.Entity;
using LinqToExcel;
using System.Data.Entity.Validation;
using Newtonsoft.Json;
using Service.Pattern.Events;
using Repository.Pattern.Ef6.Repositories;

namespace Service.Pattern.Service
{
    public class ProjectSheetService : IProjectSheetService
    {
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IProjectSheetRepository _projectSheetRepository;
        private readonly IStoredProcedureRepository _storeProcedureRepository;
        private readonly ITruckModelRepository _truckModelRepo;
        private readonly IProjectSheetStationScanLogRepository _projectSheetStationScanLogRepository;
        private readonly IProcessingStageRepository _processStageRepo;
        private readonly IProjectSheetScheduleRepository _projectSheetScheduleRepository;
        private readonly IProductionOrdersStatusRepository _productionOrderStatusRepo;
        private readonly IJobCardRepository _jobcardRepo;
        private readonly IProjectSheetStationScanSnapShotRepository _projectSheetSnapShotRepo;
        private readonly IStationRepository _stationRepo;
        private readonly IProjectSheetStationScanSnapShotRepository _projectSheetStationScanSnapShotRepo;
        private readonly IScanStatusRepository _scanStatusRepo;
        private readonly IMISImportRepository _misImportRepo;
        private readonly IApplicationConfigRepository _applicationConfigRepository;
        private readonly ICommonService _commonService;
        private readonly IProjectSheetQualityModuleRepository _projectSheetQualityModuleRepository;
        private readonly IProjectSheetQualityModuleDetailRepository _projectSheetQualityModuleDetailRepository;
        private readonly IProjectSheetQualityModuleReturnToAdjustCountRepository _projectSheetQualityModuleReturnToAdjustCountRepo;
        private readonly IProjectSheetQualityModuleReturnToAdjustRepository _projectSheetQualityModuleReturnToAdjustRepo;



        public ProjectSheetService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IProjectSheetRepository projectSheetRepository,
            IStoredProcedureRepository storeProcedureRepository,
            ITruckModelRepository truckModelRepo,
            IProjectSheetStationScanLogRepository projectSheetStationScanLogRepository,
            IProcessingStageRepository processStageRepo,
            IProjectSheetScheduleRepository projectSheetScheduleRepository,
            IProductionOrdersStatusRepository productionOrderStatusRepo,
            IJobCardRepository jobcardRepo,
            IProjectSheetStationScanSnapShotRepository projectSheetSnapShotRepo,
            IStationRepository stationRepo,
            IProjectSheetStationScanSnapShotRepository projectSheetStationScanSnapShotRepo,
            IScanStatusRepository scanStatusRepo,
            IMISImportRepository _misImportRepo,
            IApplicationConfigRepository applicationConfigRepository,
            ICommonService commonService
,
            IProjectSheetQualityModuleRepository projectSheetQualityModuleRepository,
            IProjectSheetQualityModuleDetailRepository projectSheetQualityModuleDetailRepository
,
            IProjectSheetQualityModuleReturnToAdjustCountRepository projectSheetQualityModuleReturnToAdjustCountRepo,
            IProjectSheetQualityModuleReturnToAdjustRepository projectSheetQualityModuleReturnToAdjustRepo)
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            this._projectSheetRepository = projectSheetRepository;
            this._storeProcedureRepository = storeProcedureRepository;
            this._truckModelRepo = truckModelRepo;
            this._projectSheetStationScanLogRepository = projectSheetStationScanLogRepository;
            this._processStageRepo = processStageRepo;
            this._projectSheetScheduleRepository = projectSheetScheduleRepository;
            this._productionOrderStatusRepo = productionOrderStatusRepo;
            this._jobcardRepo = jobcardRepo;
            this._projectSheetSnapShotRepo = projectSheetSnapShotRepo;
            this._stationRepo = stationRepo;
            this._projectSheetStationScanSnapShotRepo = projectSheetStationScanSnapShotRepo;
            this._scanStatusRepo = scanStatusRepo;
            this._misImportRepo = _misImportRepo;
            this._applicationConfigRepository = applicationConfigRepository;

            this._commonService = commonService;
            _projectSheetQualityModuleRepository = projectSheetQualityModuleRepository;
            _projectSheetQualityModuleDetailRepository = projectSheetQualityModuleDetailRepository;
            _projectSheetQualityModuleReturnToAdjustCountRepo = projectSheetQualityModuleReturnToAdjustCountRepo;
            _projectSheetQualityModuleReturnToAdjustRepo = projectSheetQualityModuleReturnToAdjustRepo;
        }

        #endregion

        #region ProjectSheet
        public IQueryable<ProjectSheet> GetAllProjectSheet()
        {
            return _projectSheetRepository.TableAsNoTracking;
        }

        public ValidationDTO SetSequenceOrder(Guid id, int sequenceOrder)
        {
            //bool exist = false;
            var result = new ValidationDTO();
            try
            {
                var loggedInUser = _authenticationHelper.LoggedInUserID;
                var objProjectSheet = _projectSheetRepository.GetAllQueryable().Where(q => q.Id == id).FirstOrDefault();
                objProjectSheet.SequenceNumber = sequenceOrder;
                objProjectSheet.ModifiedDate = DateTime.Now;
                objProjectSheet.ModifiedBy = loggedInUser;

                _projectSheetRepository.Update(objProjectSheet);

                if (sequenceOrder == 0)
                {
                    var _projectSchedules = _projectSheetScheduleRepository.GetAllQueryable().FirstOrDefault(x => x.ProjectSheetId == id);
                    if (_projectSchedules != null)
                    {
                        _projectSchedules.IsDisplayed = false;
                        _projectSchedules.ModifiedBy = loggedInUser;
                        _projectSchedules.ModifiedDate = DateTime.Now;
                        _projectSheetScheduleRepository.Update(_projectSchedules);
                    }
                }

                result.Output = _unitOfWork.Commit();
                if (result.Output)
                {
                    List<Guid> ids = new List<Guid>();
                    ids.Add(id);
                    var data = this.GetGoalsByIds(ids);
                    result.Data = JsonConvert.SerializeObject(data);
                    result.Message = "Sequence Number successfully set";
                }

                return result;
            }
            catch (DbUpdateException ex)
            {
                result.Output = false;
                result.Message = "The query cannnot be processed because of error.";
                return result;
            }
        }

        public ProjectSheet GetById(Guid id)
        {
            return _projectSheetRepository.Find(id);
        }

        public bool CheckProjectNumberExist(string barcodeNumber)
        {
            bool exist = false;
            var query = _projectSheetRepository.GetAllQueryable()
                .Where(q => q.BarcodeNumber != null && q.BarcodeNumber == barcodeNumber.Trim() && q.PlannedSetDate.HasValue && q.PlannedOfflineDate.HasValue)
                .ToList();

            if (query.Count > 0)
            {
                exist = true;
            }

            return exist;
        }

        public ValidationDTO Create(ProjectSheet entity)
        {
            var result = new ValidationDTO();
            try
            {
                result = ValidateProjectSheetModel(entity);
                if (result.Output)
                {
                    var loggedInUser = _authenticationHelper.LoggedInUserID;
                    entity.Id = Guid.NewGuid();
                    entity.CreatedBy = loggedInUser;
                    entity.CreatedDate = DateTime.Now;
                    entity.ModifiedDate = DateTime.Now;
                    entity.ModifiedBy = loggedInUser;

                    _projectSheetRepository.Insert(entity);

                    result.Output = _unitOfWork.Commit();
                    result.Message = "Projectsheet Successfully Created";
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

        public ValidationDTO CreateProjectSheet(List<ProjectImported> entity)//Project Create Imported from ban
        {
            var result = new ValidationDTO();
            try
            {
                List<string> _notImportedProject = new List<string>();
                //var sequencNumber = _projectSheetRepository.GetAllQueryable().Max(x => x.SequenceNumber) + 1;
                var loggedInUser = _authenticationHelper.LoggedInUserID;
                foreach (var item in entity)
                {
                    var _project = new ProjectSheet();
                    var _truckModelId = _truckModelRepo.GetAllQueryable().Where(x => x.Name.ToLower().Trim() == item.TruckModel.Trim().ToLower()).OrderByDescending(t => t.CreatedDate);
                    if (_truckModelId.Any())
                    {
                        _project.ProjectNumber = item.ProjectNumber;
                        _project.SequenceNumber = 0;
                        _project.SerialNumber = item.SRNumber;
                        _project.TruckModelId = _truckModelId.FirstOrDefault().Id;
                        _project.EstimatedCost = item.CostPrice.HasValue ? Math.Round(decimal.Parse(item.CostPrice.Value.ToString()), 2) : 0.00m;
                        _project.PlannedSetDate = null;//item.PlannedStartDate;
                        _project.PlannedOfflineDate = null; //item.PlannedFinishedDate;
                        _project.PromiseDate = item.PromiseDate;
                        _project.BarcodeNumber = SetBarcodeNumber(item.ProjectNumber, _truckModelId.FirstOrDefault().TruckModelCategory.Name);
                        _project.Id = Guid.NewGuid();
                        _project.CreatedBy = loggedInUser;
                        _project.SOLDFS = !string.IsNullOrEmpty(item.SOLD_FS) ? item.SOLD_FS.Trim() : string.Empty;
                        _project.CreatedDate = DateTime.Now;
                        _project.ModifiedDate = DateTime.Now;
                        _project.ModifiedBy = loggedInUser;
                        _projectSheetRepository.Insert(_project);

                        result.Output = _unitOfWork.Commit();
                        if (!result.Output)
                        {
                            _notImportedProject.Add(item.ProjectNumber);
                        }
                    }
                    else
                    {
                        _notImportedProject.Add(string.Format("Truck Model : {0} not found for the project : {1}", item.TruckModel, item.ProjectNumber));
                    }
                }

                if (_notImportedProject.Count > 0)
                {
                    result.Output = false;
                    result.Message = string.Format("Unable to import the following projects: {0}", string.Join(",", _notImportedProject));
                }
                else
                {
                    result.Output = true;
                    result.Message = "Projectsheet successfully imported";
                }

                return result;
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                foreach (var eve in ex.EntityValidationErrors)
                {
                    foreach (var ve in eve.ValidationErrors)
                    {
                        var a = ve.PropertyName;
                        var b = ve.ErrorMessage;
                    }
                }
                // _unitOfWork.Rollback();
                result.Output = false;
                result.Message = ex.Message;
                return result;
            }
            catch (Exception ex)
            {
                result.Output = false;
                result.Message = ex.Message;
                return result;
            }
        }


        public ValidationDTO DeleteProjectSheet(List<ProjectImported> entity)
        {
            var result = new ValidationDTO();
            try
            {
                List<string> _notDeletedProject = new List<string>();
                foreach (var item in entity)
                {
                    var deleteMISImportProjectEvent = new DeleteMISImportProjectEvent()
                    {
                        ProjectNumber = item.ProjectNumber
                    };
                    _unitOfWork.AddEvent(deleteMISImportProjectEvent);
                    result.Output = _unitOfWork.Commit();
                    if (!result.Output)
                    {
                        _notDeletedProject.Add(item.ProjectNumber);
                    }
                }

                if (_notDeletedProject.Count > 0)
                {
                    result.Output = false;
                    result.Message = string.Format("Unable to delete the following projects: {0}", string.Join(",", _notDeletedProject));
                }
                else
                {
                    result.Output = true;
                    result.Message = "Projectsheet successfully deleted";
                }

                return result;
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                foreach (var eve in ex.EntityValidationErrors)
                {
                    foreach (var ve in eve.ValidationErrors)
                    {
                        var a = ve.PropertyName;
                        var b = ve.ErrorMessage;
                    }
                }
                // _unitOfWork.Rollback();
                result.Output = false;
                result.Message = ex.Message;
                return result;
            }
            catch (Exception ex)
            {
                result.Output = false;
                result.Message = ex.Message;
                return result;
            }
        }

        public List<ProjectImported> GetProjectFromBAAN(out int totalCount, int displayStart, int take, DateTime? fromDate, DateTime? toDate)
        {
            var rowStart = displayStart + 1;
            var rowEnd = displayStart + take;

            List<string> _importedProjects = _projectSheetRepository.GetAllQueryable().Select(x => x.ProjectNumber).ToList();
            var Projects = _storeProcedureRepository.GetProjectFromBAAN(_importedProjects, out totalCount, rowStart, rowEnd, fromDate, toDate);

            return Projects;
        }

        /// <summary>
        /// previousel project are directly imported from baan but now is imported from MISImporttable
        /// </summary>
        /// <returns></returns>
        public IQueryable<MISImport> GetProjectsFromMISImport()
        {
            var _data = _misImportRepo.TableAsNoTracking.Where(x => !_projectSheetRepository.TableAsNoTracking.Any(c => c.ProjectNumber == x.ProjectNumber));
            return _data;
        }

        public ValidationDTO SyncProjectSheet(Guid projectId)
        {
            var result = new ValidationDTO();
            try
            {

                var projectSheetFromMISDB = _projectSheetRepository.Find(projectId);
                var projectSheetFromBAANDB = _storeProcedureRepository.GetProjectByProjectNumberFromBAAN(projectSheetFromMISDB.ProjectNumber);
                if (projectSheetFromBAANDB == null)
                {
                    result.Output = false;
                    result.Message = String.Format("Project-{0} is not available. in BAAN", projectSheetFromMISDB.ProjectNumber);
                    return result;
                }

                var truckModel = _truckModelRepo.GetAllQueryable().FirstOrDefault((x => x.Name.ToLower().Trim() == projectSheetFromBAANDB.Truck_Model.Trim().ToLower()));
                if (truckModel == null)
                {
                    result.Output = false;
                    result.Message = String.Format("Truck Model-{0} is not available. in MIS", projectSheetFromBAANDB.Truck_Model);
                    return result;
                }

                projectSheetFromMISDB.PromiseDate = projectSheetFromBAANDB.PromiseDate;
                projectSheetFromMISDB.EstimatedCost = Math.Round(Decimal.Parse(projectSheetFromBAANDB.CostPrice.ToString()), 2);
                projectSheetFromMISDB.SOLDFS = projectSheetFromBAANDB.SOLD_FS;
                projectSheetFromMISDB.TruckModelId = truckModel.Id;

                if (!string.IsNullOrWhiteSpace(projectSheetFromBAANDB.SerialNumber))
                {
                    projectSheetFromMISDB.SerialNumber = projectSheetFromBAANDB.SerialNumber;
                }

                projectSheetFromMISDB.ModifiedDate = DateTime.Now;
                projectSheetFromMISDB.ModifiedBy = _authenticationHelper.LoggedInUserID;
                _projectSheetRepository.Update(projectSheetFromMISDB);
                result.Output = _unitOfWork.Commit();
                if (result.Output)
                {
                    result.Message = "Project synced successfully.";
                }
                else
                {
                    result.Message = "Sync operation failed to complete.";
                }
                return result;
            }
            catch (Exception ex)
            {
                result.Output = false;
                return result;
            }
        }

        public List<MISImport> SyncMISImportProject(List<MISImport> _data)
        {
            var result = new List<MISImport>();
            foreach (var item in _data)
            {
                var projectSheetFromBAANDB = _storeProcedureRepository.GetProjectByProjectNumberFromBAAN(item.ProjectNumber);
                if (projectSheetFromBAANDB != null)
                {
                    item.PromiseDate = projectSheetFromBAANDB.PromiseDate;
                    item.CostPrice = Math.Round(Double.Parse(projectSheetFromBAANDB.CostPrice.ToString()), 2);
                    item.SOLD_FS = projectSheetFromBAANDB.SOLD_FS;

                    if (!string.IsNullOrWhiteSpace(projectSheetFromBAANDB.SerialNumber))
                    {
                        item.SRNumber = projectSheetFromBAANDB.SerialNumber;
                    }
                }

                item.ModifiedDate = DateTime.Now;
                item.ModifiedBy = _authenticationHelper.LoggedInUserID;
                _misImportRepo.Update(item);
                result.Add(item);
            }
            _unitOfWork.Commit();

            return result;
        }

        public ValidationDTO Edit(ProjectSheet entity)
        {
            var result = new ValidationDTO();
            try
            {
                result = ValidateProjectSheetModel(entity);
                if (result.Output)
                {
                    var model = _projectSheetRepository.GetAllQueryable().Where(q => q.Id == entity.Id).FirstOrDefault();
                    //var model = _projectSheetRepository.GetAllQueryable().Where(q => q.SequenceNumber > 0 && (q.CurrentStationId == null || q.CurrentStation.ProcessingStage.Name != "Completion Station"));

                    //update only manual Entry fields
                    // model.SequenceNumber = _projectSheetRepository.GetAllQueryable().Max(x => x.SequenceNumber) + 1;//.OrderByDescending(x => x.SequenceNumber).FirstOrDefault().SequenceNumber+1;

                    var isScanned = _projectSheetStationScanLogRepository.TableAsNoTracking.Any(x => x.ProjectSheetId == model.Id);
                    bool isDisplayed = false;
                    if (_projectSheetScheduleRepository.TableAsNoTracking.Any(x => x.ProjectSheetId == model.Id))
                    {
                        isDisplayed = _projectSheetScheduleRepository.TableAsNoTracking.FirstOrDefault(x => x.ProjectSheetId == model.Id).IsDisplayed;
                    }

                    var isPlannedDateEditable = (isDisplayed || isScanned) ? false : true;
                    //if (!_projectSheetStationScanLogRepository.TableAsNoTracking.Where(x => x.ProjectSheetId == model.Id).Any())
                    if (isPlannedDateEditable)
                    {
                        if (entity.PlannedSetDate.HasValue)
                        {
                            model.PlannedSetDate = entity.PlannedSetDate.Value;
                        }
                        else
                        {
                            model.PlannedSetDate = null;
                        }

                    }
                    if (entity.PlannedOfflineDate.HasValue)
                    {
                        model.PlannedOfflineDate = entity.PlannedOfflineDate.Value;
                    }
                    else
                    {
                        model.PlannedOfflineDate = null;
                    }
                    model.ProductionCompleteDate = entity.ProductionCompleteDate;
                    model.ProjectCloseDate = entity.ProjectCloseDate;
                    model.TruckModelId = entity.TruckModelId;
                    model.Keywords = entity.Keywords;
                    if (entity.ProductionOrdersStatusId.HasValue)
                    {
                        model.ProductionOrdersStatusId = entity.ProductionOrdersStatusId.Value;
                    }
                    else
                    {
                        model.ProductionOrdersStatusId = null;
                    }
                    if (entity.JobCardId.HasValue)
                    {
                        model.JobCardId = entity.JobCardId;
                    }
                    else
                    {
                        model.JobCardId = null;
                    }
                    model.BarcodeNumber = entity.BarcodeNumber;
                    if (entity.CurrentStationId.HasValue)
                    {
                        model.CurrentStationId = entity.CurrentStationId.Value;
                    }
                    else
                    {
                        model.CurrentStationId = null;
                    }
                    model.SOLDFS = entity.SOLDFS;
                    if (entity.CurrentStationDate.HasValue)
                    {
                        model.CurrentStationDate = entity.CurrentStationDate.Value;
                    }
                    else
                    {
                        model.CurrentStationDate = null;
                    }
                    model.Notes = entity.Notes;
                    model.MFGNotes = entity.MFGNotes;
                    model.ECOComment = entity.ECOComment;
                    model.ModifiedBy = _authenticationHelper.LoggedInUserID;
                    model.ModifiedDate = DateTime.Now;

                    _projectSheetRepository.Update(model);

                    var ok = _unitOfWork.Commit();
                    if (ok)
                    {
                        result.Output = ok;
                        result.Message = "Projectsheet successfully updated";
                    }
                    else
                    {
                        result.Output = ok;
                        result.Message = "Projectsheet cannot be updated";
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

        public ValidationDTO SaveESQECO(ProjectSheet entity)
        {
            var result = new ValidationDTO();
            var message = "";

            try
            {
                List<Guid> ids = new List<Guid>();

                var model = _projectSheetRepository.GetAllQueryable().Where(q => q.Id == entity.Id).FirstOrDefault();
                model.IsECO = entity.IsECO;
                ids.Add(model.Id);
                _projectSheetRepository.Update(model);


                result.Output = _unitOfWork.Commit();
                if (result.Output)
                {
                    var data = this.GetGoalsByIds(ids);
                    result.Data = JsonConvert.SerializeObject(data);
                    if (entity.IsECO == true)
                    {
                        message = "ESQ/ECO enabled successfully.";
                    }
                    else
                    {
                        message = "ESQ/ECO disabled successfully.";
                    }

                }
                result.Message = result.Output ? message : "The query cannnot be processed because of error.";
                return result;
            }
            catch
            {
                result.Output = false;
                result.Message = "The query cannnot be processed because of error.";
                return result;
            }
        }

        public ValidationDTO SaveProductionOrdersStatus(ProjectSheet entity)
        {
            var result = new ValidationDTO();
            var message = "";

            try
            {
                var model = _projectSheetRepository.GetAllQueryable().Where(q => q.Id == entity.Id).FirstOrDefault();
                model.ProductionOrdersStatusId = entity.ProductionOrdersStatusId;
                _projectSheetRepository.Update(model);

                result.Output = _unitOfWork.Commit();
                if (result.Output)
                {
                    result.Message = "Production Order Status updated successfully";
                }
                else
                {
                    result.Message = "Failed to update production order status. Pleasse try again later.";
                }
                return result;
            }
            catch
            {
                result.Output = false;
                result.Message = "The query cannnot be processed because of error.";
                return result;
            }
        }

        public ValidationDTO SaveJobCard(ProjectSheet entity)
        {
            var result = new ValidationDTO();
            try
            {
                var model = _projectSheetRepository.GetAllQueryable().Where(q => q.Id == entity.Id).FirstOrDefault();
                model.JobCardId = entity.JobCardId;
                _projectSheetRepository.Update(model);

                result.Output = _unitOfWork.Commit();
                if (result.Output)
                {
                    result.Message = "Job Card updated successfully";
                }
                else
                {
                    result.Message = "Failed to update job card. Pleasse try again later.";
                }
                return result;
            }
            catch
            {
                result.Output = false;
                result.Message = "The query cannnot be processed because of error.";
                return result;
            }
        }

        public ValidationDTO SavePlannedSetDate(ProjectSheet entity)
        {
            var result = new ValidationDTO();

            try
            {
                var model = _projectSheetRepository.GetAllQueryable().Where(q => q.Id == entity.Id).FirstOrDefault();
                model.PlannedSetDate = entity.PlannedSetDate;
                model.PlannedOfflineDate = entity.PlannedOfflineDate;

                _projectSheetRepository.Update(model);

                result.Output = _unitOfWork.Commit();
                if (result.Output)
                {
                    result.Message = "Planned Set Date updated successfully";
                }
                else
                {
                    result.Message = "Failed to update planned set date. Pleasse try again later.";
                }
                return result;
            }
            catch
            {
                result.Output = false;
                result.Message = "The query cannnot be processed because of error.";
                return result;
            }
        }

        private ValidationDTO ValidateProjectSheetModel(ProjectSheet entity)
        {
            var res = new ValidationDTO();
            res.Output = true;

            if (entity.PlannedSetDate > entity.PlannedOfflineDate)
            {
                res.Output = false;
                res.Message = "Planned Offline date cannot be less than planned set date";
            }

            if (!string.IsNullOrEmpty(entity.BarcodeNumber))
            {
                if (_projectSheetRepository.TableAsNoTracking.Where(q => q.Id != entity.Id && q.BarcodeNumber == entity.BarcodeNumber).Any())
                {
                    res.Output = false;
                    res.Message = "This BARCODE has already been used in the system. Please enter a different BARCODE.";
                    return res;
                }
            }
            return res;
        }
        public ValidationDTO Delete(Guid id)
        {
            var ok = new ValidationDTO();

            try
            {
                var _projectNumber = _projectSheetRepository.TableAsNoTracking.FirstOrDefault(x => x.Id == id).ProjectNumber;
                if (!hasProjectScannedAlready(id))
                {
                    var projectSheetSchedule = _projectSheetScheduleRepository.TableAsNoTracking.Where(x => x.ProjectSheetId == id).ToList();
                    if (projectSheetSchedule.Any())
                    {
                        foreach (var item in projectSheetSchedule)
                        {
                            _projectSheetScheduleRepository.Delete(item.Id);
                        }
                    }
                    _projectSheetRepository.Delete(id);
                    //this._storeProcedureRepository.DeleteMISImportProjectNumber(_projectNumber); 
                    var deleteMISImportProjectEvent = new DeleteMISImportProjectEvent()
                    {
                        ProjectNumber = _projectNumber
                    };
                    _unitOfWork.AddEvent(deleteMISImportProjectEvent);
                    var __ = _unitOfWork.Commit();
                    if (__)
                    {
                        ok.Output = __;
                        ok.Message = string.Format("Project : {0} deleted successfully.", _projectNumber);
                    }
                    else
                    {
                        ok.Output = __;
                        ok.Message = string.Format("Project {0} cannot be deleted.Project already scanned at different station.", _projectNumber);
                    }

                }
                else
                {
                    ok.Message = string.Format("Project {0} cannot be deleted.Project already scanned at different station.", _projectNumber);
                    ok.Output = false;
                }
                ok.Data = _projectNumber;
                return ok;
            }
            catch (Exception ex)
            {
                ok.Output = false;
                ok.Message = ex.Message;
                return ok;
            }
        }

        private bool hasProjectScannedAlready(Guid projectSheetId)
        {
            var scanned = false;
            var _projectSheetScanLog = _projectSheetStationScanLogRepository.TableAsNoTracking.Where(x => x.ProjectSheetId == projectSheetId);
            if (_projectSheetScanLog.Any())
            {
                scanned = true;
            }
            return scanned;
        }

        public bool IsProjectClosed(Guid projectId)
        {
            var status = _projectSheetRepository.TableAsNoTracking.Where(x => x.Id == projectId && x.CurrentStation.ProcessingStage.Name == "Closed Station").Any();
            return status;
        }

        private string SetBarcodeNumber(string projectNumber, string truckModelCategoryName)
        {
            switch (truckModelCategoryName)
            {
                case "hvline":
                    return "HV-" + projectNumber;
                case "lvline":
                    return "LV-" + projectNumber;
                case "class3line":
                    return "CL3-" + projectNumber;
                default:
                    return null;
            }
        }

        #endregion

        #region SetGoals

        #region oldCode

        //public List<ProjectGoals> GetPlannedSetGoals()
        //{
        //    try
        //    {
        //        var setStationId = _processStageRepo.TableAsNoTracking.FirstOrDefault(x => x.Name == "Set Station").Id;
        //        //var lastStationId = _processStageRepo.TableAsNoTracking.OrderByDescending(x => x.SequenceNumber).FirstOrDefault();
        //        var c = (from x in _processStageRepo.TableAsNoTracking.Where(x => x.Name != "Completed Station")
        //                 select new StationDTO()
        //                 {
        //                     name = x.Name,
        //                     status = "NoAction",
        //                     color = "",
        //                     orderNumber = x.SequenceNumber
        //                 });

        //        var query = (from pss in _projectSheetScheduleRepository.TableAsNoTracking
        //                     join x in
        //                         (from pssL in _projectSheetStationScanLogRepository.TableAsNoTracking
        //                          //where pssL.Station.ProcessingStageId != lastStationId.Id
        //                          group pssL by pssL.ProjectSheetId
        //                              into groups
        //                              select groups.OrderByDescending(sd => sd.ScannedDate).FirstOrDefault())
        //                         on pss.ProjectSheetId equals x.ProjectSheetId
        //                         into joined
        //                     from j in joined.DefaultIfEmpty()
        //                     where
        //                         //DbFunctions.TruncateTime(pss.ScheduledDate) == DbFunctions.TruncateTime(DateTime.Now)
        //                         //&& pss.ProcessingStageId == setStationId
        //                         //&& 
        //                     pss.IsDisplayed == true
        //                     select new ProjectGoals()
        //                     {
        //                         name = pss.ProjectSheet.TruckModel.TruckModelCategory.Name,
        //                         classLine = pss.ProjectSheet.TruckModel.TruckModelCategory.Name, //pss.ProjectSheet.TruckModel.TruckModelCategory.Caption.ToLower(),
        //                         model = pss.ProjectSheet.TruckModel.Caption,
        //                         sequenceNumber = pss.ProjectSheet.SequenceNumber,
        //                         plannedDate = (DateTime?) pss.ProjectSheet.PlannedSetDate??null,
        //                         currentStation = j.Station.ProcessingStage.Name,
        //                         projectNumber = pss.ProjectSheet.ProjectNumber,
        //                         //pss.ProjectSheetId,
        //                         stations =
        //                         (j.ProjectSheetScanSnapShotList.Select(st => new StationDTO()
        //                         {
        //                             name = st.ProcessingStage.Name,
        //                             status = st.ScanStatus.Name,
        //                             color = st.ScanStatus.ColorCode,
        //                             orderNumber = st.ProcessingStage.SequenceNumber
        //                         }).Concat(
        //                             (from a in c
        //                              where !(j.ProjectSheetScanSnapShotList.Select(st => st.ProcessingStage.Name))
        //                               .Contains(a.name)
        //                              select a)
        //                         )).OrderBy(zz => zz.orderNumber).Where(y => y.name != "Completed Station")
        //                     }).ToList();


        //        return query;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
        //public List<ProjectGoals> GetPlannedOfflineGoals()
        //{
        //    //Daily goals achieved is determined by
        //    //if currentstaion sequence number >=0 set offline seqnumber then goal is achieved
        //    try
        //    {
        //        var offlineStationId = _processStageRepo.TableAsNoTracking.FirstOrDefault(x => x.Name == "Offline Station").Id;
        //        //var lastStationId = _processStageRepo.TableAsNoTracking.OrderByDescending(x => x.SequenceNumber).FirstOrDefault();
        //        var c = (from x in _processStageRepo.TableAsNoTracking.Where(x => x.Name != "Completed Station")

        //                 select new StationDTO()
        //                 {
        //                     name = x.Name,
        //                     status = "NoAction",
        //                     color = "",
        //                     orderNumber = x.SequenceNumber
        //                 });

        //        var query = (from pss in _projectSheetScheduleRepository.TableAsNoTracking
        //                     join x in
        //                         (from pssL in _projectSheetStationScanLogRepository.TableAsNoTracking
        //                          //where pssL.Station.ProcessingStageId != lastStationId.Id
        //                          group pssL by pssL.ProjectSheetId
        //                              into groups
        //                              select groups.OrderByDescending(sd => sd.ScannedDate).FirstOrDefault())
        //                         on pss.ProjectSheetId equals x.ProjectSheetId
        //                         into joined
        //                     from j in joined.DefaultIfEmpty()
        //                     where
        //                         //DbFunctions.TruncateTime(pss.ScheduledDate) == DbFunctions.TruncateTime(DateTime.Now)
        //                         //&&  pss.ProcessingStageId == offlineStationId
        //                         //&&
        //                         pss.IsDisplayed == true
        //                     select new ProjectGoals()
        //                     {
        //                         name = pss.ProjectSheet.TruckModel.TruckModelCategory.Name,
        //                         classLine = pss.ProjectSheet.TruckModel.TruckModelCategory.Name, //pss.ProjectSheet.TruckModel.TruckModelCategory.Caption.ToLower(),
        //                         model = pss.ProjectSheet.TruckModel.Caption,
        //                         sequenceNumber = pss.ProjectSheet.SequenceNumber,
        //                         plannedDate = (DateTime?)pss.ProjectSheet.PlannedOfflineDate?? null,
        //                         //pss.ProjectSheetId,
        //                         projectNumber = pss.ProjectSheet.ProjectNumber,
        //                         currentStation = j.Station.ProcessingStage.Name,
        //                         stations =
        //                         (j.ProjectSheetScanSnapShotList.Select(st => new StationDTO()
        //                         {
        //                             name = st.ProcessingStage.Name,
        //                             status = st.ScanStatus.Name,
        //                             color = st.ScanStatus.ColorCode,
        //                             orderNumber = st.ProcessingStage.SequenceNumber
        //                         }).Concat(
        //                             (from a in c
        //                              where !(j.ProjectSheetScanSnapShotList.Select(st => st.ProcessingStage.Name))
        //                               .Contains(a.name)
        //                              select a)
        //                         )).OrderBy(zz => zz.orderNumber).Where(y => y.name != "Completed Station")
        //                     }).ToList();
        //        return query;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        #endregion
        public List<ProjectSetOfflineGoals> GetPlannedSetGoals()
        {
            var criticalProjectDaysCount = int.Parse(_applicationConfigRepository.GetAllQueryable().FirstOrDefault(x => x.KeySystemName == "CriticalProjectDaysCount").KeyValue);
            //Daily goals achieved is determined by
            //if currentstaion sequence number >=0 set station seqnumber then goal is achieved
            try
            {

                var _allStage = _processStageRepo.TableAsNoTracking;
                // var _lastStage = _allStage.OrderByDescending(x => x.SequenceNumber).FirstOrDefault();

                var c = (from x in _allStage.Where(x => x.Name != "Closed Station")
                         select new StationDTO()
                         {
                             name = x.Name,
                             status = "NoAction",
                             color = "",
                             orderNumber = x.SequenceNumber
                         }).ToList();

                var query = _storeProcedureRepository.GetProjectSetAndOfflineGoals()
                    .GroupBy(x => x.projectSheetId).Select(x => new ProjectSetOfflineGoals()
                    {

                        zeroDefectTruck = false,
                        returnToAdjustCount = 0,
                        projectSheetId = x.FirstOrDefault().projectSheetId,
                        name = x.FirstOrDefault().name,
                        classLine = x.FirstOrDefault().classLine, //pss.ProjectSheet.TruckModel.TruckModelCategory.Caption.ToLower(),
                        model = x.FirstOrDefault().model,
                        sequenceNumber = x.FirstOrDefault().sequenceNumber,
                        plannedDate = x.FirstOrDefault().plannedSetDate.Value.ToString("MM/dd/yyyy") ?? null,
                        currentStation = x.FirstOrDefault().currentStation,
                        projectNumber = x.FirstOrDefault().projectNumber,
                        isDisplayed = x.FirstOrDefault().isDisplayed,
                        isECO = x.FirstOrDefault().isECO == true ? true : false,
                        isProjectCritical = x.FirstOrDefault().promiseDate != null ? IsProjectCritical(x.FirstOrDefault().promiseDate.Value, x.FirstOrDefault().projectSheetId, criticalProjectDaysCount) : false,
                        isProjectPastPromiseDate = x.FirstOrDefault().promiseDate != null ? IsProjectPastPromiseDate(x.FirstOrDefault().promiseDate.Value, x.FirstOrDefault().projectSheetId) : false,
                        ecoComment = x.FirstOrDefault().ecoComment != null ? x.FirstOrDefault().ecoComment : string.Empty,
                        actualSetDate = x.FirstOrDefault().actualSetDate != null ? x.FirstOrDefault().actualSetDate.Value.ToString("MM/dd/yyyy") : null,
                        actualOfflineDate = x.FirstOrDefault().actualOfflineDate != null ? x.FirstOrDefault().actualOfflineDate.Value.ToString("MM/dd/yyyy") : null,
                        promiseDate = x.FirstOrDefault().promiseDate ?? null,
                        stations = (x.Where(y => y.orderNumber != 0).OrderBy(zz => zz.orderNumber).Select(st => new StationDTO()
                        {
                            name = st.processStageName,
                            status = st.status,
                            color = st.color,
                            orderNumber = st.orderNumber
                        }).Concat(
                                     (from a in c
                                      where !(x.Select(st => st.processStageName))
                                       .Contains(a.name)
                                      select a)
                                 )).OrderBy(zz => zz.orderNumber).Where(y => y.name != "Closed Station").ToList()
                    }).ToList();


                var projectSheetIds = query.Select(cx => cx.projectSheetId).ToList();

                var projectSheetIdWithDefects = (from projectSheetQualityModuleItem in _projectSheetQualityModuleRepository.TableAsNoTracking
                                                 join projectSheetQualityModuleDetailItem in _projectSheetQualityModuleDetailRepository.TableAsNoTracking
                                                 on projectSheetQualityModuleItem.Id equals projectSheetQualityModuleDetailItem.ProjectSheetQualityModuleId
                                                 where projectSheetQualityModuleItem.QualityModule.Name.Equals("Quality Module1") &&
                                                 projectSheetIds.Any(projectSheetId => projectSheetId == projectSheetQualityModuleItem.ProjectSheetId)
                                                 &&
                                                 (projectSheetQualityModuleDetailItem.HadIssue.HasValue && projectSheetQualityModuleDetailItem.HadIssue.Value == true)
                                                 &&
                                                 projectSheetQualityModuleItem.FinalApprovalDoneDateTime.HasValue
                                                 select
                                                 projectSheetQualityModuleItem.ProjectSheetId).Distinct().ToList();

                var projectSheetWithQaOfflineCompleted = (from projectSheetQualityModuleItem in _projectSheetQualityModuleRepository.TableAsNoTracking
                                                          join projectSheetQualityModuleDetailItem in _projectSheetQualityModuleDetailRepository.TableAsNoTracking
                                                          on projectSheetQualityModuleItem.Id equals projectSheetQualityModuleDetailItem.ProjectSheetQualityModuleId
                                                          where projectSheetQualityModuleItem.QualityModule.Name.Equals("Quality Module1") &&
                                                          projectSheetIds.Any(projectSheetId => projectSheetId == projectSheetQualityModuleItem.ProjectSheetId)

                                                           &&
                                                       projectSheetQualityModuleItem.FinalApprovalDoneDateTime.HasValue

                                                          select
                                                    projectSheetQualityModuleItem.ProjectSheetId).Distinct().ToList();

                var zeroDefectProject = projectSheetWithQaOfflineCompleted.Except(projectSheetIdWithDefects);

                var qualityOfflineApproved = (from projectSheetQualityModuleItem in _projectSheetQualityModuleRepository.TableAsNoTracking
                                              join projectSheetQualityModuleDetailItem in _projectSheetQualityModuleDetailRepository.TableAsNoTracking
                                                on projectSheetQualityModuleItem.Id equals projectSheetQualityModuleDetailItem.ProjectSheetQualityModuleId
                                              where projectSheetQualityModuleItem.QualityModule.Name.Equals("Quality Module1") &&
                                              projectSheetIds.Any(projectSheetId => projectSheetId == projectSheetQualityModuleItem.ProjectSheetId)
                                              && projectSheetQualityModuleItem.FinalApprovalDoneDateTime.HasValue
                                              select projectSheetQualityModuleItem.ProjectSheetId).Distinct().ToList();



                foreach (var item in query.Where(cx => zeroDefectProject.Any(projectSheetId => cx.projectSheetId == projectSheetId)))
                {
                    item.zeroDefectTruck = true;
                }

                var returnToAdjustCountQuery = (from psqm in _projectSheetQualityModuleRepository.TableAsNoTracking

                                                join rc in _projectSheetQualityModuleReturnToAdjustCountRepo.TableAsNoTracking
                                                on psqm.Id equals rc.ProjectSheetQualityModuleId into repairCountsDetails
                                                from rcd in repairCountsDetails.DefaultIfEmpty()
                                                where psqm.QualityModule.Name.Equals("Quality Module1") &&
                                                projectSheetIds.Any(projectSheetId => projectSheetId == psqm.ProjectSheetId)
                                                group new { psqm, rcd } by new { psqm.ProjectSheetId, rcd.ProjectSheetQualityModuleId, rcd.Count }
                                                into grp
                                                select new
                                                {
                                                    projectSheetId = grp.FirstOrDefault().psqm.ProjectSheetId,
                                                    projectSheetQualityModuleId = grp.FirstOrDefault().psqm.Id,
                                                    returnToAdjustcount = grp.FirstOrDefault().rcd.Count == null ? 0 : grp.FirstOrDefault().rcd.Count  //x.Sum(y => y.repairCount)
                                                }).Distinct().ToList();

                var returnadjustCount = returnToAdjustCountQuery.GroupBy(x => x.projectSheetId).Select(x => new
                {
                    ProjectSheetId = x.FirstOrDefault().projectSheetId,
                    returnToAdjustCount = x.Sum(y => y.returnToAdjustcount),

                }).ToList();



                foreach (var item in query)
                {
                    foreach (var rc in returnadjustCount.Where(x => x.ProjectSheetId == item.projectSheetId))
                    {
                        item.returnToAdjustCount = rc.returnToAdjustCount;
                    }
                }



                var showXQuery = (from psqm in _projectSheetQualityModuleRepository.TableAsNoTracking
                                              join radj in _projectSheetQualityModuleReturnToAdjustRepo.TableAsNoTracking
                                              on psqm.Id equals radj.ProjectSheetQualityModuleId
                                              where
                                              psqm.QualityModule.Name.Equals("Quality Module1") &&
                                              projectSheetIds.Any(projectSheetId => projectSheetId == psqm.ProjectSheetId) &&
                                              radj.IsReturnedToAdjust == true && radj.IsSentBackToRecheck == false
                                              select psqm.ProjectSheetId).Distinct().ToList();


                foreach (var item in query.Where(cx => showXQuery.Any(projectSheetId => cx.projectSheetId == projectSheetId)))
                {
                    item.showX = true;
                }

                var hasCheckAtFinalData = (from projectSheetQualityModuleItem in _projectSheetQualityModuleRepository.TableAsNoTracking
                                           join projectSheetQualityModuleDetailItem in _projectSheetQualityModuleDetailRepository.TableAsNoTracking
                                           on projectSheetQualityModuleItem.Id equals projectSheetQualityModuleDetailItem.ProjectSheetQualityModuleId
                                           where projectSheetQualityModuleItem.QualityModule.Name.Equals("Quality Module1") &&
                                           projectSheetIds.Any(projectSheetId => projectSheetId == projectSheetQualityModuleItem.ProjectSheetId)
                                           &&
                                           (
                                           (projectSheetQualityModuleDetailItem.IsVerified == null || projectSheetQualityModuleDetailItem.IsVerified.Value == false) &&
                                           projectSheetQualityModuleDetailItem.HadIssue.HasValue && projectSheetQualityModuleDetailItem.HadIssue.Value == true &&
                                           projectSheetQualityModuleDetailItem.MovedToCheckInAtFinal.HasValue && projectSheetQualityModuleDetailItem.MovedToCheckInAtFinal.Value == true)
                                           //&&
                                           //projectSheetQualityModuleItem.FinalApprovalDoneDateTime.HasValue
                                           select
                                           projectSheetQualityModuleItem.ProjectSheetId).Distinct().ToList();

                foreach(var item in query.Where(cx=> hasCheckAtFinalData.Any(projectSheetId => cx.projectSheetId == projectSheetId)))
                {
                    item.hasCheckAtFinal = true;
                }

                #region old query
                /*var query = (from pss in _projectSheetScheduleRepository.TableAsNoTracking
                             join x in
                                 (from pssL in _projectSheetStationScanLogRepository.TableAsNoTracking
                                  group pssL by pssL.ProjectSheetId
                                      into groups
                                      select groups.OrderByDescending(sd => sd.ScannedDate).FirstOrDefault())
                                 on pss.ProjectSheetId equals x.ProjectSheetId
                                 into joined
                             from j in joined.DefaultIfEmpty()
                             where
                             pss.IsDisplayed == true ||
                            (j.ScannedDate != null && DbFunctions.TruncateTime(j.ScannedDate) == DbFunctions.TruncateTime(DateTime.Now)
                            && j.Station.ProcessingStageId == _lastStage.Id)
                             select new ProjectGoals()
                             {
                                 name = pss.ProjectSheet.TruckModel.TruckModelCategory.Name,
                                 classLine = pss.ProjectSheet.TruckModel.TruckModelCategory.Name, //pss.ProjectSheet.TruckModel.TruckModelCategory.Caption.ToLower(),
                                 model = pss.ProjectSheet.TruckModel.Caption,
                                 sequenceNumber = pss.ProjectSheet.SequenceNumber,
                                 plannedDate = (DateTime?)pss.ProjectSheet.PlannedSetDate ?? null,
                                 currentStation = j.Station.ProcessingStage.Name,
                                 projectNumber = pss.ProjectSheet.ProjectNumber,
                                 isDisplayed = pss.IsDisplayed,
                                 actualSetDate = (DateTime?)pss.ProjectSheet.ActualSetDate ?? null,
                                 actualOfflineDate = (DateTime?)pss.ProjectSheet.ActualOfflineDate ?? null,
                                 stations =
                                 (j.ProjectSheetScanSnapShotList.Select(st => new StationDTO()
                                 {
                                     name = st.ProcessingStage.Name,
                                     status = st.ScanStatus.Name,
                                     color = st.ScanStatus.ColorCode,
                                     orderNumber = st.ProcessingStage.SequenceNumber
                                 }).Concat(
                                     (from a in c
                                      where !(j.ProjectSheetScanSnapShotList.Select(st => st.ProcessingStage.Name))
                                       .Contains(a.name)
                                      select a)
                                 )).OrderBy(zz => zz.orderNumber).Where(y => y.name != "Closed Station")
                             }).ToList();

                //var _qq = query.Count();*/
                #endregion old query

                return query;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool IsInProblematicState(Guid projectId, Guid currentStage)
        {
            var ok = false;
            var _scanlog = _projectSheetStationScanLogRepository.TableAsNoTracking.Where(sl => sl.ProjectSheetId == projectId).OrderByDescending(a => a.ScannedDate).FirstOrDefault();
            if (_scanlog == null)
            {
                return ok;
            }
            var _scanlogId = _scanlog.Id;
            var _currentStatus = _projectSheetSnapShotRepo.TableAsNoTracking.Where(ss => ss.ProjectSheetStationScanLogId == _scanlogId && ss.ProcessingStageId == currentStage).FirstOrDefault();
            if (_currentStatus == null)
            {
                return ok;
            }
            if (_currentStatus.ScanStatus.Name == "Problem")
            {
                ok = true;
            }
            return ok;
        }

        public List<ProjectSetOfflineGoals> GetPlannedOfflineGoals()
        {
            //Daily goals achieved is determined by
            //if currentstaion sequence number >=0 set offline seqnumber then goal is achieved
            var criticalProjectDaysCount = int.Parse(_applicationConfigRepository.GetAllQueryable().FirstOrDefault(x => x.KeySystemName == "CriticalProjectDaysCount").KeyValue);
            try
            {
                var _allStage = _processStageRepo.TableAsNoTracking;
                // var offlineStationId = _allStage.FirstOrDefault(x => x.Name == "Offline Station").Id;
                //  var offlineStageSeqNo = _allStage.FirstOrDefault(x => x.Name == "Offline Station").SequenceNumber;
                //var _lastStage = _allStage.OrderByDescending(x => x.SequenceNumber).FirstOrDefault();
                var c = (from x in _processStageRepo.TableAsNoTracking.Where(x => x.Name != "Closed Station")

                         select new StationDTO()
                         {
                             name = x.Name,
                             status = "NoAction",
                             color = "",
                             orderNumber = x.SequenceNumber
                         }).ToList();

                var query = _storeProcedureRepository.GetProjectSetAndOfflineGoals()
                    .GroupBy(x => x.projectSheetId).Select(x => new ProjectSetOfflineGoals()
                    {
                        zeroDefectTruck = false,
                        hasCheckAtFinal = false,
                        showX = false,
                        returnToAdjustCount = 0,
                        //isQualityOfflineApproved = false,
                        projectSheetId = x.FirstOrDefault().projectSheetId,
                        name = x.FirstOrDefault().name,
                        classLine = x.FirstOrDefault().classLine, //pss.ProjectSheet.TruckModel.TruckModelCategory.Caption.ToLower(),
                        model = x.FirstOrDefault().model,
                        sequenceNumber = x.FirstOrDefault().sequenceNumber,
                        plannedDate = x.FirstOrDefault().plannedOfflineDate.Value.ToString("MM/dd/yyyy") ?? null,
                        currentStation = x.FirstOrDefault().currentStation,
                        projectNumber = x.FirstOrDefault().projectNumber,
                        isDisplayed = x.FirstOrDefault().isDisplayed,
                        //isECO = x.FirstOrDefault().isECO == null ? false : x.FirstOrDefault().isECO,
                        isECO = x.FirstOrDefault().isECO == true ? true : false,
                        ecoComment = x.FirstOrDefault().ecoComment != null ? x.FirstOrDefault().ecoComment : string.Empty,
                        isProjectCritical = x.FirstOrDefault().promiseDate != null ? IsProjectCritical(x.FirstOrDefault().promiseDate.Value, x.FirstOrDefault().projectSheetId, criticalProjectDaysCount) : false,
                        isProjectPastPromiseDate = x.FirstOrDefault().promiseDate != null ? IsProjectPastPromiseDate(x.FirstOrDefault().promiseDate.Value, x.FirstOrDefault().projectSheetId) : false,
                        actualSetDate = x.FirstOrDefault().actualSetDate != null ? x.FirstOrDefault().actualSetDate.Value.ToString("MM/dd/yyyy") : null,
                        actualOfflineDate = x.FirstOrDefault().actualOfflineDate != null ? x.FirstOrDefault().actualOfflineDate.Value.ToString("MM/dd/yyyy") : null,
                        stations = (x.Where(y => y.orderNumber != 0).OrderBy(zz => zz.orderNumber).Select(st => new StationDTO()
                        {
                            name = st.processStageName,
                            status = st.status,
                            color = st.color,
                            orderNumber = st.orderNumber
                        }).Concat(
                                     (from a in c
                                      where !(x.Select(st => st.processStageName))
                                       .Contains(a.name)
                                      select a)
                                 )).OrderBy(zz => zz.orderNumber).Where(y => y.name != "Closed Station").ToList()
                    }).ToList();
                var projectSheetIds = query.Select(cx => cx.projectSheetId).ToList();

                var projectSheetIdWithDefects = (from projectSheetQualityModuleItem in _projectSheetQualityModuleRepository.TableAsNoTracking
                                                 join projectSheetQualityModuleDetailItem in _projectSheetQualityModuleDetailRepository.TableAsNoTracking
                                                 on projectSheetQualityModuleItem.Id equals projectSheetQualityModuleDetailItem.ProjectSheetQualityModuleId
                                                 where projectSheetQualityModuleItem.QualityModule.Name.Equals("Quality Module1") &&
                                                 projectSheetIds.Any(projectSheetId => projectSheetId == projectSheetQualityModuleItem.ProjectSheetId)
                                                 &&
                                                 (projectSheetQualityModuleDetailItem.HadIssue.HasValue && projectSheetQualityModuleDetailItem.HadIssue.Value == true)
                                                 &&
                                                 projectSheetQualityModuleItem.FinalApprovalDoneDateTime.HasValue
                                                 select
                                                 projectSheetQualityModuleItem.ProjectSheetId).Distinct().ToList();

                var projectSheetWithQaOfflineCompleted = (from projectSheetQualityModuleItem in _projectSheetQualityModuleRepository.TableAsNoTracking
                                                          join projectSheetQualityModuleDetailItem in _projectSheetQualityModuleDetailRepository.TableAsNoTracking
                                                          on projectSheetQualityModuleItem.Id equals projectSheetQualityModuleDetailItem.ProjectSheetQualityModuleId
                                                          where projectSheetQualityModuleItem.QualityModule.Name.Equals("Quality Module1") &&
                                                          projectSheetIds.Any(projectSheetId => projectSheetId == projectSheetQualityModuleItem.ProjectSheetId)

                                                           &&
                                                       projectSheetQualityModuleItem.FinalApprovalDoneDateTime.HasValue

                                                          select
                                                    projectSheetQualityModuleItem.ProjectSheetId).Distinct().ToList();

                var zeroDefectProject = projectSheetWithQaOfflineCompleted.Except(projectSheetIdWithDefects);


                //var qualityOfflineApproved = (from projectSheetQualityModuleItem in _projectSheetQualityModuleRepository.TableAsNoTracking
                //                              join projectSheetQualityModuleDetailItem in _projectSheetQualityModuleDetailRepository.TableAsNoTracking
                //                                on projectSheetQualityModuleItem.Id equals projectSheetQualityModuleDetailItem.ProjectSheetQualityModuleId
                //                              where projectSheetQualityModuleItem.QualityModule.Name.Equals("Quality Module1") &&
                //                              projectSheetIds.Any(projectSheetId => projectSheetId == projectSheetQualityModuleItem.ProjectSheetId)
                //                              && projectSheetQualityModuleItem.FinalApprovalDoneDateTime.HasValue
                //                              select projectSheetQualityModuleItem.ProjectSheetId).Distinct().ToList();



                foreach (var item in query.Where(cx => zeroDefectProject.Any(projectSheetId => cx.projectSheetId == projectSheetId)))
                {
                    item.zeroDefectTruck = true;
                }


                var returnToAdjustCountQuery = (from psqm in _projectSheetQualityModuleRepository.TableAsNoTracking

                                                join rc in _projectSheetQualityModuleReturnToAdjustCountRepo.TableAsNoTracking
                                                on psqm.Id equals rc.ProjectSheetQualityModuleId into repairCountsDetails
                                                from rcd in repairCountsDetails.DefaultIfEmpty()
                                                where psqm.QualityModule.Name.Equals("Quality Module1") &&
                                                projectSheetIds.Any(projectSheetId => projectSheetId == psqm.ProjectSheetId)
                                                group new { psqm, rcd } by new { psqm.ProjectSheetId, rcd.ProjectSheetQualityModuleId, rcd.Count }
                                              into grp
                                                select new
                                                {
                                                    projectSheetId = grp.FirstOrDefault().psqm.ProjectSheetId,
                                                    projectSheetQualityModuleId = grp.FirstOrDefault().psqm.Id,
                                                    returnToAdjustcount = grp.FirstOrDefault().rcd.Count == null ? 0 : grp.FirstOrDefault().rcd.Count  //x.Sum(y => y.repairCount)
                                                }).Distinct().ToList();

                var returnadjustCount = returnToAdjustCountQuery.GroupBy(x => x.projectSheetId).Select(x => new
                {
                    ProjectSheetId = x.FirstOrDefault().projectSheetId,
                    returnToAdjustCount = x.Sum(y => y.returnToAdjustcount),

                }).ToList();



                foreach (var item in query)
                {
                    foreach (var rc in returnadjustCount.Where(x => x.ProjectSheetId == item.projectSheetId))
                    {
                        item.returnToAdjustCount = rc.returnToAdjustCount;
                    }
                }


                var showXQuery = (from psqm in _projectSheetQualityModuleRepository.TableAsNoTracking
                                              join radj in _projectSheetQualityModuleReturnToAdjustRepo.TableAsNoTracking
                                              on psqm.Id equals radj.ProjectSheetQualityModuleId
                                              where
                                              psqm.QualityModule.Name.Equals("Quality Module1") &&
                                              projectSheetIds.Any(projectSheetId => projectSheetId == psqm.ProjectSheetId) &&
                                              radj.IsReturnedToAdjust == true && radj.IsSentBackToRecheck == false
                                              select psqm.ProjectSheetId).Distinct().ToList();


                foreach (var item in query.Where(cx => showXQuery.Any(projectSheetId => cx.projectSheetId == projectSheetId)))
                {
                    item.showX = true;
                }

                var hasCheckAtFinalData = (from projectSheetQualityModuleItem in _projectSheetQualityModuleRepository.TableAsNoTracking
                                           join projectSheetQualityModuleDetailItem in _projectSheetQualityModuleDetailRepository.TableAsNoTracking
                                           on projectSheetQualityModuleItem.Id equals projectSheetQualityModuleDetailItem.ProjectSheetQualityModuleId
                                           where projectSheetQualityModuleItem.QualityModule.Name.Equals("Quality Module1") &&
                                           projectSheetIds.Any(projectSheetId => projectSheetId == projectSheetQualityModuleItem.ProjectSheetId)
                                           &&
                                           (
                                            (projectSheetQualityModuleDetailItem.IsVerified == null || projectSheetQualityModuleDetailItem.IsVerified.Value == false) &&
                                           projectSheetQualityModuleDetailItem.HadIssue.HasValue && projectSheetQualityModuleDetailItem.HadIssue.Value == true &&
                                           projectSheetQualityModuleDetailItem.MovedToCheckInAtFinal.HasValue && projectSheetQualityModuleDetailItem.MovedToCheckInAtFinal.Value == true)
                                           //&&
                                           //projectSheetQualityModuleItem.FinalApprovalDoneDateTime.HasValue
                                           select
                                           projectSheetQualityModuleItem.ProjectSheetId).Distinct().ToList();

                foreach (var item in query.Where(cx => hasCheckAtFinalData.Any(projectSheetId => cx.projectSheetId == projectSheetId)))
                {
                    item.hasCheckAtFinal = true;
                }


                #region old query
                /*var query = (from pss in _projectSheetScheduleRepository.TableAsNoTracking
                             join x in
                                 (from pssL in _projectSheetStationScanLogRepository.TableAsNoTracking
                                  group pssL by pssL.ProjectSheetId
                                      into groups
                                      select groups.OrderByDescending(sd => sd.ScannedDate).FirstOrDefault())
                                 on pss.ProjectSheetId equals x.ProjectSheetId
                                 into joined
                             from j in joined.DefaultIfEmpty()
                             where
                                 pss.IsDisplayed == true
                                 ||
                            (j.ScannedDate != null && DbFunctions.TruncateTime(j.ScannedDate) == DbFunctions.TruncateTime(DateTime.Now)
                            && j.Station.ProcessingStageId == _lastStage.Id)
                             select new ProjectGoals()
                             {
                                 name = pss.ProjectSheet.TruckModel.TruckModelCategory.Name,
                                 classLine = pss.ProjectSheet.TruckModel.TruckModelCategory.Name, //pss.ProjectSheet.TruckModel.TruckModelCategory.Caption.ToLower(),
                                 model = pss.ProjectSheet.TruckModel.Caption,
                                 sequenceNumber = pss.ProjectSheet.SequenceNumber,
                                 plannedDate = (DateTime?)pss.ProjectSheet.PlannedOfflineDate ?? null,
                                 //pss.ProjectSheetId,
                                 projectNumber = pss.ProjectSheet.ProjectNumber,
                                 currentStation = j.Station.ProcessingStage.Name,
                                 isDisplayed = pss.IsDisplayed,
                                 actualSetDate = (DateTime?)pss.ProjectSheet.ActualSetDate ?? null,
                                 actualOfflineDate = (DateTime?)pss.ProjectSheet.ActualOfflineDate ?? null,
                                 stations =
                                 (j.ProjectSheetScanSnapShotList.Select(st => new StationDTO()
                                 {
                                     name = st.ProcessingStage.Name,
                                     status = st.ScanStatus.Name,
                                     color = st.ScanStatus.ColorCode,
                                     orderNumber = st.ProcessingStage.SequenceNumber
                                 }).Concat(
                                     (from a in c
                                      where !(j.ProjectSheetScanSnapShotList.Select(st => st.ProcessingStage.Name))
                                       .Contains(a.name)
                                      select a)
                                 )).OrderBy(zz => zz.orderNumber).Where(y => y.name != "Closed Station")
                             }).ToList();*/
                #endregion old query
                return query;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public List<MonthlyProjectGoals> GetMonthlySetGoals()
        {
            var today = DateTime.Now;
            var firstDateOfThisMonth = new DateTime(today.Year, today.Month, 1);
            var lastDateOfThisMonth = firstDateOfThisMonth.AddMonths(1).AddDays(-1);

            var data = new List<MonthlyProjectGoals>();
            data.Add(new MonthlyProjectGoals()
            {
                className = "hvline",
                planned = 0,
                completed = 0,
                left = 0
            });
            data.Add(new MonthlyProjectGoals()
            {
                className = "lvline",
                planned = 0,
                completed = 0,
                left = 0
            });


            data.Add(new MonthlyProjectGoals()
            {
                className = "class3line",
                planned = 0,
                completed = 0,
                left = 0
            }
            );

            var lastProcessingStage = _processStageRepo.TableAsNoTracking.OrderByDescending(x => x.SequenceNumber).FirstOrDefault();
            var results = _projectSheetRepository.TableAsNoTracking.Where(x => x.PlannedSetDate != null &&
                     DbFunctions.TruncateTime(x.PlannedSetDate) >= DbFunctions.TruncateTime(firstDateOfThisMonth)
                     && DbFunctions.TruncateTime(x.PlannedSetDate) <= DbFunctions.TruncateTime(lastDateOfThisMonth)).GroupBy(x => x.TruckModel.TruckModelCategoryId)
                     .Select(y => new MonthlyProjectGoals()
                     {
                         className = y.FirstOrDefault().TruckModel.TruckModelCategory.Caption,
                         planned = y.Count(),
                         completed = y.Where(x => x.CurrentStation.ProcessingStageId == lastProcessingStage.Id).Count(),
                         left = y.Count() - y.Where(x => x.CurrentStation.ProcessingStageId == lastProcessingStage.Id).Count()
                     }
                     ).ToList();

            //var results = (from pSchedule in _projectSheetScheduleRepository.TableAsNoTracking
            //               join ps in _projectSheetRepository.TableAsNoTracking
            //               on pSchedule.ProjectSheetId equals ps.Id
            //               where
            //                       pSchedule.IsDisplayed == true &&
            //                       DbFunctions.TruncateTime(ps.PlannedSetDate) >= DbFunctions.TruncateTime(firstDateOfThisMonth)
            //                       && DbFunctions.TruncateTime(ps.PlannedSetDate) <= DbFunctions.TruncateTime(lastDateOfThisMonth)
            //               select new
            //               {
            //                   ps.TruckModel,
            //                   ps.CurrentStation
            //               }).GroupBy(x => x.TruckModel.TruckModelCategoryId)
            //            .Select(y => new MonthlyProjectGoals()
            //            {
            //                className = y.FirstOrDefault().TruckModel.TruckModelCategory.Caption,
            //                planned = y.Count(),
            //                completed = y.Where(x => x.CurrentStation.ProcessingStageId == lastProcessingStage.Id).Count(),
            //                left = y.Count() - y.Where(x => x.CurrentStation.ProcessingStageId == lastProcessingStage.Id).Count()
            //            }
            //            ).ToList();


            var finalData = data.Where(x => !results.Select(y => y.className).Contains(x.className)).Union(results).ToList();
            return finalData;
        }

        public List<MonthlyProjectGoals> GetMonthlyOfflineGoals()
        {
            var data = new List<MonthlyProjectGoals>();
            data.Add(new MonthlyProjectGoals()
            {
                className = "lvline",
                productionGoal = 0,
                MTDPlan = 0,
                VarianceToPlan = 0
            });

            data.Add(new MonthlyProjectGoals()
            {
                className = "class3line",
                productionGoal = 0,
                MTDPlan = 0,
                VarianceToPlan = 0
            });

            data.Add(new MonthlyProjectGoals()
            {
                className = "hvline",
                productionGoal = 0,
                MTDPlan = 0,
                VarianceToPlan = 0
            }
            );
            var today = DateTime.Now;
            var firstDateOfThisMonth = new DateTime(today.Year, today.Month, 1);
            var lastDateOfThisMonth = firstDateOfThisMonth.AddMonths(1).AddDays(-1);
            var monthToDate = DateTime.Now.AddDays(-1);//beginning of Month to day before today's date
            var offlineStageSeqNo = _processStageRepo.TableAsNoTracking.FirstOrDefault(x => x.Name == "Offline Station").SequenceNumber;

            var query = (from ps in _projectSheetRepository.TableAsNoTracking
                             //join pSchedule in _projectSheetScheduleRepository.TableAsNoTracking on ps.Id equals pSchedule.ProjectSheetId
                         where ps.PlannedOfflineDate != null
                         && DbFunctions.TruncateTime(ps.PlannedOfflineDate) >= DbFunctions.TruncateTime(firstDateOfThisMonth)
                         && DbFunctions.TruncateTime(ps.PlannedOfflineDate) <= DbFunctions.TruncateTime(lastDateOfThisMonth)
                         select ps);


            var results = query.GroupBy(x => x.TruckModel.TruckModelCategoryId).ToList().
                         Select(y => new MonthlyProjectGoals()
                         {
                             className = y.FirstOrDefault().TruckModel.TruckModelCategory.Name,
                             productionGoal = y.Count(),
                             MTDPlan = y.Where(q => q.PlannedOfflineDate <= monthToDate).Count(),
                             MTDActual = y.Where(q => q.ActualOfflineDate != null && q.ActualOfflineDate <= monthToDate && q.CurrentStation.ProcessingStage.SequenceNumber >= offlineStageSeqNo).Count(),
                             VarianceToPlan =
                             (int)Math.Floor((double)(y.Where(q => q.ActualOfflineDate != null && q.ActualOfflineDate <= monthToDate && q.CurrentStation.ProcessingStage.SequenceNumber >= offlineStageSeqNo).Count()
                              /
                              (double)Math.Max(y.Where(q => q.PlannedOfflineDate <= monthToDate).Count(), 1)) * 100)
                         }).ToList();

            var finalData = data.Where(x => !results.Select(y => y.className).Contains(x.className)).Union(results).ToList();
            return finalData;
        }

        public ProjectGoalsDTO GetGoalsByIds(List<Guid> ids)
        {
            int criticalProjectDaysCount = int.Parse(_applicationConfigRepository.GetAllQueryable().FirstOrDefault(x => x.KeySystemName == "CriticalProjectDaysCount").KeyValue);
            //var processStage = _processStageRepo.TableAsNoTracking.FirstOrDefault(x => x.Id == processStageId);
            var _listDTO = new ProjectGoalsDTO();
            _listDTO.plannedSetGoals = new List<ProjectGoals>();
            _listDTO.plannedOfflineGoals = new List<ProjectGoals>();
            var c = (from x in _processStageRepo.TableAsNoTracking.Where(x => x.Name != "Closed Station")
                     select new StationDTO()
                     {
                         name = x.Name,
                         status = "NoAction",
                         color = "",
                         orderNumber = 0
                     });

            var query = (from pss in _projectSheetScheduleRepository.TableAsNoTracking
                         join ps in _projectSheetRepository.TableAsNoTracking on pss.ProjectSheetId equals ps.Id
                         join x in
                             (from pssL in _projectSheetStationScanLogRepository.TableAsNoTracking
                                  //where pssL.Station.ProcessingStageId != lastStationId.Id
                              group pssL by pssL.ProjectSheetId
                                  into groups
                              select groups.OrderByDescending(sd => sd.ScannedDate).FirstOrDefault())
                             on pss.ProjectSheetId equals x.ProjectSheetId
                             into joined
                         from j in joined.DefaultIfEmpty()
                         where
                             ids.Contains(pss.ProjectSheetId) &&
                             pss.IsDisplayed == true
                         //pss.ProcessingStageId == processStageId
                         select new ProjectGoals()
                         {
                             name = pss.ProjectSheet.TruckModel.TruckModelCategory.Name.ToLower(),
                             classLine = pss.ProjectSheet.TruckModel.TruckModelCategory.Name.ToLower(),
                             model = pss.ProjectSheet.TruckModel.Caption,
                             sequenceNumber = pss.ProjectSheet.SequenceNumber,
                             plannedDate = (DateTime?)pss.ProjectSheet.PlannedSetDate ?? null,
                             currentStation = j.Station.ProcessingStage.Name,
                             projectNumber = pss.ProjectSheet.ProjectNumber,
                             isDisplayed = pss.IsDisplayed,
                             isECO = ps.IsECO == true ? true : false,
                             actualSetDate = (DateTime?)pss.ProjectSheet.ActualSetDate ?? null,
                             actualOfflineDate = (DateTime?)pss.ProjectSheet.ActualOfflineDate ?? null,
                             promiseDate = (DateTime?)pss.ProjectSheet.PromiseDate ?? null,
                             projectSheetId = pss.ProjectSheetId,
                             //pss.ProjectSheetId,
                             stations =
                             (j.ProjectSheetScanSnapShotList.Select(st => new StationDTO()
                             {
                                 name = st.ProcessingStage.Name,
                                 status = st.ScanStatus.Name,
                                 color = st.ScanStatus.ColorCode,
                                 orderNumber = st.ProcessingStage.SequenceNumber
                             }).Concat(
                                 (from a in c
                                  where !(j.ProjectSheetScanSnapShotList.Select(st => st.ProcessingStage.Name))
                                   .Contains(a.name)
                                  select a)
                             )).Where(y => y.name != "Closed Station")
                         }).ToList();

            var data = query.Select(x => new ProjectGoals
            {
                name = x.name,
                classLine = x.classLine,
                model = x.model,
                sequenceNumber = x.sequenceNumber,
                plannedDate = x.plannedDate,
                currentStation = x.currentStation,
                projectNumber = x.projectNumber,
                isDisplayed = x.isDisplayed,
                isECO = x.isECO,
                actualSetDate = x.actualSetDate,
                actualOfflineDate = x.actualOfflineDate,
                isProjectCritical = x.promiseDate != null ? IsProjectCritical(x.promiseDate.Value, x.projectSheetId, criticalProjectDaysCount) : false,
                isProjectPastPromiseDate = x.promiseDate != null ? IsProjectPastPromiseDate(x.promiseDate.Value, x.projectSheetId) : false,
                stations = x.stations
            }).ToList();

            //if (processStage.Name == "Set Station")
            //{
            _listDTO.plannedSetGoals = data;
            //}
            //else
            //{
            _listDTO.plannedOfflineGoals = data;
            // }
            return _listDTO;
        }

        private bool IsProjectCritical(DateTime promiseDate, Guid projectSheetId, int criticalProjectDaysCount)
        {
            var thisDay = DateTime.Now.Date;
            //var criticalProjectDaysCount = int.Parse(_applicationConfigRepository.GetAllQueryable().FirstOrDefault(x => x.KeySystemName == "CriticalProjectDaysCount").KeyValue);
            //var currentStation = _projectSheetRepository.GetAllQueryable().FirstOrDefault(x => x.Id == projectSheetId).CurrentStation.ProcessingStage.Name;

            var projectSheet = _projectSheetRepository.Find(projectSheetId);
            var currentStation = projectSheet.CurrentStationId != null ? projectSheet.CurrentStation.ProcessingStageId != null ? projectSheet.CurrentStation.ProcessingStage.Name : string.Empty : string.Empty;
            if (currentStation != "Closed Station" && (promiseDate.Date - thisDay.Date).TotalDays <= criticalProjectDaysCount)
                return true;
            return false;
        }

        private bool IsProjectPastPromiseDate(DateTime promiseDate, Guid projectSheetId)
        {
            var thisDay = DateTime.Now.Date;
            var projectSheet = _projectSheetRepository.Find(projectSheetId);
            var currentStation = projectSheet.CurrentStationId != null ? projectSheet.CurrentStation.ProcessingStageId != null ? projectSheet.CurrentStation.ProcessingStage.Name : string.Empty : string.Empty;
            if (currentStation != "Closed Station" && promiseDate.Date < thisDay.Date)
                return true;
            return false;
        }
        #endregion

        #region MigrateProjectSheetData


        public bool ImportProjectSheetDataFromExcel()
        {
            var ok = true;
            var _projectNumber = string.Empty;
            try
            {
                var today = DateTime.Now;
                var firstDateOfThisMonth = new DateTime(today.Year, today.Month, 1);
                var lastDateOfThisMonth = firstDateOfThisMonth.AddMonths(1).AddDays(-1);
                var pathToExcel = System.Configuration.ConfigurationManager.AppSettings["PathToExcel"];

                var sheetNameArr = System.Configuration.ConfigurationManager.AppSettings["SheetName"].ToString().Split(',');

                var existingProjects = _projectSheetRepository.TableAsNoTracking.Select(x => x.ProjectNumber).ToList();

                if (!File.Exists(pathToExcel))
                {
                    System.IO.File.WriteAllText(HttpContext.Current.Server.MapPath("~") + "\\logs\\" + "ExcelMigrate_" + DateTime.Now.Ticks + ".txt", "File Not found");
                    return ok;
                }
                var excelFile = new ExcelQueryFactory(pathToExcel);
                List<ProjectSheetDTO> _listDTO = new List<ProjectSheetDTO>();
                var sb = new StringBuilder();

                var toDate = System.Configuration.ConfigurationManager.AppSettings["ExcelMigrateToDate"].ToString();

                foreach (var sheetName in sheetNameArr)
                {
                    IEnumerable<ProjectSheetDTO> _list = null;
                    if (!string.IsNullOrEmpty(toDate))
                    {
                        var _date = Convert.ToDateTime(toDate);
                        _list = (from a in excelFile.Worksheet<ProjectSheetDTO>(sheetName)
                                 where a.PlannedSetDate <= _date
                                 select a).ToList().Where(x => !existingProjects.Contains(x.ProjectNumber));
                    }
                    else
                    {
                        _list = (from a in excelFile.Worksheet<ProjectSheetDTO>(sheetName)
                                     //where a.PlannedSetDate >= firstDateOfThisMonth && a.PlannedSetDate <= lastDateOfThisMonth
                                 select a).ToList().Where(x => !existingProjects.Contains(x.ProjectNumber));
                    }

                    var _truckModel = _truckModelRepo.TableAsNoTracking.Select(x => new { x.Id, x.Name }).ToList();
                    var productionOrderStatuses = this._productionOrderStatusRepo.TableAsNoTracking.ToList();
                    var _jobcards = this._jobcardRepo.TableAsNoTracking.ToList();
                    foreach (var item in _list)
                    {
                        //if (item.ProjectNumber == "208280")
                        //{
                        var _projectSheet = new ProjectSheet();
                        if (!_truckModel.Any(x => x.Name.Trim().ToLower() == item.Model.Trim().ToLower()))
                        {
                            sb.AppendLine(String.Format("{1}: Truck Model : {0} not found. \n", item.Model, item.ProjectNumber));
                            //add this item to log
                        }
                        else if (!string.IsNullOrWhiteSpace(item.ProductionOrdersStatus) && !productionOrderStatuses.Any(x => x.Name.ToLower() == item.ProductionOrdersStatus.ToLower().Trim()))
                        {
                            sb.AppendLine(String.Format("{1}:Production Order Status : {0} not found. \n", item.ProductionOrdersStatus, item.ProjectNumber));
                            //add this item to log
                        }
                        else
                        {
                            _projectNumber = item.ProjectNumber;


                            _projectSheet.Id = Guid.NewGuid();
                            _projectSheet.TruckModelId = _truckModel.FirstOrDefault(x => x.Name.Trim().ToLower() == item.Model.Trim().ToLower()).Id;
                            _projectSheet.SequenceNumber = item.SequenceNumber;
                            _projectSheet.ProjectNumber = item.ProjectNumber;
                            _projectSheet.SerialNumber = item.SerialNumber;
                            if (item.ProductionCompleteDate != DateTime.MinValue)
                            {
                                _projectSheet.ProductionCompleteDate = item.ProductionCompleteDate;
                            }
                            if (item.ProjectCloseDate != DateTime.MinValue)
                            {
                                _projectSheet.ProjectCloseDate = item.ProjectCloseDate;
                            }
                            if (item.PromiseDate != DateTime.MinValue)
                            {
                                _projectSheet.PromiseDate = item.PromiseDate;
                            }
                            if (!string.IsNullOrEmpty(item.SOLDFS))
                            {
                                _projectSheet.SOLDFS = item.SOLDFS.Trim();
                            }
                            else { _projectSheet.SOLDFS = string.Empty; }
                            _projectSheet.EstimatedCost = item.EstimatedCost;
                            if (!string.IsNullOrWhiteSpace(item.ProductionOrdersStatus))
                            {
                                _projectSheet.ProductionOrdersStatusId = productionOrderStatuses.FirstOrDefault(x => x.Name.ToLower() == item.ProductionOrdersStatus.ToLower().Trim()).Id;
                            }
                            if (!string.IsNullOrEmpty(item.JobCard))
                            {
                                if (_jobcards.Any(x => x.Name.ToLower() == item.JobCard.Trim().ToLower()))
                                {
                                    _projectSheet.JobCardId = _jobcards.FirstOrDefault(x => x.Name.ToLower() == item.JobCard.Trim().ToLower()).Id;
                                }
                            }
                            _projectSheet.Notes = item.Notes;
                            _projectSheet.MFGNotes = item.MFGNotes;
                            if (item.PlannedSetDate != DateTime.MinValue)
                            {
                                _projectSheet.PlannedSetDate = item.PlannedSetDate;
                            }
                            if (item.PlannedOfflineDate != DateTime.MinValue)
                            {
                                _projectSheet.PlannedOfflineDate = item.PlannedOfflineDate;
                            }
                            if (item.ActualSetDate != DateTime.MinValue)
                            {
                                _projectSheet.ActualSetDate = item.ActualSetDate;
                            }
                            if (item.ActualOfflineDate != DateTime.MinValue)
                            {
                                _projectSheet.ActualOfflineDate = item.ActualOfflineDate;
                            }
                            _projectSheet.CreatedBy = _authenticationHelper.LoggedInUserID;
                            _projectSheet.CreatedDate = DateTime.Now;

                            ProjectSheetSchedule entity = new ProjectSheetSchedule();
                            var currentStage = string.Empty;
                            if (_projectSheet.ProjectCloseDate != null)
                            {
                                _projectSheet.ModifiedBy = _authenticationHelper.LoggedInUserID;
                                _projectSheet.CurrentStationDate = _projectSheet.ProjectCloseDate.Value;
                                _projectSheet.CurrentStationId = this.GetCurrentStationId(sheetName, "Closed Station");
                                entity.IsDisplayed = false;
                                currentStage = "Closed Station";
                            }
                            else if (_projectSheet.ProductionCompleteDate != null)
                            {
                                _projectSheet.ModifiedBy = _authenticationHelper.LoggedInUserID;
                                _projectSheet.CurrentStationDate = _projectSheet.ProductionCompleteDate.Value;
                                _projectSheet.CurrentStationId = this.GetCurrentStationId(sheetName, "Completion Station");
                                entity.IsDisplayed = true;
                                currentStage = "Completion Station";
                            }
                            else if (_projectSheet.ActualOfflineDate != null)
                            {
                                _projectSheet.ModifiedBy = _authenticationHelper.LoggedInUserID;
                                _projectSheet.CurrentStationDate = _projectSheet.ActualOfflineDate.Value;
                                _projectSheet.CurrentStationId = this.GetCurrentStationId(sheetName, "Offline Station");
                                entity.IsDisplayed = true;
                                currentStage = "Offline Station";
                            }
                            else if (_projectSheet.ActualSetDate != null)
                            {
                                _projectSheet.ModifiedBy = _authenticationHelper.LoggedInUserID;
                                _projectSheet.CurrentStationDate = _projectSheet.ActualSetDate.Value;
                                _projectSheet.CurrentStationId = this.GetCurrentStationId(sheetName, "Set Station");
                                entity.IsDisplayed = true;
                                currentStage = "Set Station";
                            }
                            else
                            {
                                _projectSheet.CurrentStationId = null;
                                entity.IsDisplayed = false;
                            }
                            _projectSheetRepository.Insert(_projectSheet);

                            //Now Import part is finish

                            //1. Schedule Project
                            entity.ScheduledDate = _projectSheet.PlannedSetDate.HasValue ? _projectSheet.PlannedSetDate.Value : DateTime.Now;
                            entity.ProjectSheetId = _projectSheet.Id;
                            this.ScheduleProject(entity);

                            if (_projectSheet.CurrentStationId != null)
                            {
                                //2.Scan project                                
                                if (_projectSheet.ActualSetDate != null)
                                {
                                    var CurrentStationId = this.GetCurrentStationId(sheetName, "Set Station");
                                    currentStage = "Set Station";
                                    this.SaveScanLog(_projectSheet.Id, currentStage, _authenticationHelper.LoggedInUserID, CurrentStationId, _projectSheet.ActualSetDate.Value);
                                }
                                if (_projectSheet.ActualOfflineDate != null)
                                {
                                    var CurrentStationId = this.GetCurrentStationId(sheetName, "Offline Station");
                                    currentStage = "Offline Station";
                                    this.SaveScanLog(_projectSheet.Id, currentStage, _authenticationHelper.LoggedInUserID, CurrentStationId, _projectSheet.ActualOfflineDate.Value);
                                }
                                if (_projectSheet.ProductionCompleteDate != null)
                                {
                                    var CurrentStationId = this.GetCurrentStationId(sheetName, "QA Station");
                                    currentStage = "QA Station";
                                    this.SaveScanLog(_projectSheet.Id, currentStage, _authenticationHelper.LoggedInUserID, CurrentStationId, _projectSheet.ProductionCompleteDate.Value.AddDays(-1));

                                    CurrentStationId = this.GetCurrentStationId(sheetName, "Completion Station");
                                    currentStage = "Completion Station";
                                    this.SaveScanLog(_projectSheet.Id, currentStage, _authenticationHelper.LoggedInUserID, CurrentStationId, _projectSheet.ProductionCompleteDate.Value);
                                }
                                if (_projectSheet.ProjectCloseDate != null)
                                {
                                    var CurrentStationId = this.GetCurrentStationId(sheetName, "Closed Station");
                                    currentStage = "Closed Station";
                                    this.SaveScanLog(_projectSheet.Id, currentStage, _authenticationHelper.LoggedInUserID, CurrentStationId, _projectSheet.ProjectCloseDate.Value);
                                }
                            }
                            if (!_unitOfWork.Commit())
                            {
                                sb.Append(String.Format("Unable to migrate projectNumber: ", item.ProjectNumber));
                            }
                        }
                    }
                }

                //}
                if (sb.Length > 0)
                {
                    System.IO.File.WriteAllText(HttpContext.Current.Server.MapPath("~") + "\\logs\\" + "ExcelMigrate_" + DateTime.Now.Ticks + ".txt", sb.ToString());
                }
                return ok;
            }
            catch (DbEntityValidationException e)
            {
                var _msg = new StringBuilder();

                foreach (var eve in e.EntityValidationErrors)
                {

                    foreach (var ve in eve.ValidationErrors)
                    {
                        var aaaa = ve.ErrorMessage;
                        _msg.Append(ve.ErrorMessage);
                    }
                }
                System.IO.File.WriteAllText(HttpContext.Current.Server.MapPath("~") + "\\logs\\" + "ExcelMigrate_" + DateTime.Now.Ticks + ".txt", "projectNumber :" + _projectNumber + "|" + _msg.ToString());
                return false;
            }
            catch (Exception ex)
            {
                System.IO.File.WriteAllText(HttpContext.Current.Server.MapPath("~") + "\\logs\\" + "ExcelMigrate_" + DateTime.Now.Ticks + ".txt", "projectNumber :" + _projectNumber + "|" + ex.ToString());

                //add log
                return false;
            }
        }

        private Guid GetCurrentStationId(string sheetName, string currentStage)
        {
            var assemblyLine = string.Empty;
            var currentStationName = string.Empty;

            if (sheetName == "TMX ECX")
            {
                assemblyLine = "HV Line";
                if (currentStage == "Closed Station")
                {
                    currentStationName = "HV-Closed";
                }
                else if (currentStage == "Completion Station")
                {
                    currentStationName = "HV-Completion";
                }
                else if (currentStage == "QA Station")
                {
                    currentStationName = "HV-QAStation";
                }
                else if (currentStage == "Offline Station")
                {
                    currentStationName = "HV-OfflineStation";
                }
                else if (currentStage == "Set Station")
                {
                    currentStationName = "HV-SetStation";
                }
                return _stationRepo.TableAsNoTracking.FirstOrDefault(x => x.Name == currentStationName).Id;
            }
            else if (sheetName == "ESX NPX")
            {
                assemblyLine = "LV Line";
                if (currentStage == "Closed Station")
                {
                    currentStationName = "LV-Closed";
                }
                else if (currentStage == "Completion Station")
                {
                    currentStationName = "LV-Completion";
                }
                else if (currentStage == "QA Station")
                {
                    currentStationName = "LV-QAStation";
                }
                else if (currentStage == "Offline Station")
                {
                    currentStationName = "LV-OfflineStation";
                }
                else if (currentStage == "Set Station")
                {
                    currentStationName = "LV-SetStation";
                }
                return _stationRepo.TableAsNoTracking.FirstOrDefault(x => x.Name == currentStationName).Id;
            }
            else
            {
                assemblyLine = "CL3 Line";
                if (currentStage == "Closed Station")
                {
                    currentStationName = "CL3-Closed";
                }
                else if (currentStage == "Completion Station")
                {
                    currentStationName = "CL3-Completion";
                }
                else if (currentStage == "QA Station")
                {
                    currentStationName = "CL3-QAStation";
                }
                else if (currentStage == "Offline Station")
                {
                    currentStationName = "CL3-OfflineStation";
                }
                else if (currentStage == "Set Station")
                {
                    currentStationName = "CL3-SetStation";
                }
                return _stationRepo.TableAsNoTracking.FirstOrDefault(x => x.Name == currentStationName).Id;

            }
        }

        private void ScheduleProject(ProjectSheetSchedule entity)
        {

            entity.Id = Guid.NewGuid();
            entity.CreatedBy = _authenticationHelper.LoggedInUserID;
            entity.CreatedDate = DateTime.Now;
            entity.ModifiedBy = _authenticationHelper.LoggedInUserID;
            entity.ModifiedDate = DateTime.Now;

            _projectSheetScheduleRepository.Insert(entity);

        }

        private void SaveScanLog(Guid projectId, string processingStage, Guid userId, Guid stationId, DateTime scannedDate)
        {
            var objProjectSheetStationScanLog = new ProjectSheetStationScanLog();
            objProjectSheetStationScanLog.Id = Guid.NewGuid();
            objProjectSheetStationScanLog.ProjectSheetId = projectId;
            objProjectSheetStationScanLog.StationId = stationId;
            objProjectSheetStationScanLog.ScannedById = userId;
            objProjectSheetStationScanLog.ScannedDate = scannedDate;
            _projectSheetStationScanLogRepository.Insert(objProjectSheetStationScanLog);

            var allStages = _processStageRepo.TableAsNoTracking.OrderBy(x => x.SequenceNumber).ToList();
            foreach (var item in allStages)
            {
                var entity = new ProjectSheetStationScanSnapShot();
                entity.CreatedBy = userId;
                entity.CreatedDate = DateTime.Now;
                entity.Id = Guid.NewGuid();
                entity.ProcessingStageId = item.Id;
                entity.ProjectSheetStationScanLogId = objProjectSheetStationScanLog.Id;
                entity.SequenceNumber = item.SequenceNumber;
                if (item.Name == processingStage && processingStage != "Closed Station")
                {
                    entity.ScanStatusId = _scanStatusRepo.TableAsNoTracking.FirstOrDefault(x => x.Name == "InProcess").Id;
                    _projectSheetStationScanSnapShotRepo.Insert(entity);
                    break;
                }
                else
                {
                    entity.ScanStatusId = _scanStatusRepo.TableAsNoTracking.FirstOrDefault(x => x.Name == "Resolved").Id;
                    _projectSheetStationScanSnapShotRepo.Insert(entity);
                }
            }
        }

        #endregion

        #region ImportProjectToLocal

        public ValidationDTO ImportProjectFromBAAN()
        {
            List<string> _notImportedProject = new List<string>();
            List<string> _importedProjects = _misImportRepo.GetAllQueryable().Select(x => x.ProjectNumber).ToList();
            var projectList = _storeProcedureRepository.ImportProjectFromBAAN(_importedProjects);
            var result = new ValidationDTO();
            try
            {
                var loggedInUser = _authenticationHelper.LoggedInUserID;
                foreach (var item in projectList)
                {
                    var _project = new MISImport();
                    var _truckModelId = _truckModelRepo.GetAllQueryable().Where(x => x.Name.ToLower().Trim() == item.TruckModel.Trim().ToLower());
                    if (_truckModelId.Any())
                    {
                        _project.Id = Guid.NewGuid();
                        _project.ProjectNumber = item.ProjectNumber;
                        _project.TruckModel = item.TruckModel;
                        _project.PlannedStartDate = item.PlannedStartDate;
                        _project.PlannedFinishedDate = item.PlannedFinishedDate;
                        _project.PromiseDate = item.PromiseDate;
                        _project.CostPrice = item.CostPrice;
                        _project.SalesOrder = item.SalesOrder;
                        _project.SRNumber = item.SRNumber;
                        _project.SOLD_FS = item.SOLD_FS;

                        _project.CreatedBy = loggedInUser;
                        _project.CreatedDate = DateTime.Now;
                        _project.ModifiedBy = loggedInUser;
                        _project.ModifiedDate = DateTime.Now;

                        _misImportRepo.Insert(_project);

                        result.Output = _unitOfWork.Commit();
                        if (!result.Output)
                        {
                            _notImportedProject.Add(item.ProjectNumber + "<br>");
                        }
                    }
                    else
                    {
                        _notImportedProject.Add(string.Format("Truck Model : {0} not found for the project : {1} <br>", item.TruckModel, item.ProjectNumber));
                    }
                }


                if (_notImportedProject.Count > 0)
                {
                    result.Output = false;
                    result.Message = string.Format("Unable to import the following projects:<br> {0}", string.Join("", _notImportedProject));
                }
                else
                {
                    result.Output = true;
                    result.Message = "Projectsheet successfully imported";
                }

                return result;
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                foreach (var eve in ex.EntityValidationErrors)
                {
                    foreach (var ve in eve.ValidationErrors)
                    {
                        var a = ve.PropertyName;
                        var b = ve.ErrorMessage;
                    }
                }
                // _unitOfWork.Rollback();
                result.Output = false;
                result.Message = ex.Message;
                return result;
            }
            catch (Exception ex)
            {
                result.Output = false;
                result.Message = ex.Message;
                return result;
            }

            // return Projects;
        }

        #endregion

        #region ImportTimeStamAndDateFromLogs

        public ValidationDTO ImportTimeStampAndDateFromLogs()
        {
            var obj = new ValidationDTO();
            List<string> notUpdated = new List<string>();
            try
            {
                var projectSheetScanLog = _projectSheetStationScanLogRepository.GetAllQueryable().GroupBy(x => x.ProjectSheetId).ToList();
                foreach (var logs in projectSheetScanLog)
                {
                    var update = false;
                    var entityToUpdate = logs.FirstOrDefault().ProjectSheet;
                    if (logs.Where(x => x.Station.ProcessingStage.Name == "Completion Station").Any())
                    {
                        update = true;
                        entityToUpdate.ProductionCompleteDate = logs.OrderByDescending(x => x.ScannedDate).FirstOrDefault(x => x.Station.ProcessingStage.Name == "Completion Station").ScannedDate;
                    }
                    if (logs.Where(x => x.Station.ProcessingStage.Name == "Closed Station").Any())
                    {
                        update = true;
                        entityToUpdate.ProjectCloseDate = logs.OrderByDescending(x => x.ScannedDate).FirstOrDefault(x => x.Station.ProcessingStage.Name == "Closed Station").ScannedDate;
                    }
                    if (update)
                    {
                        _projectSheetRepository.Update(entityToUpdate);
                        if (!_unitOfWork.Commit())
                        {
                            obj.Output = false;
                            notUpdated.Add(entityToUpdate.ProjectNumber);
                        }
                        else
                        {
                            obj.Output = true;
                        }
                    }
                }
                if (obj.Output == false)
                {
                    obj.Message = string.Format("Unable to update following projects:{0}", string.Join(",", notUpdated));
                }
                else
                {
                    obj.Output = true;
                    obj.Message = "Project updated successfully.";
                }
            }
            catch (Exception ex)
            {
                obj.Output = false;
                obj.Message = ex.ToString();
            }
            return obj;
        }



        #endregion

    }

}
