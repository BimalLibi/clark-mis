using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class VariantOptionDTO
    {
        public int SequenceNumber { get; set; }
        public string ProductFeature { get; set; }
        public string Description { get; set; }
        public string Option { get; set; }
        public string OptionDescription { get; set; }
    }
    public class PickListDTO
    {
        public string Warehouse { get; set; }
        public int ProductionOrder { get; set; }
        public string Operation { get; set; }
        public string Item { get; set; }
        public string Unit { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
    }
    public class CBOMDTO
    {
        public int Position { get; set; }
        public string Item { get; set; }
        public string Description { get; set; }
        public string Revision { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
        public string Unit { get; set; }
    }
    public class VariantOptionPdfDTO
    {
        public string ProjectNumber { get; set; }
        public List<VariantOptionDTO> variantOptionDTO { get; set; }
        public string DateTime { get; set; }
    }
}
