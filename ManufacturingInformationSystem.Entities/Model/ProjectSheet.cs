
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
    [Table("ProjectSheet")]
    public class ProjectSheet : IObjectState
    {
        [Required]
        public Guid Id { get; set; }
        public int SequenceNumber { get; set; }

        [Required]
        [StringLength(50)]
        public string ProjectNumber { get; set; }

        //[Required]
        [StringLength(50)]
        public string SerialNumber { get; set; }

       
        public DateTime? PlannedSetDate { get; set; }
        public DateTime? ActualSetDate { get; set; }

        public DateTime? PlannedOfflineDate { get; set; }
        public DateTime? ActualOfflineDate { get; set; }

        public DateTime? ProductionCompleteDate { get; set; }
        public DateTime? ProjectCloseDate { get; set; }

        //[Required]
        public DateTime? PromiseDate { get; set; }

        [Required(ErrorMessage="Truck model is required")]
        [ForeignKey("TruckModel")]
        public Guid TruckModelId { get; set; }

        public virtual TruckModel TruckModel { get; set; }

        [StringLength(10)]
        public string SOLDFS { get; set; }

        [Required]
        //[DecimalPrecision(20,15)]
        public Decimal EstimatedCost { get; set; }

        //[Required]
        [ForeignKey("ProductionOrdersStatus")]
        public Guid? ProductionOrdersStatusId { get; set; }

        public virtual ProductionOrdersStatus ProductionOrdersStatus { get; set; }

        //[Required]
        [ForeignKey("JobCard")]
        public Guid? JobCardId { get; set; }

        public virtual JobCard JobCard { get; set; }

        //[StringLength(50)]
        public string Notes { get; set; }

        //[StringLength(50)]
        public string MFGNotes { get; set; }

        [StringLength(50)]
        //[RegularExpression("^(?=.*[a-zA-Z])(?=.*[0-9])[a-zA-Z0-9]+$", ErrorMessage = "Please enter only aplhanumeric characters")]
        [RegularExpression("^[a-zA-Z\\d]+[-a-zA-Z\\d]+[a-zA-Z\\d]+$", ErrorMessage = "Please enter only aplhanumeric characters")]
        public string BarcodeNumber { get; set; }

        public string Keywords { get; set; }

        [ForeignKey("CurrentStation")]
        public Guid? CurrentStationId { get; set; }

        public virtual Station CurrentStation { get; set; }

        public DateTime? CurrentStationDate { get; set; }

        [ForeignKey("CreatedByUser")]

        [Required]
        public Guid CreatedBy { get; set; }
        public virtual ApplicationUser CreatedByUser { get; set; }
        [ForeignKey("ModifiedByUser")]
        public Guid? ModifiedBy { get; set; }
        public virtual ApplicationUser ModifiedByUser { get; set; }
        
        [Required]
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool? IsFinalApprove { get; set; }

        public bool? IsECO { get; set; }
        public string ECOComment { get; set; }

        [NotMapped]
        public ObjectState ObjectState
        {
            get;
            set;
        }
    }
}
