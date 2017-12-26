using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service.AndonStationBulb
{
    public interface IAndOnStationBulbService
    {
        IQueryable<AndOnStation> GetAllAndOnStationId();
        IQueryable<AndOnStationBulbDTO> GetAll();
        AndOnStationBulb GetById(Guid id);
        ValidationDTO CreateAndOnStationBulb(AndOnStationBulb entity);
        ValidationDTO UpdateAndOnStationBulb(AndOnStationBulb entity);
        ValidationDTO DeleteAndOnStationBulb(Guid id);
        IList<AndOnStationBulbStatusDTO> GetBulbLatestStatus();
    }
}
