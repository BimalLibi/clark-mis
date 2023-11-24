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
    public interface IStationService
    {
        IQueryable<Station> GetAllStation();
        bool CheckBarCodeExist(string barCode, string barcodeNumber);
        ValidationDTO CanProjectBeScannedForPaintStation(string barcode, string barcodeNumber);
        ValidationDTO SubmitScan(string barCode, string barcodeNumber, Guid userId, out string processingStage);
        Station GetById(Guid id);
        ValidationDTO Edit(Station entity);
        ValidationDTO Create(Station entity);
        ValidationDTO Delete(Guid id);

        bool checkIfScanAtSameStation(string projectBarcode, string stationBarcode);
        ValidationDTO CanProjectBeScanned(string barcode, string barcodeNumber);
        ValidationDTO TriggerScan(Guid stationId, Guid projectSheetId, Guid userId);
        ValidationDTO PreparedDataForBroadCastingDailyProductionStatus(Guid projectSheetId);
        void BroadCastDailyProductionStatus(string processingStage, ValidationDTO result, ProjectSheet projectSheet);
        
    }
}
