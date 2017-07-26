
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
    [Table("MISImport")]
    public class MISImport : IObjectState
    {
        [Required]
        public Guid Id { get; set; }
        public string ProjectNumber { get; set; }
        public string TruckModel { get; set; }
        public DateTime PlannedStartDate { get; set; }
        public DateTime PlannedFinishedDate { get; set; }
        public DateTime PromiseDate { get; set; }
        public double? CostPrice { get; set; }
        public int? SalesOrder { get; set; }
        public string SRNumber { get; set; }
        public string SOLD_FS { get; set; }

        [Required]
        public Guid CreatedBy { get; set; }
        public virtual ApplicationUser CreatedByUser { get; set; }
        [ForeignKey("ModifiedByUser")]
        public Guid? ModifiedBy { get; set; }
        public virtual ApplicationUser ModifiedByUser { get; set; }
        
        [Required]
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        [NotMapped]
        public ObjectState ObjectState
        {
            get;
            set;
        }
    }
}
