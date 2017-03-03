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
    public class ProjectSheetService : IProjectSheetService
    {
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IProjectSheetRepository _projectSheetRepository;

        public ProjectSheetService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IProjectSheetRepository projectSheetRepository
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            this._projectSheetRepository = projectSheetRepository;
        }

        #endregion

        #region ProjectSheet
        public IQueryable<ProjectSheet> GetAllProjectSheet()
        {
            return _projectSheetRepository.TableAsNoTracking;
        }

        public ProjectSheet GetById(Guid id)
        {
            return _projectSheetRepository.Find(id);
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

        public ValidationDTO Edit(ProjectSheet entity)
        {
            var result = new ValidationDTO();
            try
            {
                result = ValidateProjectSheetModel(entity);
                if (result.Output)
                {
                    var model = _projectSheetRepository.GetAllQueryable().Where(q => q.Id == entity.Id).FirstOrDefault();

                    _projectSheetRepository.Update(model);

                    result.Output = _unitOfWork.Commit();
                    result.Message = "Projectsheet successfully updated";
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

        private ValidationDTO ValidateProjectSheetModel(ProjectSheet entity)
        {
            var res = new ValidationDTO();

            res.Output = true;
            return res;
        }
        public ValidationDTO Delete(Guid id)
        {
            var ok = new ValidationDTO();
            try
            {
                _projectSheetRepository.Delete(id);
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
