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
        private readonly IAndOnEventRepository _andOnEventRepository;
      



        public AndOnService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IAndOnStationRepository andOnStationRepository,
            IAndOnStationStatusRepository andOnStationStatusRepository,
            IAndOnColorRepository andOnColorRepository,
            IAndOnEventRepository andOnEventRepository
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            _andOnStationRepository = andOnStationRepository;
            _andOnStationStatusRepository = andOnStationStatusRepository;
            _andOnColorRepository = andOnColorRepository;
            _andOnEventRepository = andOnEventRepository;

        }

        #endregion

        #region Sation
        public List<LocationMapDTO> GetAllAndOnStation()
        {
            var color = _andOnColorRepository.GetAllQueryable().Where(s => s.IssueLevelName == "Green").FirstOrDefault();
            var colorId = color.Id;
            IQueryable<AndOnStation> andOnStation = _andOnStationRepository.GetAllQueryable();
            IQueryable<AndOnStationStatus> andOnStationStatus = _andOnStationStatusRepository.GetAllQueryable();
            var stationList = andOnStation.GroupJoin(andOnStationStatus, a => a.Id,
                    b => b.AndOnStationId,
                    (a, b) => new AndOnDTO()
                    {
                        AndOnLocation = a.AndOnLocation,
                        AndOnLocationId = a.AndOnLocationId,
                        Code = a.Code,                                              
                        AndOnIssueLevel = b.Select(s => s.AndOnIssueLevel).FirstOrDefault(),
                        
                        AndOnIssueLevelId = (b.Select(s => s.AndOnIssueLevelId).FirstOrDefault() != Guid.Empty) ? b.Select(s => s.AndOnIssueLevelId).FirstOrDefault() : colorId,
                    
                        AndOnStationId = b.Select(s => s.AndOnStationId).FirstOrDefault(),
                        IssueStartTime=b.Select(s=>s.IssueStartTime).FirstOrDefault()
                    
                    }).ToList();

            var eventList = _andOnEventRepository.GetAllQueryable().Where(s => s.IsResolved == true).Select(s => new
            {
                AndOnLocationId = s.AndOnStation.AndOnLocationId,
                AndOnLocation = s.AndOnStation.AndOnLocation,
                IssuedStartTime = Time(s.IssueStartTime.ToString("HH:mm:ss")),
                IssuedEndTime = Time(s.IssueEndTime.Value.ToString("HH:mm:ss")),
                IsResolved = s.IsResolved,
                Statiion = s.AndOnStationId,
                Stat = s.AndOnStation


            });
            var eventListWithTime = _andOnEventRepository.GetAllQueryable().Where(s => s.IsResolved == true);
            var locationList = eventList.GroupBy(L => new { L.AndOnLocationId, L.AndOnLocation }).Select(g => new
            {
                AndOnLocationId = g.Key.AndOnLocationId,
                AndOnLocation = g.Key.AndOnLocation,
                IssueResolved = g.Count(s => s.IsResolved.Value),
                TotalTime = TimeFormat(g.Sum(s => s.IssuedEndTime - s.IssuedStartTime)),


            });



            List<LocationMapDTO> locationMapList = new List<LocationMapDTO>();
            foreach(var lL in locationList)
            {
                var data = new LocationMapDTO();
                data.LocationId = lL.AndOnLocationId;
                data.Station = stationList.Where(q => q.AndOnLocationId == lL.AndOnLocationId).ToList();
                data.Duration = lL.TotalTime;
                data.FullCycleCount = lL.IssueResolved.ToString();
                locationMapList.Add(data);
           
            }


            return locationMapList;


        }


 
        public Int64 Time(string Time)
        {
            TimeSpan ts = TimeSpan.Parse(Time);
            double totalMillisecon = ts.TotalMilliseconds;

            Int64 startTimeMillisecond = Convert.ToInt64(totalMillisecon);


            return startTimeMillisecond;


        }
        public string TimeFormat(Int64 timeelapsed)
        {

            var seconds = timeelapsed / 1000;
       
            var hours = Convert.ToInt64(seconds / 3600); 
            seconds = seconds % 3600; 
        
            var minutes = Convert.ToInt64(seconds / 60); 
            
            seconds = seconds % 60;


            return hours.ToString() + ':' + minutes + ':' + seconds;


        }
        #endregion

    }
   
}
