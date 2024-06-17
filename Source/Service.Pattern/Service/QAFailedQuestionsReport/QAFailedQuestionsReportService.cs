using ManufacturingInformationSystem.Entities.DTOModel;
using System.Dynamic;
using Newtonsoft.Json;
using Repository.Pattern.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace Service.Pattern.Service.QAFailedQuestionsReport
{
    public class QAFailedQuestionsReportService : IQAFailedQuestionsReportService
    {
        private readonly IStoredProcedureRepository _storedProcedureRepository;
        public QAFailedQuestionsReportService(IStoredProcedureRepository storedProcedureRepository)
        {
            _storedProcedureRepository = storedProcedureRepository;
        }
        public List<QAFailedQuestionsReportDTO> GetQAFailedQuestionsReportData(DateTime? fromDate, DateTime? toDate, string truckCatIds, string severity)
        {
            return _storedProcedureRepository.GetQAFailedQuestionsReportDetails(fromDate, toDate, truckCatIds, severity);
        }
    }
}
