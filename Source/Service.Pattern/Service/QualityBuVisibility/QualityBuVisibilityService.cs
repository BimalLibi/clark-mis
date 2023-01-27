using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Pattern.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service.QualityBuVisibility
{

    public class QualityBuVisibilityService : IQualityBuVisibilityService
    {

        private readonly IProcessingStageRepository _processStageRepo;
        private readonly IProjectSheetRepository _projectSheetRepository;
        private readonly IStoredProcedureRepository _storeProcedureRepository;
        private readonly IProjectSheetStationScanLogRepository _projectSheetStationScanLogRepository;
        private readonly ITruckModelCategoryRepository _truckModelCategoryRepository;
        private readonly ITruckModelRepository _TruckModelRepository;
        public QualityBuVisibilityService(IProcessingStageRepository processStageRepo,
                                          IStoredProcedureRepository storeProcedureRepository,
                                          IProjectSheetStationScanLogRepository projectSheetStationScanLogRepository,
                                          ITruckModelCategoryRepository truckModelCategoryRepository,
                                          ITruckModelRepository truckModelRepository)
        {
            _processStageRepo = processStageRepo;
            _storeProcedureRepository = storeProcedureRepository;
            _projectSheetStationScanLogRepository = projectSheetStationScanLogRepository;
            _truckModelCategoryRepository = truckModelCategoryRepository;
            _TruckModelRepository = truckModelRepository;
        }

        public List<OfflineCompletedDto> GetCompletedOfflineStation()
        {
            try
            {
                var _allStage = _processStageRepo.TableAsNoTracking;
                // var _lastStage = _allStage.OrderByDescending(x => x.SequenceNumber).FirstOrDefault();

                var stages = (from x in _allStage.Where(x => x.Name != "Closed Station")
                         select new StationDTO()
                         {
                             name = x.Name,
                             status = "NoAction",
                             color = "",
                             orderNumber = x.SequenceNumber
                         }).ToList();


                var query = _storeProcedureRepository.GetProjectSetAndOfflineGoals()
                .GroupBy(x => x.projectSheetId).Select(x => new OfflineCompletedDto()
                {
                    ProjectSheetId = x.FirstOrDefault().projectSheetId,
                    Name = x.FirstOrDefault().name,
                    ClassLine = x.FirstOrDefault().classLine,
                    Model = x.FirstOrDefault().model,
                    SequenceNumber = x.FirstOrDefault().sequenceNumber,
                    CurrentStation = x.FirstOrDefault().currentStation,
                    ProjectNumber = x.FirstOrDefault().projectNumber,
                    IsDisplayed = x.FirstOrDefault().isDisplayed,
                    processStageName = x.FirstOrDefault().processStageName,                   

                    Stations = (x.Where(y => y.orderNumber != 0 ).OrderBy(zz => zz.orderNumber).Select(st => new StationDTO()
                    {
                        name = st.processStageName,
                        status = st.status,
                        color = st.color,
                        orderNumber = st.orderNumber
                    }).Concat(
                                 (from a in stages
                                  where !(x.Select(st => st.processStageName))
                                   .Contains(a.name)
                                  select a)
                             )).OrderBy(zz => zz.orderNumber).Where(y => y.name != "Closed Station").ToList()
                }).ToList();

                return query;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<OfflineCompletedDto> GetCompletedRecheckStation()
        {
            throw new NotImplementedException();
        }

        public List<OfflineCompletedDto> GetInitialScanAdjStation()
        {
            throw new NotImplementedException();
        }
    }
}
