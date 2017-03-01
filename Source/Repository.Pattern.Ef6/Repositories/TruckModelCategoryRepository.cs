
using ManufacturingInformationSystem.Entities.Model;
using Repository.Identity;
using Repository.Pattern.DataContext;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Pattern.Ef6.Repositories
{
    public class TruckModelCategoryRepository : Repository<TruckModelCategory>,ITruckModelCategoryRepository
    {
        public TruckModelCategoryRepository(IDataContextAsync context, IUnitOfWorkAsync unitOfWork)
            :base(context, unitOfWork)
        {

        }
    }
}
