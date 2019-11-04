using Repository.Pattern.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.Model
{
    [Table("AndonEventResponseFlash")]
    public class AndonEventResponseFlash: IObjectState
    {
        public Guid Id { get; set; }
        [ForeignKey("AndOnStation")]
        public Guid AndonStationId { get; set; }
        public bool ShouldFlash { get; set; }
        [NotMapped]
        public ObjectState ObjectState
        {
            get;
            set;
        }
        public virtual AndOnStation AndOnStation { get; set; }
    }
}
