using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service.TruckFamilyQuestionManagementFile
{
    public interface ITruckFamilyQuestionManagementFileService
    {
        IQueryable<TruckFamilyQualityModuleQuestionFile> GetAllQAQuestionFiles();       
        List<QuestionFilesViewDTO> GetQAQuestionFileListByQuestionId(Guid questionId);
        QuestionFilesViewDTO GetQAQuestionFile(Guid questionFileId);        

        ValidationDTO SaveQAQuestionFile(TruckFamilyQuestionFileDTO truckFamilyQuestionFileDTO);
        ValidationDTO DeleteQuestionFile(Guid questionFileId);
        bool DeleteFileByPath(string fileURL);
        bool DeleteFileByRecord(TruckFamilyQualityModuleQuestionFile truckFamilyQualityModuleQuestionFile);
    }
}
