using Repository.Pattern.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service
{
    public class TruckFamilyService : ITruckFamilyService
    {
        private readonly ITruckModelRepository _truckModelRepository;
        public TruckFamilyService(
                ITruckModelRepository truckModelRepository
            )
        {
            this._truckModelRepository = truckModelRepository;
        }

        public List<string> GetTruckFamily()
        {
            return this._truckModelRepository.TableAsNoTracking.OrderBy(c => c.TruckFamilyName).Select(c => c.TruckFamilyName).Distinct().ToList();
        }
    }
}
