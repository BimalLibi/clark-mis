using Repository.Infrastructure.Infrastructure;
using Repository.Pattern.Repositories;
using Service.Pattern.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.EventHandler
{
    public class DeleteMISImportProjectEventHandler: IDomainHandler<DeleteMISImportProjectEvent>
    {
        private readonly IStoredProcedureRepository _storedProcedureRepository;
        public DeleteMISImportProjectEventHandler(IStoredProcedureRepository storedProcedureRepository)
        {
            this._storedProcedureRepository = storedProcedureRepository;
        }
        public void Handle(DeleteMISImportProjectEvent @event)
        {
           @event.Result = this._storedProcedureRepository.DeleteMISImportProjectNumber(@event.ProjectNumber);
        }
    }
}
