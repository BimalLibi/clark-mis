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
    [Table("SequenceMigration")]
    public class SequenceMigration : IObjectState
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public DateTime MigrationDoneDate { get; set; }
        [Required]
        public DateTime MigrationForYear { get; set; }

        [ForeignKey("MigrationDoneByUser")]
        [Required]
        public Guid? MigrationDoneBy { get; set; }
        public virtual ApplicationUser MigrationDoneByUser { get; set; }

        [NotMapped]
        public ObjectState ObjectState
        {
            get;
            set;
        }
    }
}
