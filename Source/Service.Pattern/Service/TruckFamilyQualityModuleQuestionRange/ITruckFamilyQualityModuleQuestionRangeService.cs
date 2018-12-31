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
    public interface ITruckFamilyQualityModuleQuestionRangeService
    {
        IQueryable<QuestionRangeDTO> GetAllRange(Guid questionId);
        IQueryable<QuestionType> GetAllQuestionType();
        IQueryable<QAQuestionCategory> GetAllQAQuestionCategory();
        IQueryable<QAQuestionSeverity> GetAllQAQuestionSeverity();
        bool CheckBarCodeExist(string barCode, string barcodeNumber);
        ValidationDTO SubmitScan(string barCode, string barcodeNumber, Guid userId);
        //TruckFamilyQuestionSetDTO GetById(Guid Quality1Id, Guid Quality2Id);
        List<QAModuleDTO> GetFamilyModule(Guid id);
        List<TruckFamilyQualityModuleQuestionRange> GetById(Guid id);
        ValidationDTO Edit(QuestionDTO entity);
        ValidationDTO Create(QuestionDTO entity);
        ValidationDTO Delete(Guid id);
        ValidationDTO EditReorder(QAQuestionListDTO entity, Guid questionSetId);
        bool checkIfScanAtSameStation(string projectBarcode, string stationBarcode);
    }
}
