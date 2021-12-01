using ManufacturingInformationSystem.Entities.Constants;
using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Pattern.Infrastructure.Core;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Hosting;

namespace Service.Pattern.Service.TruckFamilyQuestionManagementFile
{
    public class TruckFamilyQuestionManagementFileService : ITruckFamilyQuestionManagementFileService
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;

        private readonly ITruckFamilyQuestionManagementFileRepository _truckFamilyQuestionManagementFileRepository;


        public TruckFamilyQuestionManagementFileService(ITruckFamilyQuestionManagementFileRepository truckFamilyQuestionManagementFileRepository, IAuthenticationHelper authenticationHelper, IUnitOfWorkAsync unitOfWork)
        {
            _truckFamilyQuestionManagementFileRepository = truckFamilyQuestionManagementFileRepository;
            _authenticationHelper = authenticationHelper;
            _unitOfWork = unitOfWork;
        }

        public IQueryable<TruckFamilyQualityModuleQuestionFile> GetAllQAQuestionFiles()
        {
            return _truckFamilyQuestionManagementFileRepository.TableAsNoTracking;
        }

        public List<QuestionFilesViewDTO> GetQAQuestionFileListByQuestionId(Guid questionId)
        {
            var result = _truckFamilyQuestionManagementFileRepository.Queryable()
                .Where(x => x.IsActive && x.TruckFamilyQualityModuleQuestionId.Equals(questionId))
                .Select(x => new QuestionFilesViewDTO
                {
                    Id = x.Id,
                    QualityModuleQuestionId = x.TruckFamilyQualityModuleQuestionId,
                    FileURL = x.FileURL,
                    DisplayFileName = x.DisplayFileName,
                    DisplayFileSize = x.DisplayFileSize,
                    FileSelectionName = x.FileSelectionName,
                    DisplayFileExtension = x.DisplayFileExtension,
                    IsActive = x.IsActive,
                })
                .ToList();

            return result;
        }

        public QuestionFilesViewDTO GetQAQuestionFile(Guid questionFileId)
        {
            var result = _truckFamilyQuestionManagementFileRepository.Queryable()
                .Where(x => x.IsActive && x.Id.Equals(questionFileId))
                .Select(x => new QuestionFilesViewDTO
                {
                    Id = x.Id,
                    QualityModuleQuestionId = x.TruckFamilyQualityModuleQuestionId,
                    FileURL = x.FileURL,
                    DisplayFileName = x.DisplayFileName,
                    DisplayFileSize = x.DisplayFileSize,
                    FileSelectionName = x.FileSelectionName,
                    DisplayFileExtension = x.DisplayFileExtension,
                    IsActive = x.IsActive,
                })
                .FirstOrDefault();

            return result;
        }

        public ValidationDTO SaveQAQuestionFile(TruckFamilyQuestionFileDTO truckFamilyQuestionFileDTO)
        {
            try
            {
                // first validate if requested fileselectionname is valid or not 
                var isValidFileSelectionName = new List<string> {
                    QuestionFileSelectionNameConstants.PDF.ToLower(),
                    QuestionFileSelectionNameConstants.VIDEO.ToLower()
                }.Contains(truckFamilyQuestionFileDTO.FileSectionName.ToLower());
                if (isValidFileSelectionName == false)
                {
                    // generate error
                    return new ValidationDTO
                    {
                        Output = false,
                        Message = "Invalid Request, File Selection Not Matched."
                    };
                }

                var result = new ValidationDTO();

                var requestedQuestionFileFound = _truckFamilyQuestionManagementFileRepository.TableAsNoTracking.FirstOrDefault(x => x.IsActive && x.TruckFamilyQualityModuleQuestionId.Equals(truckFamilyQuestionFileDTO.QuestionId) && x.FileSelectionName.ToLower().Equals(truckFamilyQuestionFileDTO.FileSectionName.ToLower()));

                var loggedInUser = _authenticationHelper.LoggedInUserID;
                //var loggedInUser = new Guid("506A4D2B-C845-4974-A60A-974BC3C08A2A");

                if (requestedQuestionFileFound != null)
                {
                    //delete physical file existing record fileurl , even if fails it continue        
                    // var deleteStatus = this.DeleteFileByPath(requestedQuestionFileFound.FileURL);                   
                    // //second update new fileurl
                    // requestedQuestionFileFound.FileURL = truckFamilyQuestionFileDTO.SaveFileDTO.UploadPath;
                    // requestedQuestionFileFound.DisplayFileName = truckFamilyQuestionFileDTO.DisplayFileName;
                    // requestedQuestionFileFound.DisplayFileSize = truckFamilyQuestionFileDTO.DisplayFileSize.ToString();
                    // requestedQuestionFileFound.DisplayFileExtension = truckFamilyQuestionFileDTO.DisplayFileExtension;
                    // requestedQuestionFileFound.IsActive = true;

                    // requestedQuestionFileFound.ModifiedDate = DateTime.Now;
                    //// requestedQuestionFileFound.ModifiedBy = loggedInUser;

                    // _truckFamilyQuestionManagementFileRepository.Update(requestedQuestionFileFound);
                    // result.Output = _unitOfWork.Commit();

                    var deleteStatus = this.DeleteFileByRecord(requestedQuestionFileFound);
                    _unitOfWork.Commit();
                }


                //create new , with FileSelectionName
                _truckFamilyQuestionManagementFileRepository.Insert(new TruckFamilyQualityModuleQuestionFile
                {
                    Id = Guid.NewGuid(),
                    TruckFamilyQualityModuleQuestionId = truckFamilyQuestionFileDTO.QuestionId,
                    FileURL = truckFamilyQuestionFileDTO.SaveFileDTO.UploadPath,
                    DisplayFileName = truckFamilyQuestionFileDTO.DisplayFileName,
                    DisplayFileSize = truckFamilyQuestionFileDTO.DisplayFileSize.ToString(),
                    DisplayFileExtension = truckFamilyQuestionFileDTO.DisplayFileExtension,
                    FileSelectionName = truckFamilyQuestionFileDTO.FileSectionName,
                    IsActive = true,
                    CreatedBy = loggedInUser,
                    CreatedDate = DateTime.Now,
                    ModifiedDate = DateTime.Now,
                    ModifiedBy = loggedInUser,
                });
                result.Output = _unitOfWork.Commit();

                result.Message = "Truck Family Question File Updated Successfully.";
                return result;
            }
            catch (Exception ex)
            {

                return new ValidationDTO
                {
                    Output = false,
                    Message = ex.Message
                };
            }
            //this is for new , update file of any type



        }



        public ValidationDTO DeleteQuestionFile(Guid questionFileId)
        {

            var requestedQuestionFileFound = _truckFamilyQuestionManagementFileRepository.TableAsNoTracking.FirstOrDefault(x => x.IsActive && x.Id.Equals(questionFileId));

            if (requestedQuestionFileFound == null)
            {
                // generate error
                return new ValidationDTO
                {
                    Output = false,
                    Message = "Invalid Request, Question File Not Found."
                };
            }

            //var loggedInUser = _authenticationHelper.LoggedInUserID;
            // var loggedInUser = new Guid("506A4D2B-C845-4974-A60A-974BC3C08A2A");

            ////delete physical file existing record fileurl , even if fails it continue        
            //var deleteStatus = this.DeleteFileByPath(requestedQuestionFileFound.FileURL);
            ////if (deleteStatus==false)
            ////{               
            ////    return new ValidationDTO
            ////    {
            ////        Output = false,
            ////        Message = "Invalid Request, Question File Do Not Exists."
            ////    };
            ////}

            //requestedQuestionFileFound.IsActive = false;
            ////requestedQuestionFileFound.FileURL = null;
            //requestedQuestionFileFound.ModifiedDate = DateTime.Now;
            //requestedQuestionFileFound.ModifiedBy = loggedInUser;
            // _truckFamilyQuestionManagementFileRepository.Update(requestedQuestionFileFound);


            var deleteStatus = this.DeleteFileByRecord(requestedQuestionFileFound);
            var output = _unitOfWork.Commit();


            var result = new ValidationDTO
            {
                Message = "Truck Family Question File Deleted Successfully.",
                Output = output,
            };

            return result;

        }

        public bool DeleteFileByPath(string fileURL)
        {
            //delete physical file and update existing pdf URL record                       
            var fullFilePath = HostingEnvironment.MapPath(Path.Combine(fileURL));

            if (File.Exists(fullFilePath))
            {
                File.Delete(fullFilePath);
                return true;
            }

            return false;
        }

        public bool DeleteFileByRecord(TruckFamilyQualityModuleQuestionFile truckFamilyQualityModuleQuestionFile)
        {
            //delete physical file and update existing pdf URL record                       
            var fullFilePath = HostingEnvironment.MapPath(Path.Combine(truckFamilyQualityModuleQuestionFile.FileURL));

            try
            {
                if (File.Exists(fullFilePath))
                {
                    File.Delete(fullFilePath);
                }
            }
            catch (Exception)
            {

            }

            _truckFamilyQuestionManagementFileRepository.Delete(truckFamilyQualityModuleQuestionFile.Id);
            var output = _unitOfWork.Commit();

            return output;

        }
    }
}
