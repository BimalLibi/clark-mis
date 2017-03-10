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

namespace Service.Pattern.Service
{
    public class StationService : IStationService
    {
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IStationRepository _stationRepository;
        private readonly IProjectSheetRepository _projectSheetRepository;
        private readonly IApplicationUserRepository _applicationUserRepository;
        private readonly IProjectSheetStationScanLogRepository _projectSheetStationScanLogRepository;
        private readonly IProjectSheetStationScanSnapShotRepository _projectSheetStationScanSnapShotRepo;
        private readonly IScanStatusRepository _scanStatusRepo;
        private readonly IProcessingStageRepository _processStageRepo;

        public StationService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IStationRepository stationRepository,
            IProjectSheetRepository projectSheetRepository,
            IApplicationUserRepository applicationUserRepository,
            IProjectSheetStationScanLogRepository projectSheetStationScanLogRepository,
            IProjectSheetStationScanSnapShotRepository projectSheetStationScanSnapShotRepo,
            IScanStatusRepository scanStatusRepo,
            IProcessingStageRepository processStageRepo
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            _stationRepository = stationRepository;
            _projectSheetRepository = projectSheetRepository;
            _applicationUserRepository = applicationUserRepository;
            _projectSheetStationScanLogRepository = projectSheetStationScanLogRepository;
            this._projectSheetStationScanSnapShotRepo = projectSheetStationScanSnapShotRepo;
            this._scanStatusRepo = scanStatusRepo;
            this._processStageRepo = processStageRepo;
        }

        #endregion

        #region Sation
        public IQueryable<Station> GetAllStation()
        {
            return _stationRepository.TableAsNoTracking;
        }

        public bool CheckBarCodeExist(string barCode, string projectNumber)
        {
            bool exist = false;
            var query = _stationRepository.GetAllQueryable().Where(q => q.BarCode == barCode && q.IsActive).ToList();
            if (query.Count > 0)
            {
                exist = true;
            }

            return exist;
        }

        public bool SubmitScan(string barCode, string projectNumber, Guid userId)
        {
            bool exist = false;
            var query = _stationRepository.GetAllQueryable().Where(q => q.BarCode == barCode && q.IsActive).FirstOrDefault();
            var model = _projectSheetRepository.GetAllQueryable().Where(q => q.ProjectNumber == projectNumber && q.PlannedSetDate.HasValue && q.PlannedOfflineDate.HasValue).FirstOrDefault();
            if (query != null)
            {
                var data = this.UpdateProjectSheet(model.Id, query.ProcessingStage.Name, userId, query.Id);
                if (data.Output)
                {
                    exist = true;
                }
                //if (query.ProcessingStage.Name == "Set Station")
                //{
                //    var data = this.UpdateProjectSheet(model.Id, query.ProcessingStage.Name, userId, query.Id);
                //    if (data.Output)
                //    {
                //        exist = true;
                //    }
                //}
                //else if (query.ProcessingStage.Name == "Offline Station")
                //{
                //    var data = this.UpdateProjectSheet(model.Id, query.ProcessingStage.Name, userId, query.Id);
                //    if (data.Output)
                //    {
                //        exist = true;
                //    }
                //}
                //else if (query.ProcessingStage.Name == "QA Station")
                //{
                //    var data = this.UpdateProjectSheet(model.Id, query.ProcessingStage.Name, userId, query.Id);
                //    if (data.Output)
                //    {
                //        exist = true;
                //    }
                //}
                //else if (query.ProcessingStage.Name == "Completion Station")
                //{
                //    var data = this.UpdateProjectSheet(model.Id, query.ProcessingStage.Name, userId, query.Id);
                //    if (data.Output)
                //    {
                //        exist = true;
                //    }
                //}
            }

            return exist;
        }

        public ValidationDTO UpdateProjectSheet(Guid projectId, string processingStage, Guid userId, Guid stationId)
        {
            var result = new ValidationDTO();
            var _processSheetStationScanSnapShot = new List<ProjectSheetStationScanSnapShot>();
            try
            {

                var model = _projectSheetRepository.GetAllQueryable().Where(q => q.Id == projectId).FirstOrDefault();
                if (processingStage == "Set Station")
                {
                    model.ActualSetDate = DateTime.Now;
                }
                else if (processingStage == "Offline Station")
                {
                    model.ActualOfflineDate = DateTime.Now;
                }
                model.ModifiedDate = DateTime.Now;
                model.ModifiedBy = userId;

                _projectSheetRepository.Update(model);


                var objProjectSheetStationScanLog = new ProjectSheetStationScanLog();
                objProjectSheetStationScanLog.Id = Guid.NewGuid();
                objProjectSheetStationScanLog.ProjectSheetId = projectId;
                objProjectSheetStationScanLog.StationId = stationId;
                objProjectSheetStationScanLog.ScannedById = userId;
                objProjectSheetStationScanLog.ScannedDate = DateTime.Now;

                _projectSheetStationScanLogRepository.Insert(objProjectSheetStationScanLog);


                result.Output = _unitOfWork.Commit();

                if (!result.Output)
                {
                    result.Message = "The process cannot be continued because of error.";
                    return result;
                }

                //Insert in ProcessSheeetStaionScanSnapShot
                var _scanStatus=_scanStatusRepo.TableAsNoTracking;
                var _processStages = _processStageRepo.TableAsNoTracking.Where(x => x.SequenceNumber <=_processStageRepo.TableAsNoTracking.FirstOrDefault(y => y.Name == processingStage).SequenceNumber).OrderByDescending(x=>x.SequenceNumber).ToList();
                foreach (var item in _processStages)
                {
                    var entity = new ProjectSheetStationScanSnapShot();
                    entity.CreatedBy = _authenticationHelper.LoggedInUserID;
                    entity.CreatedDate = DateTime.Now;
                    entity.Id = Guid.NewGuid();
                    entity.ProcessingStageId = item.Id;
                    entity.ProjectSheetStationScanLogId = objProjectSheetStationScanLog.Id;
                    entity.SequenceNumber = item.SequenceNumber;
                    //entity.sca
                    //var noOfScan = _projectSheetStationScanLogRepository.TableAsNoTracking.Count(x => x.ProjectSheetId == projectId  && x.Station.ProcessingStageId==item.Id);
                    //if (noOfScan == 1)
                    //{
                        
                    //}
                    
                }

                result.Message = "Station Successfully Updated";

                return result;
            }
            catch (DbUpdateException ex)
            {
                result.Output = false;
                result.Message = ex.Message;
                return result;
            }
        }

        public Station GetById(Guid id)
        {
            return _stationRepository.Find(id);
        }
        public ValidationDTO Create(Station entity)
        {
            var result = new ValidationDTO();
            try
            {
                result = ValidateStation(entity);
                if (result.Output)
                {
                    var loggedInUser = _authenticationHelper.LoggedInUserID;
                    entity.Id = Guid.NewGuid();
                    entity.CreatedBy = loggedInUser;
                    entity.CreatedDate = DateTime.Now;
                    entity.ModifiedDate = DateTime.Now;
                    entity.ModifiedBy = loggedInUser;

                    _stationRepository.Insert(entity);

                    result.Output = _unitOfWork.Commit();
                    result.Message = "Station Successfully Created";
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
        public ValidationDTO Edit(Station entity)
        {
            var result = new ValidationDTO();
            try
            {
                result = ValidateStation(entity);
                if (result.Output)
                {
                    var model = _stationRepository.GetAllQueryable().Where(q => q.Id == entity.Id).FirstOrDefault();
                    model.ModifiedDate = DateTime.Now;
                    model.ModifiedBy = _authenticationHelper.LoggedInUserID;
                    model.Name = entity.Name;
                    model.Caption = entity.Caption;
                    model.IsActive = entity.IsActive;

                    _stationRepository.Update(model);

                    result.Output = _unitOfWork.Commit();
                    result.Message = "Station Successfully Updated";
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
        private ValidationDTO ValidateStation(Station entity)
        {
            var res = new ValidationDTO();
            if (string.IsNullOrEmpty(entity.Caption))
            {
                res.Output = false;
                res.Message = "Caption field is required";
                return res;
            }

            if (string.IsNullOrEmpty(entity.Name))
            {
                res.Output = false;
                res.Message = "Name field is required";
                return res;
            }

            if (_stationRepository.TableAsNoTracking.Where(q => q.Id != entity.Id && q.Name == entity.Name).Any())
            {
                res.Output = false;
                res.Message = "Name cannot be duplicate";
                return res;
            }

            if (string.IsNullOrEmpty(entity.BarCode))
            {
                res.Output = false;
                res.Message = "Barcode field is required";
                return res;
            }
            if (_stationRepository.TableAsNoTracking.Where(q => q.Id != entity.Id && q.BarCode == entity.BarCode).Any())
            {
                res.Output = false;
                res.Message = "Barcode cannot be duplicate";
                return res;
            }
            if (entity.ProcessingStageId == Guid.Empty)
            {
                res.Output = false;
                res.Message = "Processing stage is required";
                return res;
            }

            res.Output = true;
            return res;
        }
        public ValidationDTO Delete(Guid id)
        {
            var ok = new ValidationDTO();
            try
            {
                _stationRepository.Delete(id);
                ok.Output = _unitOfWork.Commit();
                return ok;
            }
            catch (Exception ex)
            {
                ok.Output = false;
                ok.Message = ex.Message;
                return ok;
            }
        }

        #endregion

    }
}
