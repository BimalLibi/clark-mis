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
    public class ProjectGoals
    {
        public string name { get; set; }
        public string classLine { get; set; }
        public string model { get; set; }
        public int sequenceNumber { get; set; }
        public DateTime? plannedDate { get; set; }
        public string currentStation { get; set; }
        public string projectNumber { get; set; }
        public DateTime? actualSetDate { get; set; }
        public DateTime? actualOfflineDate { get; set; }
        public bool isDisplayed { get; set; }

        public IEnumerable<StationDTO> stations { get; set; }
    }

    public class ProjectGoalsDTO
    {
        public List<ProjectGoals> plannedSetGoals { get; set; }
        public List<ProjectGoals> plannedOfflineGoals { get; set; }
        public List<ProjectGoals> plannedGoals { get; set; }
    }

    public class StationDTO
    {
        public string name { get; set; }
        public string status { get; set; }
        public string color { get; set; }
        public int orderNumber { get; set; }
    }

    public class MonthlyProjectGoals
    {
        public string className { get; set; }
        public int planned { get; set; }
        public int completed { get; set; }
        public int left { get; set; }
        public int productionGoal { get; set; }
        public int MTDPlan { get; set; }
        public int MTDActual { get; set; }
        public int VarianceToPlan { get; set; }
    }

}
