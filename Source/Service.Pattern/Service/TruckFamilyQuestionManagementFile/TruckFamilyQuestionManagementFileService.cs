using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Pattern.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service.TruckFamilyQuestionManagementFile
{
    public class TruckFamilyQuestionManagementFileService : ITruckFamilyQuestionManagementFileService
    {
        private readonly ITruckFamilyQuestionManagementFileRepository  _truckFamilyQuestionManagementFileRepository;
       

        public TruckFamilyQuestionManagementFileService(ITruckFamilyQuestionManagementFileRepository truckFamilyQuestionManagementFileRepository)
        {
            _truckFamilyQuestionManagementFileRepository = truckFamilyQuestionManagementFileRepository;
            
        }

        public IQueryable<TruckFamilyQualityModuleQuestionFile> GetAllQAQuestionFiles()
        {
            return _truckFamilyQuestionManagementFileRepository.TableAsNoTracking;
        }

        public void SaveQAQuestionFile(List<TruckFamilyQuestionFileDTO> truckFamilyQuestionFileDTOs)
        {            

            foreach (var truckFamilyQuestionFileDTO in truckFamilyQuestionFileDTOs)
            {

            }
        }



    }
}
