using Repository.Infrastructure.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Events
{
    public class DeleteMISImportProjectEvent : IDomainEvent
    {
        public string ProjectNumber { get; set; }
        public int Result { get; set; }
    }
}
