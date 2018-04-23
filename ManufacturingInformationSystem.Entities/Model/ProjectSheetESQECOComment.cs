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
    [Table("ProjectSheetECOComment")]
    public class ProjectSheetESQECOComment : IObjectState
    {
        public Guid Id { get; set; }
       
        [Required]
        public string Comment { get; set; }
        public DateTime CommentDate { get; set; }

        [ForeignKey("ProjectSheet")]
        public Guid ProjectSheetId { get; set; }
        public virtual ProjectSheet ProjectSheet { get; set; }


        [NotMapped]
        public ObjectState ObjectState
        {
            get;
            set;
        }
    }
}
