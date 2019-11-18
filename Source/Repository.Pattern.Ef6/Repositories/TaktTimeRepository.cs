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
    public class TaktTimeRepository : Repository<ManufacturingInformationSystem.Entities.Model.TaktTime>, ITaktTimeRepository
    {
        public TaktTimeRepository(IDataContextAsync context, IUnitOfWorkAsync unitOfWork)
           : base(context, unitOfWork)
        {

        }
    }
}
