using Repository.Pattern.Infrastructure.Core;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Configuration;
using System.IO;
using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.Entities.DTOModel;

namespace Service.Pattern.Service
{
    public class PickListTypeService : IPickListTypeService
    {
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IPickListTypeRepository _pickListTypeRepo;

        public PickListTypeService(
            IAuthenticationHelper authenticationHelper,
            IUnitOfWorkAsync unitOfWork,
            IPickListTypeRepository pickListTypeRepo
            )
        {
            _authenticationHelper = authenticationHelper;
            _unitOfWork = unitOfWork;
            _pickListTypeRepo = pickListTypeRepo;
        }

        #endregion

        #region Methods

        public IQueryable<PickListType> GetAllPickListType()
        {
            return _pickListTypeRepo.TableAsNoTracking;
        }


        public PickListType GetById(Guid id)
        {
            return _pickListTypeRepo.Find(id);
        }
        public ValidationDTO Create(PickListType entity)
        {
            var result = new ValidationDTO();
            try
            {
                result = ValidateQAQuestionCategory(entity);
                if (result.Output)
                {
                     
                    var loggedInUser = _authenticationHelper.LoggedInUserID;
                    entity.Id = Guid.NewGuid(); 
                    entity.CreatedBy = loggedInUser;
                    entity.CreatedDate = DateTime.Now;
                    entity.ModifiedDate = DateTime.Now;
                    entity.ModifiedBy = loggedInUser;

                    _pickListTypeRepo.Insert(entity);

                    result.Output = _unitOfWork.Commit();
                    result.Message = "Picklist Type Successfully Created";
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

        public ValidationDTO Edit(PickListType entity)
        {
            var result = new ValidationDTO();
            try
            {
                result = ValidateQAQuestionCategory(entity);
                if (result.Output)
                {
                    var model = _pickListTypeRepo.GetAllQueryable().Where(q => q.Id == entity.Id).FirstOrDefault();
                    model.ModifiedDate = DateTime.Now;
                    model.ModifiedBy = _authenticationHelper.LoggedInUserID;
                    model.Name = entity.Name; 

                    _pickListTypeRepo.Update(model);
                    result.Output = _unitOfWork.Commit();
                    result.Message = "Picklist Type Successfully Updated";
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

        private ValidationDTO ValidateQAQuestionCategory(PickListType entity)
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

            if (_pickListTypeRepo.TableAsNoTracking.Where(q => q.Id != entity.Id && q.Name == entity.Name).Any())
            {
                res.Output = false;
                res.Message = "Name cannot be duplicate";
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
                _pickListTypeRepo.Delete(id);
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
