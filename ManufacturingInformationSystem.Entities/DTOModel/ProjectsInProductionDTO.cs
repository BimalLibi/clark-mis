using LinqToExcel.Attributes;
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
    public class ProjectsInProductionDTO
    {
        // ProjectSheetId
        public Guid Id { get; set; }
        public string ProjectNumber { get; set; }
    }
}