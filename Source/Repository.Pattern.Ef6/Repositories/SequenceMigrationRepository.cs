using ManufacturingInformationSystem.Entities.Model;
using Repository.Pattern.DataContext;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;

namespace Repository.Pattern.Ef6.Repositories
{
    public class SequenceMigrationRepository : Repository<SequenceMigration>, ISequenceMigrationRepository
    {
        public SequenceMigrationRepository(IDataContextAsync context, IUnitOfWorkAsync unitOfWork)
            :base(context, unitOfWork)
        {

        }
    }
}
