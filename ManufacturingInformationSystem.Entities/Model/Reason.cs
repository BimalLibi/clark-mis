using Repository.Pattern.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.Model
{
    [Table("Reason")]
    public class Reason : IObjectState
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Caption { get; set; }
        public int DisplayOrder { get; set; }


        [NotMapped]
        public ObjectState ObjectState
        {
            get;
            set;
        }
    }
}
