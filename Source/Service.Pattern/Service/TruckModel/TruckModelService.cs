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
    public class TruckModelService : ITruckModelService
    {
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly ITruckModelRepository _truckModelRepository;

        public TruckModelService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            ITruckModelRepository truckModelRepository
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            this._truckModelRepository = truckModelRepository;
        }

        #endregion

        #region TruckModel
        public IQueryable<TruckModel> GetAllTruckModel()
        {
            return _truckModelRepository.TableAsNoTracking;
        }

        public TruckModel GetById(Guid id)
        {
            return _truckModelRepository.Find(id);
        }
        public ValidationDTO Create(TruckModel entity)
        {
            var result = new ValidationDTO();
            try
            {
                result = ValidateTruckModel(entity);
                if (result.Output)
                {
                    var loggedInUser = _authenticationHelper.LoggedInUserID;
                    entity.Id = Guid.NewGuid();
                    entity.CreatedBy = loggedInUser;
                    entity.CreatedDate = DateTime.Now;
                    entity.ModifiedDate = DateTime.Now;
                    entity.ModifiedBy = loggedInUser;

                    _truckModelRepository.Insert(entity);

                    result.Output = _unitOfWork.Commit();
                    result.Message = "Truck Model Successfully Created";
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

        public ValidationDTO Edit(TruckModel entity)
        {
            var result = new ValidationDTO();
            try
            {
                result = ValidateTruckModel(entity);
                if (result.Output)
                {
                    var model = _truckModelRepository.GetAllQueryable().Where(q => q.Id == entity.Id).FirstOrDefault();
                    model.ModifiedDate = DateTime.Now;
                    model.ModifiedBy = _authenticationHelper.LoggedInUserID;
                    model.Name = entity.Name;
                    model.TruckFamilyName = entity.TruckFamilyName;
                    model.Caption = entity.Caption;
                    model.IsActive = entity.IsActive;
                    model.TruckModelCategoryId = entity.TruckModelCategoryId;

                    _truckModelRepository.Update(model);

                    result.Output = _unitOfWork.Commit();
                    result.Message = "Truck Model Successfully Created";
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

        private ValidationDTO ValidateTruckModel(TruckModel entity)
        {
            var res = new ValidationDTO();
            if(string.IsNullOrEmpty(entity.Caption))
            {
                res.Output = false;
                res.Message = "Caption field is required";
                return res;
            }

            if(string.IsNullOrEmpty(entity.Name))
            {
                res.Output = false;
                res.Message = "Name field is required";
                return res;
            }

            if(_truckModelRepository.TableAsNoTracking.Where(q => q.Id != entity.Id && q.Name == entity.Name).Any())
            {
                res.Output = false;
                res.Message = "Name cannot be duplicate";
                return res;
            }


            if (string.IsNullOrEmpty(entity.TruckFamilyName))
            {
                res.Output = false;
                res.Message = "Truck family name field is required";
                return res;
            }

            //if (_truckModelRepository.TableAsNoTracking.Where(q => q.Id != entity.Id && q.TruckFamilyName == entity.TruckFamilyName).Any())
            //{
            //    res.Output = false;
            //    res.Message = "Truck family name cannot be duplicate";
            //    return res;
            //}

            if (entity.TruckModelCategoryId == Guid.Empty)
            {
                res.Output = false;
                res.Message = "Truck model category is required";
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
                _truckModelRepository.Delete(id);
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
