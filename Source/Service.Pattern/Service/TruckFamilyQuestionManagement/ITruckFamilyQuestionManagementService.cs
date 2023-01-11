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
    public interface ITruckFamilyQuestionManagementService
    {
        IQueryable<TruckFamilyQualityModuleQuestion> GetAllQuestion();
        IQueryable<QuestionType> GetAllQuestionType();
        IQueryable<QAQuestionCategory> GetAllQAQuestionCategory();
        IQueryable<QAQuestionSeverity> GetAllQAQuestionSeverity();
        List<QAModuleDTO> GetFamilyModule(Guid id);
        TruckFamilyQualityModuleQuestion GetById(Guid id);
        ValidationDTO Edit(QuestionDTO entity);
        ValidationDTO CreateRangeForAllModel(QuestionDTO entity, bool continueWithAnotherOperation = false);
        ValidationDTO CreateRangePerModel(QuestionDTO entity, bool continueWithAnotherOperation = false);
        ValidationDTO Create(QuestionDTO entity, bool continueWithAnotherOperation = false);
        ValidationDTO Delete(Guid id);
        ValidationDTO EditReorder(QAQuestionListDTO entity, Guid questionSetId, bool continueWithAnotherOperation = false);

        ValidationDTO ChangeQuestionStatus(Guid truckFamilyQualityModuleQuestionId, bool continueWithAnotherOperation = false);
        ValidationDTO ChangeQuestionValidationTypeStatus(Guid truckFamilyQualityModuleQuestionId, bool continueWithAnotherOperation = false);
        ValidationDTO ApplyCurrentQuestionSetToProjects(List<Guid> truckFamilyQualityModuleQuestionIds, List<Guid> projectIds, string operation, List<TruckModelQuestionRangeDTO> truckModelQuestionRanges, Guid? truckFamilyQualityModuleQuestionSetId, int sequenceNumber = 0);
        List<ProjectSheet> GetProjectSheetsOnProduction(List<Guid> truckFamilyQualityModuleQuestionIds);
        List<ProjectsInProductionDTO> GetProjectSheetsInProductionByTruckFamily(List<Guid> truckFamilyQualityModuleQuestionIds, string truckFamilyName);

        List<TruckFamilyQualityModuleQuestion> GetQuestionsByQualityModuleAndModelFamily(string qualityModule, string modelFamily);
        List<TruckFamilyQualityModuleQuestion> GetQuestionsByQualityModuleAndModelFamilyAndSeverities(string qualityModule, string modelFamily, string severities);
        List<ProjectSheet> GetProjectSheetsInProductionByTruckFamily(List<Guid> truckFamilyQualityModuleQuestionIds);
    }
}
