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
        //For Project Sheet Import
        public string TruckModel { get; set; }

        //For Project Sheet Sync
        public string Truck_Model { get; set; }
        public DateTime PlannedStartDate { get; set; }
        public string SRNumber { get; set; }

        public string SerialNumber { get; set; }
        public DateTime PlannedFinishedDate { get; set; }
        public int? SalesOrder { get; set; }
        public  DateTime PromiseDate { get; set; }
        public double? CostPrice { get; set; }
        public string SOLD_FS { get; set; }
    }

}
