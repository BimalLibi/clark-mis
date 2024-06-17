using ManufacturingInformationSystem.Entities.DTOModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service.QAFailedQuestionsReport
{
    public interface IQAFailedQuestionsReportService
    {
        List<QAFailedQuestionsReportDTO> GetQAFailedQuestionsReportData(DateTime? fromDate, DateTime? toDate, string truckCatIds, string severity);

    }
}
