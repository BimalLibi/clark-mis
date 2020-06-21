using ManufacturingInformationSystem.Entities.DTOModel;

namespace Service.Pattern.Service.ProductionStatusBoard
{
    public interface IProductionStatusBoardService
    {
        ProductionStatusBoardValidationDTO TaktTimeMTHTarget();
        ProductionStatusBoardValidationDTO TaktTimeYesterday();
        ProductionStatusBoardValidationDTO TaktTimeAverageMtd();


        ProductionStatusBoardValidationDTO ThisMonthGoal();
        ProductionStatusBoardValidationDTO ThisMonthRunRate();
        ProductionStatusBoardValidationDTO ThisMonthMTDActual();


        ProductionStatusBoardValidationDTO LineStopDailyGoal();
        ProductionStatusBoardValidationDTO LineStopYesterday();
        ProductionStatusBoardValidationDTO LineStopAveMTD();
        ProductionStatusBoardValidationDTO GetThisMonthProductionRate();
    }
}
