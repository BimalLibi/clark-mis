using System.ComponentModel.DataAnnotations;
using Repository.Pattern.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.Model
{
    [Table("UserType")]
    public class UserType : IObjectState
    {
        public Guid Id { get; set; }
        public string Name { get; set; }


        [NotMapped]
        public ObjectState ObjectState
        {
            get;
            set;
        }
    }
}
