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
        TruckFamilyQualityModuleQuestionFile GetQAQuestionFileByQuestionId(Guid truckFamilyQualityModuleQuestionId);
        ValidationDTO SaveQAQuestionFile(TruckFamilyQuestionFileDTO truckFamilyQuestionFileDTO);
    }
}
