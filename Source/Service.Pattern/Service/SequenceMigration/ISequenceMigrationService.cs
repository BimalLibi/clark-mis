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
    public interface ISequenceMigrationService
    {
        bool CheckSequenceMigrationExist();
        ValidationDTO Resequence(SequenceMigration model);

        //IQueryable<Station> GetAllStation();
        //bool CheckBarCodeExist(string barCode, string barcodeNumber);
        //ValidationDTO SubmitScan(string barCode, string barcodeNumber, Guid userId);
        //Station GetById(Guid id);
        //ValidationDTO Edit(Station entity);
        //ValidationDTO Create(Station entity);
        //ValidationDTO Delete(Guid id);

        //bool checkIfScanAtSameStation(string projectBarcode, string stationBarcode);
    }
}
