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

namespace Service.Pattern.Service
{
    public class StationService : IStationService
    {
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IStationRepository _stationRepository;

        public StationService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IStationRepository stationRepository
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            _stationRepository = stationRepository;
        }

        #endregion

        #region Sation
        public IQueryable<Station> GetAllStation()
        {
            return _stationRepository.TableAsNoTracking;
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
            if (_stationRepository.TableAsNoTracking.Where(q=>q.Id!=entity.Id && q.BarCode==entity.BarCode).Any())
            {
                res.Output = false;
                res.Message = "Barcode cannot be duplicate";
                return res;
            }
            if (entity.ProcessingStageId==Guid.Empty)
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
