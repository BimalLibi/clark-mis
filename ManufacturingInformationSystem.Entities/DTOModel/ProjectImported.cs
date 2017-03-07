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
    public class ProjectImported
    {
        public string ProjectNumber { get; set; }
        public string TruckModel { get; set; }
        public DateTime PlannedStartDate { get; set; }
        public string SRNumber { get; set; }
        public DateTime PlannedFinishedDate { get; set; }
        public string SalesOrder { get; set; }
        public  DateTime PromiseDate { get; set; }
        public decimal CostPrice { get; set; }
    }

}
