using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.Entities.DTOModel;
using Repository.Identity;
using Repository.Pattern.Infrastructure.Core;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Data.Entity.Infrastructure;
using System.Data.Entity;
using Newtonsoft.Json;

namespace Service.Pattern.Service
{
    public class AndOnService : IAndOnService
    {
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IAndOnStationRepository _andOnStationRepository;
        private readonly IAndOnStationStatusRepository _andOnStationStatusRepository;
        private readonly IAndOnColorRepository _andOnColorRepository;
        //private readonly IAddON_andOnStationStatusRepository;



        public AndOnService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IAndOnStationRepository andOnStationRepository,
            IAndOnStationStatusRepository andOnStationStatusRepository,
            IAndOnColorRepository andOnColorRepository
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            _andOnStationRepository = andOnStationRepository;
            _andOnStationStatusRepository = andOnStationStatusRepository;
            _andOnColorRepository = andOnColorRepository;

        }

        #endregion

        #region Sation
        public IQueryable<AndOnDTO> GetAllAndOnStation()
        {
            var color = _andOnColorRepository.GetAllQueryable().Where(s => s.IssueLevelName == "Green").FirstOrDefault();
            var colorId = color.Id;
            IQueryable<AndOnStation> andOnStation = _andOnStationRepository.GetAllQueryable();
            IQueryable<AndOnStationStatus> andOnStationStatus = _andOnStationStatusRepository.GetAllQueryable();
            IQueryable<AndOnDTO> test = andOnStation.GroupJoin(andOnStationStatus, a => a.Id,
                    b => b.AndOnStationId,
                    (a, b) => new AndOnDTO()
                    {
                        AndOnLocation = a.AndOnLocation,
                        AndOnLocationId = a.AndOnLocationId,
                       
                        Code = a.Code,
                        CreatedBy = a.CreatedBy,
                        CreatedById = a.CreatedById,
                        CreatedDate = a.CreatedDate,
                        Id = a.Id,
                        IsActive = a.IsActive,
                        ModifiedBy = a.ModifiedBy,
                        ModifiedById = a.ModifiedById,
                        ModifiedDate = a.ModifiedDate,
                        Name = a.Name,

                        AndOnIssueLevel = b.Select(s => s.AndOnIssueLevel).FirstOrDefault(),
                       
                        AndOnIssueLevelId = (b.Select(s => s.AndOnIssueLevelId).FirstOrDefault() != Guid.Empty) ? b.Select(s => s.AndOnIssueLevelId).FirstOrDefault() : colorId,
                    
                        AndOnStationId = b.Select(s => s.AndOnStationId).FirstOrDefault(),

                        CreatedBy_ForStatus = b.Select(s => s.CreatedBy).FirstOrDefault(),

                        CreatedById_ForStatus = b.Select(s => s.CreatedById).FirstOrDefault(),
                        CreatedDate_ForStatus = b.Select(s => s.CreatedDate).FirstOrDefault(),
                        IssueStartTime = b.Select(s => s.IssueStartTime).FirstOrDefault(),
                        ModifiedBy_ForStatus = b.Select(s => s.ModifiedBy).FirstOrDefault(),
                        ModifiedById_ForStatus = b.Select(s => s.ModifiedById).FirstOrDefault(),
                        ModifiedDate_ForStatus = b.Select(s => s.ModifiedDate).FirstOrDefault()

                    });

            return test;


        }



        #endregion

    }
}
