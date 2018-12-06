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
    public class QAQuestionCategoryService : IQAQuestionCategoryService
    {
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IQAQuestionCategoryRepository _qaQuestionCategoryRepository;

        public QAQuestionCategoryService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IQAQuestionCategoryRepository qaQuestionCategoryRepository
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            this._qaQuestionCategoryRepository = qaQuestionCategoryRepository;
        }

        #endregion

        #region TruckModel
        public IQueryable<QAQuestionCategory> GetAllQAQuestionCategory()
        {
            return _qaQuestionCategoryRepository.TableAsNoTracking;
        }

        public QAQuestionCategory GetById(Guid id)
        {
            return _qaQuestionCategoryRepository.Find(id);
        }
        public ValidationDTO Create(QAQuestionCategory entity)
        {
            var result = new ValidationDTO();
            try
            {
                result = ValidateQAQuestionCategory(entity);
                if (result.Output)
                {
                    var allData = _qaQuestionCategoryRepository.GetAllQueryable();

                    var maxDisplayOrder = allData.Any() ? allData.Max(s => s.DisplayOrder) : 0;

                    var loggedInUser = _authenticationHelper.LoggedInUserID;
                    entity.Id = Guid.NewGuid();
                    entity.DisplayOrder = maxDisplayOrder + 1;
                    entity.CreatedBy = loggedInUser;
                    entity.CreatedDate = DateTime.Now;
                    entity.ModifiedDate = DateTime.Now;
                    entity.ModifiedBy = loggedInUser;

                    _qaQuestionCategoryRepository.Insert(entity);

                    result.Output = _unitOfWork.Commit();
                    result.Message = "QA Question Category Successfully Created";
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

        public ValidationDTO Edit(QAQuestionCategory entity)
        {
            var result = new ValidationDTO();
            try
            {
                result = ValidateQAQuestionCategory(entity);
                if (result.Output)
                {
                    var model = _qaQuestionCategoryRepository.GetAllQueryable().Where(q => q.Id == entity.Id).FirstOrDefault();
                    model.ModifiedDate = DateTime.Now;
                    model.ModifiedBy = _authenticationHelper.LoggedInUserID;
                    model.Name = entity.Name;
                    model.IsActive = entity.IsActive;

                    _qaQuestionCategoryRepository.Update(model);
                    result.Output = _unitOfWork.Commit();
                    result.Message = "QA Question Category Successfully Updated";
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

        private ValidationDTO ValidateQAQuestionCategory(QAQuestionCategory entity)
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

            if (_qaQuestionCategoryRepository.TableAsNoTracking.Where(q => q.Id != entity.Id && q.Name == entity.Name).Any())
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
                _qaQuestionCategoryRepository.Delete(id);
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
