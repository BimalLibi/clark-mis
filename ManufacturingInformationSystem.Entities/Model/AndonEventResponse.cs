using Repository.Pattern.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.Model
{
    [Table("AndonEventResponse")]
    public class AndonEventResponse: IObjectState
    {
        public Guid Id { get; set; }
        [ForeignKey("AndOnEvent")]
        public Guid AndonEventId { get; set; }
        public DateTime ResponseAwaitingFromDateTime { get; set; }
        public DateTime? AndonStoppageDuration { get; set; }
        [ForeignKey("AndOnCategory")]
        public Guid? AndOnCategoryId { get; set; }
        [ForeignKey("AndOnIssueLevel")]
        public Guid AndOnIssueLevelId { get; set; }
        public DateTime? RespondedAtDateTime { get; set; }
        [ForeignKey("AndonIssueResponseType")]
        public Guid? AndonIssueResponseTypeId { get; set; }
        public string Comment { get; set; }
        [NotMapped]
        public ObjectState ObjectState
        {
            get;
            set;
        }
        public virtual AndOnEvent AndOnEvent { get; set; }
        public virtual AndOnCategory AndOnCategory { get; set; }
        public virtual AndOnIssueLevel AndOnIssueLevel { get; set; }
        public virtual AndonIssueResponseType AndonIssueResponseType { get; set; }
    }
}
