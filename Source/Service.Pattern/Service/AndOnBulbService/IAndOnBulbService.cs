using ManufacturingInformationSystem.Entities.DTOModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service
{
    public interface IAndOnBulbService
    {
        bool ExecuteAction(Guid StationId, Guid IssueLevelId, BulbAction action);
        List<AndOnBulbDTO> GetStateOfAllLight();
        AndOnBulbDTO GetState(AndOnBulbDTO entity);
        bool TurnOffOnAllBulb(BulbAction action);
        void BulbBlink();
        void RestoreStaticData();
    }
}
