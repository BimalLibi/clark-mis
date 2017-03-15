using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Identity;
using System.Web;

namespace Service.Pattern.Service
{
    public interface IEngineerProjectSheetDetailService
    {
        List<VariantOptionDTO> GetRelevantVariantOptionByProjectSheet(string projectNumberId);
        List<CBOMDTO> GetRelevantCBOMByProjectSheet(string projectNumberId);
        List<PickListDTO> GetRelevantPickListByProjectSheet(string projectNumberId);
    }
}
