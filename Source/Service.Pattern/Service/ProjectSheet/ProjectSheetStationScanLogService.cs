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
    public class ProjectSheetStationScanLogService : IProjectSheetStationScanLogService
    {
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IProjectSheetStationScanLogRepository _projectSheetStationScanLogRepository;

        public ProjectSheetStationScanLogService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IProjectSheetStationScanLogRepository projectSheetStationScanLogRepository
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            this._projectSheetStationScanLogRepository = projectSheetStationScanLogRepository;
        }

        #endregion

        #region ProjectSheet
        public IQueryable<ProjectSheetStationScanLog> GetAllProjectSheetStationScanLog()
        {
            return _projectSheetStationScanLogRepository.TableAsNoTracking;
        }

        public ProjectSheetStationScanLog GetById(Guid id)
        {
            return _projectSheetStationScanLogRepository.Find(id);
        }
        public ValidationDTO Create(ProjectSheetStationScanLog entity)
        {
            var result = new ValidationDTO();
            try
            {
                result = ValidateProjectSheetModel(entity);
                if (result.Output)
                {
                    var loggedInUser = _authenticationHelper.LoggedInUserID;
                    //entity.Id = Guid.NewGuid();
                    //entity.CreatedBy = loggedInUser;
                    //entity.CreatedDate = DateTime.Now;
                    //entity.ModifiedDate = DateTime.Now;
                    //entity.ModifiedBy = loggedInUser;

                    _projectSheetStationScanLogRepository.Insert(entity);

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

        public ValidationDTO Edit(ProjectSheetStationScanLog entity)
        {
            var result = new ValidationDTO();
            try
            {
                result = ValidateProjectSheetModel(entity);
                if (result.Output)
                {
                    var model = _projectSheetStationScanLogRepository.GetAllQueryable().Where(q => q.Id == entity.Id).FirstOrDefault();



                    _projectSheetStationScanLogRepository.Update(model);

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

        private ValidationDTO ValidateProjectSheetModel(ProjectSheetStationScanLog entity)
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
                _projectSheetStationScanLogRepository.Delete(id);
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
