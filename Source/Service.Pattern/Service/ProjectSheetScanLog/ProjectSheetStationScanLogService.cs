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

namespace Service.Pattern.Service
{
    public class ProjectSheetStationScanLogService : IProjectSheetStationScanLogService
    {
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IProjectSheetStationScanLogRepository _projectSheetStationScanLogRepository;
        private readonly IProjectSheetScanLogCommentRepository _projectSheetScanLogCommentRepository;
        private readonly IProjectSheetScanLogCommentReasonRepository _projectSheetScanLogCommentReasonRepository;
        private readonly IApplicationUserRepository _applicationUserRepository;
        private readonly IProjectSheetStationScanSnapShotRepository _projectSheetStationScanSnapShotRepository;

        public ProjectSheetStationScanLogService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IProjectSheetStationScanLogRepository projectSheetStationScanLogRepository,
            IProjectSheetScanLogCommentReasonRepository projectSheetScanLogCommentReasonRepository,
            IProjectSheetScanLogCommentRepository projectSheetScanLogCommentRepository,
            IApplicationUserRepository applicationUserRepository,
            IProjectSheetStationScanSnapShotRepository projectSheetStationScanSnapShotRepository
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            this._projectSheetStationScanLogRepository = projectSheetStationScanLogRepository;
            this._projectSheetScanLogCommentReasonRepository = projectSheetScanLogCommentReasonRepository;
            this._projectSheetScanLogCommentRepository = projectSheetScanLogCommentRepository;
            this._applicationUserRepository = applicationUserRepository;
            this._projectSheetStationScanSnapShotRepository = projectSheetStationScanSnapShotRepository;

        }

        #endregion

        #region ProjectSheet
        public IQueryable<ProjectSheetStationScanLog> GetAllProjectSheetStationScanLog()
        {
            return _projectSheetStationScanLogRepository.TableAsNoTracking;
        }

        public List<ProjectSheetStationScanLogDTO> GetByProjectId(Guid id)
        {
            var objList = new List<ProjectSheetStationScanLogDTO>();

            var objProjectSheetStationScanLog = _projectSheetStationScanLogRepository.GetAllQueryable().Where(q => q.ProjectSheetId == id).ToList();
            foreach (var item in objProjectSheetStationScanLog)
            {
                var objProjectSheetStationScanLogDTO = new ProjectSheetStationScanLogDTO();
                var objProjectCommentList = new List<CommentDTO>();

                objProjectSheetStationScanLogDTO.Id = item.Id;
                objProjectSheetStationScanLogDTO.StationId = item.StationId;
                objProjectSheetStationScanLogDTO.Station = item.Station.Name;
                objProjectSheetStationScanLogDTO.ScannedById = item.ScannedById;
                objProjectSheetStationScanLogDTO.ScannedByUser = item.ScannedBy.FirstName + " " + item.ScannedBy.LastName;
                objProjectSheetStationScanLogDTO.ScannedDate = item.ScannedDate.ToString("MM/dd/yyyy hh:mm:ss tt");

                var objReasonsAvailable = _projectSheetStationScanSnapShotRepository.GetAllQueryable().Where(q => q.ProjectSheetStationScanLogId == objProjectSheetStationScanLogDTO.Id).FirstOrDefault();

                if (objReasonsAvailable != null)
                {
                    if (objReasonsAvailable.Id != Guid.Empty && objReasonsAvailable.ScanStatus.Caption == "Problem")
                    {
                        objProjectSheetStationScanLogDTO.IsReasonVisible = true;
                    }
                    else
                    {
                        objProjectSheetStationScanLogDTO.IsReasonVisible = false;
                    }
                    objProjectSheetStationScanLogDTO.Color = objReasonsAvailable.ScanStatus.ColorCode;
                }
                else
                {
                    objProjectSheetStationScanLogDTO.IsReasonVisible = false;
                }


                var objComment = _projectSheetScanLogCommentRepository.GetAllQueryable().Where(q => q.ProjectSheetStationScanLogId == item.Id).ToList();
                foreach (var data in objComment)
                {
                    var objCommentDTO = new CommentDTO();
                    var objProjectReasonList = new List<Reason>();

                    objCommentDTO.Id = data.Id;
                    objCommentDTO.Comment = data.Comment;
                    objCommentDTO.CommentById = data.CommentBy;
                    objCommentDTO.CommentByUser = _applicationUserRepository.GetAllQueryable().Where(q => q.Id == data.CommentBy).Select(x => x.FirstName + " " + x.LastName).FirstOrDefault();
                    objCommentDTO.CommentDate = data.CommentDate;

                    var objReasons = _projectSheetScanLogCommentReasonRepository.GetAllQueryable().Where(q => q.ProjectSheetScanLogCommentId == data.Id).ToList();
                    foreach (var reason in objReasons)
                    {
                        var objProjectReason = new Reason();
                        objProjectReason.Id = reason.ReasonId;
                        objProjectReason.Name = reason.Reason.Name;
                        objProjectReason.Caption = reason.Reason.Caption;
                        objProjectReason.DisplayOrder = reason.Reason.DisplayOrder;

                        objProjectReasonList.Add(objProjectReason);
                    }
                    objCommentDTO.Reason = objProjectReasonList;
                    objProjectCommentList.Add(objCommentDTO);
                }
                objProjectSheetStationScanLogDTO.Comment = objProjectCommentList;
                objList.Add(objProjectSheetStationScanLogDTO);
            }

            return objList;
        }

        public bool AddComment(Guid projectScanLogId, string comment, List<Guid> reasondId)
        {
            bool result = false;

            try
            {
                var loggedInUser = _authenticationHelper.LoggedInUserID;
                var objComment = new ProjectSheetScanLogComment();
                objComment.Id = Guid.NewGuid();
                objComment.ProjectSheetStationScanLogId = projectScanLogId;
                objComment.Comment = comment;
                objComment.CommentBy = loggedInUser;
                objComment.CommentDate = DateTime.Now;

                _projectSheetScanLogCommentRepository.Insert(objComment);

                foreach (var item in reasondId)
                {
                    var objCommentReason = new ProjectSheetScanLogCommentReason();
                    objCommentReason.Id = Guid.NewGuid();
                    objCommentReason.ProjectSheetScanLogCommentId = objComment.Id;
                    objCommentReason.ReasonId = item;

                    _projectSheetScanLogCommentReasonRepository.Insert(objCommentReason);
                }

                result = _unitOfWork.Commit();

                return result;
            }
            catch (DbUpdateException ex)
            {
                return false;
            }
        }

        public bool AddCommentFromEPS(Guid projectScanLogId, string comment, Guid? reasonId, Guid userId)
        {
            bool result = false;

            try
            {
                var objComment = new ProjectSheetScanLogComment();
                objComment.Id = Guid.NewGuid();
                objComment.ProjectSheetStationScanLogId = projectScanLogId;
                objComment.Comment = comment;
                objComment.CommentBy = userId;
                objComment.CommentDate = DateTime.Now;

                _projectSheetScanLogCommentRepository.Insert(objComment);

                if(reasonId.HasValue)
                {
                    var objCommentReason = new ProjectSheetScanLogCommentReason();
                    objCommentReason.Id = Guid.NewGuid();
                    objCommentReason.ProjectSheetScanLogCommentId = objComment.Id;
                    objCommentReason.ReasonId = reasonId.Value;

                    _projectSheetScanLogCommentReasonRepository.Insert(objCommentReason);
                }
                

                result = _unitOfWork.Commit();

                return result;
            }
            catch (DbUpdateException ex)
            {
                return false;
            }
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
