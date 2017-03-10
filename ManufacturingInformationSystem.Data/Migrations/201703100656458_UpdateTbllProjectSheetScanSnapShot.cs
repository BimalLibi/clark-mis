namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateTbllProjectSheetScanSnapShot : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ProjectSheetStationScanSnapShot", "ScanStationId", "dbo.Station");
            DropIndex("dbo.ProjectSheetStationScanSnapShot", new[] { "ScanStationId" });
            AddColumn("dbo.ProjectSheetStationScanSnapShot", "ScanStatusId", c => c.Guid(nullable: false));
            CreateIndex("dbo.ProjectSheetStationScanSnapShot", "ScanStatusId");
            AddForeignKey("dbo.ProjectSheetStationScanSnapShot", "ScanStatusId", "dbo.ScanStatus", "Id");
            DropColumn("dbo.ProjectSheetStationScanSnapShot", "ScanStationId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ProjectSheetStationScanSnapShot", "ScanStationId", c => c.Guid(nullable: false));
            DropForeignKey("dbo.ProjectSheetStationScanSnapShot", "ScanStatusId", "dbo.ScanStatus");
            DropIndex("dbo.ProjectSheetStationScanSnapShot", new[] { "ScanStatusId" });
            DropColumn("dbo.ProjectSheetStationScanSnapShot", "ScanStatusId");
            CreateIndex("dbo.ProjectSheetStationScanSnapShot", "ScanStationId");
            AddForeignKey("dbo.ProjectSheetStationScanSnapShot", "ScanStationId", "dbo.Station", "Id");
        }
    }
}
