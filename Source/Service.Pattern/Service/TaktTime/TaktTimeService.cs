using Repository.Pattern.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service.TaktTime
{
    public class TaktTimeService:ITaktTimeService
    {
        private readonly ITaktTimeRepository _taktTimeRepository;
        public TaktTimeService(ITaktTimeRepository taktTimeRepository)
        {
            _taktTimeRepository = taktTimeRepository;
        }
        public IQueryable<ManufacturingInformationSystem.Entities.Model.TaktTime> GetAllTaktTime()
        {
            return _taktTimeRepository.TableAsNoTracking;
        }

    }
}
