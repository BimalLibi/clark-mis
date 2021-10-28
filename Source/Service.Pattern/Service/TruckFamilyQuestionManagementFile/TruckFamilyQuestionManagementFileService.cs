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

        public QuestionFilesViewDTO GetQAQuestionFileByQuestionId(Guid questionId)
        {
            var result = _truckFamilyQuestionManagementFileRepository.Queryable()
                .Where(x => x.IsActive && x.TruckFamilyQualityModuleQuestionId.Equals(questionId))
                .Select(x => new QuestionFilesViewDTO
                {
                    Id = x.Id,
                    QualityModuleQuestionId = x.TruckFamilyQualityModuleQuestionId,
                    PDFFileURL = x.PDFFileURL,
                    VideoFileURL = x.VideoFileURL
                }).FirstOrDefault();

            return result;
        }

        public ValidationDTO SaveQAQuestionFile(TruckFamilyQuestionFileDTO truckFamilyQuestionFileDTO)
        {
            try
            {
                var result = new ValidationDTO();

                var truckFamilyQuestionManagementFile = _truckFamilyQuestionManagementFileRepository.TableAsNoTracking.FirstOrDefault(x => x.IsActive && x.TruckFamilyQualityModuleQuestionId.Equals(truckFamilyQuestionFileDTO.TruckFamilyQualityModuleQuestionId));

                var loggedInUser = _authenticationHelper.LoggedInUserID;
                // var loggedInUser = new Guid("506A4D2B-C845-4974-A60A-974BC3C08A2A");

                //detect if requested file is pdf or video type
                if (truckFamilyQuestionFileDTO.FileSectionName.ToLower().Equals("pdf"))
                {
                    if (truckFamilyQuestionManagementFile == null)
                    {

                        _truckFamilyQuestionManagementFileRepository.Insert(new TruckFamilyQualityModuleQuestionFile
                        {
                            Id = Guid.NewGuid(),
                            TruckFamilyQualityModuleQuestionId = truckFamilyQuestionFileDTO.TruckFamilyQualityModuleQuestionId,
                            PDFFileURL = truckFamilyQuestionFileDTO.SaveFileDTO.UploadPath,
                            VideoFileURL = null,
                            IsActive = true,
                            CreatedBy = loggedInUser,
                            CreatedDate = DateTime.Now,
                            ModifiedDate = DateTime.Now,
                            ModifiedBy = loggedInUser,

                        });
                        result.Output = _unitOfWork.Commit();
                    }
                    else
                    {
                        //delete physical file and update existing pdf URL record                       
                        var fullPDFilePath = HostingEnvironment.MapPath(Path.Combine(truckFamilyQuestionManagementFile.PDFFileURL));

                        if (File.Exists(fullPDFilePath))
                        {
                            File.Delete(fullPDFilePath);
                        }

                        truckFamilyQuestionManagementFile.PDFFileURL = truckFamilyQuestionFileDTO.SaveFileDTO.UploadPath;
                        truckFamilyQuestionManagementFile.ModifiedDate = DateTime.Now;
                        truckFamilyQuestionManagementFile.ModifiedBy = loggedInUser;

                        _truckFamilyQuestionManagementFileRepository.Update(truckFamilyQuestionManagementFile);

                        result.Output = _unitOfWork.Commit();

                    }

                }
                else if (truckFamilyQuestionFileDTO.FileSectionName.ToLower().Equals("video"))
                {
                    if (truckFamilyQuestionManagementFile == null)
                    {
                        _truckFamilyQuestionManagementFileRepository.Insert(new TruckFamilyQualityModuleQuestionFile
                        {
                            Id = Guid.NewGuid(),
                            TruckFamilyQualityModuleQuestionId = truckFamilyQuestionFileDTO.TruckFamilyQualityModuleQuestionId,
                            PDFFileURL = null,
                            VideoFileURL = truckFamilyQuestionFileDTO.SaveFileDTO.UploadPath,
                            IsActive = true,
                            CreatedBy = loggedInUser,
                            CreatedDate = DateTime.Now,
                            ModifiedDate = DateTime.Now,
                            ModifiedBy = loggedInUser,
                        });
                        result.Output = _unitOfWork.Commit();
                    }
                    else
                    {
                        //delete physical file and update existing pdf URL record                       
                        var fullVideoilePath = HostingEnvironment.MapPath(Path.Combine(truckFamilyQuestionManagementFile.VideoFileURL));

                        if (File.Exists(fullVideoilePath))
                        {
                            File.Delete(fullVideoilePath);
                        }

                        truckFamilyQuestionManagementFile.VideoFileURL = truckFamilyQuestionFileDTO.SaveFileDTO.UploadPath;
                        truckFamilyQuestionManagementFile.ModifiedDate = DateTime.Now;
                        truckFamilyQuestionManagementFile.ModifiedBy = loggedInUser;

                        _truckFamilyQuestionManagementFileRepository.Update(truckFamilyQuestionManagementFile);

                        result.Output = _unitOfWork.Commit();

                    }

                }
                else
                {
                    // generate error
                    return new ValidationDTO
                    {
                        Output = false,
                        Message = "Invalid Request, File Not Matched"
                    };
                }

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

        

        private void DeleteFile(string fileURL)
        {
            //delete physical file and update existing pdf URL record                       
            var fullFilePath = HostingEnvironment.MapPath(Path.Combine(fileURL));

            if (File.Exists(fullFilePath))
            {
                File.Delete(fullFilePath);
            }
        }
    }
}
