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

namespace Service.Pattern.Service.TruckFamilyQuestionManagementFile
{
    public class TruckFamilyQuestionManagementFileService : ITruckFamilyQuestionManagementFileService
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;

        private readonly ITruckFamilyQuestionManagementFileRepository _truckFamilyQuestionManagementFileRepository;


        public TruckFamilyQuestionManagementFileService(ITruckFamilyQuestionManagementFileRepository truckFamilyQuestionManagementFileRepository, IAuthenticationHelper authenticationHelper)
        {
            _truckFamilyQuestionManagementFileRepository = truckFamilyQuestionManagementFileRepository;
            _authenticationHelper = authenticationHelper;
        }

        public IQueryable<TruckFamilyQualityModuleQuestionFile> GetAllQAQuestionFiles()
        {
            return _truckFamilyQuestionManagementFileRepository.TableAsNoTracking;
        }

        public TruckFamilyQualityModuleQuestionFile GetQAQuestionFileByQuestionId(Guid truckFamilyQualityModuleQuestionId)
        {
            return _truckFamilyQuestionManagementFileRepository.TableAsNoTracking.FirstOrDefault(x => x.IsActive && x.TruckFamilyQualityModuleQuestionId.Equals(truckFamilyQualityModuleQuestionId));
        }

        public ValidationDTO SaveQAQuestionFile(TruckFamilyQuestionFileDTO truckFamilyQuestionFileDTO)
        {
            try
            {
                var result = new ValidationDTO();

                var truckFamilyQuestionManagementFile = _truckFamilyQuestionManagementFileRepository.TableAsNoTracking.FirstOrDefault(x => x.IsActive && x.TruckFamilyQualityModuleQuestionId.Equals(truckFamilyQuestionFileDTO.TruckFamilyQualityModuleQuestionId));

                var loggedInUser = _authenticationHelper.LoggedInUserID;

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
                        var filePath = Path.Combine(truckFamilyQuestionManagementFile.PDFFileURL);
                        if (File.Exists(filePath))
                        {
                            File.Delete(filePath);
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
                        var filePath = Path.Combine(truckFamilyQuestionManagementFile.VideoFileURL);
                        if (File.Exists(filePath))
                        {
                            File.Delete(filePath);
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



    }
}
