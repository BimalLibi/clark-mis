namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdatingProjectSheetScanLogComment : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ProjectSheetScanLogComment", "ProjectSheetStationScanLogId", "dbo.ProjectSheetScanLogComment");
            AddForeignKey("dbo.ProjectSheetScanLogComment", "ProjectSheetStationScanLogId", "dbo.ProjectSheetStationScanLog", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProjectSheetScanLogComment", "ProjectSheetStationScanLogId", "dbo.ProjectSheetStationScanLog");
            AddForeignKey("dbo.ProjectSheetScanLogComment", "ProjectSheetStationScanLogId", "dbo.ProjectSheetScanLogComment", "Id");
        }
    }
}
