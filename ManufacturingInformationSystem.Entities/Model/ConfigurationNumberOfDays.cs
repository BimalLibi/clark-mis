using Repository.Identity;
using Repository.Pattern.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.Model
{
    [Table("ConfigurationNumberOfDays")]
    public class ConfigurationNumberOfDays : IObjectState
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [StringLength(200)]
        public string KeyDisplayName { get; set; }

        [Required]
        [StringLength(200)]
        public string KeySystemName { get; set; }

        [Required]
        [StringLength(20)]
        public string KeyValue { get; set; }

        [NotMapped]
        public ObjectState ObjectState
        {
            get;
            set;
        }
    }
}
