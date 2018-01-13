using ManufacturingInformationSystem.Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class ProjectSheetStationScanLogDTO
    {
        public Guid Id { get; set; }
        public Guid StationId { get; set; }
        public string Station { get; set; }
        public Guid ScannedById { get; set; }
        public string ScannedByUser { get; set; }
        public string ScannedDate { get; set; }
        public string Color { get; set; }
        public bool IsReasonVisible { get; set; }
        public List<CommentDTO> Comment { get; set; }
    }

    public class CommentDTO
    {
        public Guid Id { get; set; }
        public string Comment { get; set; }
        public Guid CommentById { get; set; }
        public string CommentByUser { get; set; }
        public DateTime CommentDate { get; set; }
        public List<Reason> Reason { get; set; }
    }
}
