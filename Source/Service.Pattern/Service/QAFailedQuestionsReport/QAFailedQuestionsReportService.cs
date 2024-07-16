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
using System.Data.Entity;

namespace Service.Pattern.Service.QAFailedQuestionsReport
{
    public class QAFailedQuestionsReportService : IQAFailedQuestionsReportService
    {
        private readonly IStoredProcedureRepository _storedProcedureRepository;
        private readonly IProjectSheetQualityModuleDetailPickListRepository _projectSheetQualityModuleDetailPickListRepository;
        private readonly IQAPicklistRepository _qAPicklistRepository;
        public QAFailedQuestionsReportService(IStoredProcedureRepository storedProcedureRepository, IProjectSheetQualityModuleDetailPickListRepository projectSheetQualityModuleDetailPickListRepository, IQAPicklistRepository qAPicklistRepository)
        {
            _storedProcedureRepository = storedProcedureRepository;
            _projectSheetQualityModuleDetailPickListRepository = projectSheetQualityModuleDetailPickListRepository;
            _qAPicklistRepository = qAPicklistRepository;
        }

        public async Task<List<QAFailedQuestionsReportDto>> GetQAFailedQuestionsReportData(DateTime? fromDate, DateTime? toDate, string truckCatIds, string severity)
        {
            var result = await _storedProcedureRepository.GetQAFailedQuestionsReportDetails(fromDate, toDate, truckCatIds, severity);
            var projectSheetQualityModuleDetailIds = result.Select(s => s.ProjectSheetQualityModuleDetailId).ToList();
            var pickListResult = await GetPickList(projectSheetQualityModuleDetailIds);

            var mergedResult = result
                .GroupJoin(
                    pickListResult,
                    resultItem => resultItem.ProjectSheetQualityModuleDetailId,
                    pickList => pickList.ProjectSheetQualityModuleDetailId,
                    (resultItem, pickListGroup) => new { resultItem, pickListGroup })
                .SelectMany(
                    x => x.pickListGroup.DefaultIfEmpty(),
                    (x, pickList) => new QAFailedQuestionsReportDto
                    {
                        ScannedDate = x.resultItem.ScannedDate,
                        ProjectNumber = x.resultItem.ProjectNumber,
                        SerialNumber = x.resultItem.SerialNumber,
                        Question = x.resultItem.Question,
                        Severity = x.resultItem.Severity,
                        ProjectSheetQualityModuleDetailId = x.resultItem.ProjectSheetQualityModuleDetailId,
                        Comment = x.resultItem.FailedValue != null ? string.Concat(x.resultItem.Comment, " \"Failed Value: " + x.resultItem.FailedValue + "\"").Trim() : x.resultItem.Comment, //CombineCommentAndPickList(x.resultItem.Comment, pickList?.PickList),
                        PickList = pickList?.PickList,
                        TruckFamilyName = x.resultItem.TruckFamilyName,
                        Category = x.resultItem.Category,
                    })
                .ToList();

            return mergedResult;
        }

        private string CombineCommentAndPickList(string comment, string pickList)
        {
            if (string.IsNullOrEmpty(comment)) return pickList ?? string.Empty;
            if (string.IsNullOrEmpty(pickList)) return comment;
            return $"{comment} / {pickList}";
        }

        private async Task<List<ExportPickListDto>> GetPickList(List<Guid> projectSheetQualityModuleDetailIds)
        {
            const int batchSize = 1000;
            var pickListResult = new List<ExportPickListDto>();

            for (int i = 0; i < projectSheetQualityModuleDetailIds.Count; i += batchSize)
            {
                var batchIds = projectSheetQualityModuleDetailIds.Skip(i).Take(batchSize).ToList();

                var batchResult = await (from p in _projectSheetQualityModuleDetailPickListRepository.TableAsNoTracking
                                         where batchIds.Contains(p.ProjectSheetQualityModuleDetailId)
                                         join q in _qAPicklistRepository.TableAsNoTracking
                                         on p.PickListId equals q.Id into pq
                                         from pqItem in pq.DefaultIfEmpty()
                                         select new { p.ProjectSheetQualityModuleDetailId, PickListName = pqItem != null ? pqItem.Name : "" })
                                       .ToListAsync();

                var groupedBatchResult = batchResult
                    .GroupBy(p => p.ProjectSheetQualityModuleDetailId)
                    .Select(group => new ExportPickListDto
                    {
                        ProjectSheetQualityModuleDetailId = group.Key,
                        PickList = string.Join(", ", group.Select(p => p.PickListName).Where(name => !string.IsNullOrEmpty(name)))
                    })
                    .ToList();

                pickListResult.AddRange(groupedBatchResult);
            }

            return pickListResult;
        }
    }
}
