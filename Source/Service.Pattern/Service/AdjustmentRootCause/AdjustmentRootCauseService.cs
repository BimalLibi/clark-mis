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
    public class AdjustmentRootCauseService : IAdjustmentRootCauseService
    {
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IAdjustmentRootCauseRepository _adjustmentRootCauseRepository;

        public AdjustmentRootCauseService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IAdjustmentRootCauseRepository adjustmentRootCauseRepository
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            this._adjustmentRootCauseRepository = adjustmentRootCauseRepository;
        }

        #endregion

        #region TruckModel
        public IQueryable<AdjustmentRootCause> GetAllAdjustmentRootCause()
        {
            return _adjustmentRootCauseRepository.TableAsNoTracking;
        }

        public AdjustmentRootCause GetById(Guid id)
        {
            return _adjustmentRootCauseRepository.Find(id);
        }
        public ValidationDTO Create(AdjustmentRootCause entity)
        {
            var result = new ValidationDTO();
            try
            {
                result = ValidateAdjustmentRootCause(entity);
                if (result.Output)
                {
                    var allData = _adjustmentRootCauseRepository.GetAllQueryable();

                    var maxDisplayOrder = allData.Any() ? allData.Max(s => s.DisplayOrder) : 0;

                    var loggedInUser = _authenticationHelper.LoggedInUserID;
                    entity.Id = Guid.NewGuid();
                    entity.DisplayOrder = maxDisplayOrder + 1;
                    entity.CreatedBy = loggedInUser;
                    entity.CreatedDate = DateTime.Now;
                    entity.ModifiedDate = DateTime.Now;
                    entity.ModifiedBy = loggedInUser;

                    _adjustmentRootCauseRepository.Insert(entity);

                    result.Output = _unitOfWork.Commit();
                    result.Message = "Adjustment Root Cause Successfully Created";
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

        public ValidationDTO Edit(AdjustmentRootCause entity)
        {
            var result = new ValidationDTO();
            try
            {
                result = ValidateAdjustmentRootCause(entity);
                if (result.Output)
                {
                    var model = _adjustmentRootCauseRepository.GetAllQueryable().Where(q => q.Id == entity.Id).FirstOrDefault();
                    model.ModifiedDate = DateTime.Now;
                    model.ModifiedBy = _authenticationHelper.LoggedInUserID;
                    model.Name = entity.Name;
                    model.IsActive = entity.IsActive;

                    _adjustmentRootCauseRepository.Update(model);
                    result.Output = _unitOfWork.Commit();
                    result.Message = "Adjustment Root Cause Successfully Updated";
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

        private ValidationDTO ValidateAdjustmentRootCause(AdjustmentRootCause entity)
        {
            var res = new ValidationDTO();
            //if(string.IsNullOrEmpty(entity.Caption))
            //{
            //    res.Output = false;
            //    res.Message = "Caption field is required";
            //    return res;
            //}

            if (string.IsNullOrEmpty(entity.Name))
            {
                res.Output = false;
                res.Message = "Name field is required..";
                return res;
            }

            if (_adjustmentRootCauseRepository.TableAsNoTracking.Where(q => q.Id != entity.Id && q.Name == entity.Name).Any())
            {
                res.Output = false;
                res.Message = "Name cannot be duplicate";
                return res;
            }


            //if (string.IsNullOrEmpty(entity.TruckFamilyName))
            //{
            //    res.Output = false;
            //    res.Message = "Truck family name field is required";
            //    return res;
            //}

            //if (_truckModelRepository.TableAsNoTracking.Where(q => q.Id != entity.Id && q.TruckFamilyName == entity.TruckFamilyName).Any())
            //{
            //    res.Output = false;
            //    res.Message = "Truck family name cannot be duplicate";
            //    return res;
            //}

            //if (entity.TruckModelCategoryId == Guid.Empty)
            //{
            //    res.Output = false;
            //    res.Message = "Truck model category is required";
            //    return res;
            //}

            res.Output = true;
            return res;
        }
        public ValidationDTO Delete(Guid id)
        {
            var ok = new ValidationDTO();
            try
            {
                _adjustmentRootCauseRepository.Delete(id);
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

        public ValidationDTO EditReorder(string[] entity)
          {
            var result = new ValidationDTO();
            try
            {
                int count = 1;
                foreach (string error in entity)
                {
                    var model = _adjustmentRootCauseRepository.GetAllQueryable().Where(q => q.Name == error).FirstOrDefault();
                    model.DisplayOrder = count; 
                    _adjustmentRootCauseRepository.Update(model);
                    count++;
                }
                result.Output = _unitOfWork.Commit();
                result.Message = "Display Order Updated Successfully.";
                return result;
                
            }
            catch (Exception ex)
            {
                result.Output = false;
                result.Message = ex.Message;
                return result;
            }
        }

        #endregion


    }
}
