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
    public class QuestionTypeService : IQuestionTypeService
    {
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IQAQuestionSeverityRepository _qaQuestionSeverityRepository;
        private readonly IQuestionTypeRepository _questionTypeRepository;

        public QuestionTypeService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IQAQuestionSeverityRepository qaQuestionSeverityRepository,
            IQuestionTypeRepository questionTypeRepository
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            this._qaQuestionSeverityRepository = qaQuestionSeverityRepository;
            this._questionTypeRepository = questionTypeRepository;
        }

        #endregion

        #region TruckModel
        public IQueryable<QuestionType> GetAllQAQuestionType()
        {
            return _questionTypeRepository.TableAsNoTracking;
        }

        public QAQuestionSeverity GetById(Guid id)
        {
            return _qaQuestionSeverityRepository.Find(id);
        }
        public ValidationDTO Create(QAQuestionSeverity entity)
        {
            var result = new ValidationDTO();
            try
            {
                result = ValidateQAQuestionSeverity(entity);
                if (result.Output)
                {
                    var allData = _qaQuestionSeverityRepository.GetAllQueryable();

                    var maxDisplayOrder = allData.Any() ? allData.Max(s => s.DisplayOrder) : 0;

                    var loggedInUser = _authenticationHelper.LoggedInUserID;
                    entity.Id = Guid.NewGuid();
                    entity.DisplayOrder = maxDisplayOrder + 1;
                    entity.CreatedBy = loggedInUser;
                    entity.CreatedDate = DateTime.Now;
                    entity.ModifiedDate = DateTime.Now;
                    entity.ModifiedBy = loggedInUser;

                    _qaQuestionSeverityRepository.Insert(entity);

                    result.Output = _unitOfWork.Commit();
                    result.Message = "QA Question Severity Successfully Created";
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

        public ValidationDTO Edit(QAQuestionSeverity entity)
        {
            var result = new ValidationDTO();
            try
            {
                result = ValidateQAQuestionSeverity(entity);
                if (result.Output)
                {
                    var model = _qaQuestionSeverityRepository.GetAllQueryable().Where(q => q.Id == entity.Id).FirstOrDefault();
                    model.ModifiedDate = DateTime.Now;
                    model.ModifiedBy = _authenticationHelper.LoggedInUserID;
                    //model.Name = entity.Name;
                    model.IsActive = entity.IsActive;

                    _qaQuestionSeverityRepository.Update(model);
                    result.Output = _unitOfWork.Commit();
                    result.Message = "QA Question Severity Successfully Updated";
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

        private ValidationDTO ValidateQAQuestionSeverity(QAQuestionSeverity entity)
        {
            var res = new ValidationDTO();
            //if(string.IsNullOrEmpty(entity.Caption))
            //{
            //    res.Output = false;
            //    res.Message = "Caption field is required";
            //    return res;
            //}

            //if (string.IsNullOrEmpty(entity.Name.ToString()))
            //{
            //    res.Output = false;
            //    res.Message = "Name field is required..";
            //    return res;
            //}

            //if (_qaQuestionSeverityRepository.TableAsNoTracking.Where(q => q.Id != entity.Id && q.Name == entity.Name).Any())
            //{
            //    res.Output = false;
            //    res.Message = "Name cannot be duplicate";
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
                _qaQuestionSeverityRepository.Delete(id);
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
