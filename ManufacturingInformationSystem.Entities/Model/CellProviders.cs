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
    [Table("CellProvider")]
    public class CellProvider : IObjectState
    {
        public Guid Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Code { get; set; }
        [Required]
        [MaxLength(50)]
        public string CellphoneProviderName { get; set; }
     
        [MaxLength(200)]
        public string SMSDomain { get; set; }
        [MaxLength(200)]
        public string ProviderSetting { get; set; }
        public bool IsActive { get; set; }
        [ForeignKey("CreatedBy")]
        public Guid CreatedById { get; set; }
        public DateTime CreatedDate { get; set; }

        public virtual ApplicationUser CreatedBy { get; set; }
        [NotMapped]
        public ObjectState ObjectState
        {
            get;
            set;
        }
    }
}
