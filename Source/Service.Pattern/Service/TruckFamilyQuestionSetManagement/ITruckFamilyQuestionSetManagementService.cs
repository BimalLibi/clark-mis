using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Identity;
using System.Web;

namespace Service.Pattern.Service
{
    public interface ITruckFamilyQuestionSetManagementService
    {
        List<TruckFamilyQuestionSetDTO> GetAllTruckFamily();
        bool CheckBarCodeExist(string barCode, string barcodeNumber);
        ValidationDTO SubmitScan(string barCode, string barcodeNumber, Guid userId);
        TruckFamilyQuestionSetDTO GetById(Guid Quality1Id, Guid Quality2Id);
        ValidationDTO Edit(TruckFamilyQuestionSetDTO entity);
        ValidationDTO Create(TruckFamilyQuestionSetDTO entity);
        ValidationDTO Delete(Guid id);

        bool checkIfScanAtSameStation(string projectBarcode, string stationBarcode);
    }
}
