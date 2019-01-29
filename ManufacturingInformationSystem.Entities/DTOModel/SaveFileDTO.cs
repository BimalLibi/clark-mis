using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class SaveFileDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string UploadPath { get; set; }
    }

}
