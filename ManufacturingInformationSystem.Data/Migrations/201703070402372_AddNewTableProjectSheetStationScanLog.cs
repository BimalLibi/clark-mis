namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddNewTableProjectSheetStationScanLog : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ProjectSheetStationScanLog",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ProjectSheetId = c.Guid(nullable: false),
                        StationId = c.Guid(nullable: false),
                        ScannedById = c.Guid(nullable: false),
                        ScannedDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ProjectSheet", t => t.ProjectSheetId)
                .ForeignKey("dbo.ApplicationUser", t => t.ScannedById)
                .ForeignKey("dbo.Station", t => t.StationId)
                .Index(t => t.ProjectSheetId)
                .Index(t => t.StationId)
                .Index(t => t.ScannedById);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProjectSheetStationScanLog", "StationId", "dbo.Station");
            DropForeignKey("dbo.ProjectSheetStationScanLog", "ScannedById", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetStationScanLog", "ProjectSheetId", "dbo.ProjectSheet");
            DropIndex("dbo.ProjectSheetStationScanLog", new[] { "ScannedById" });
            DropIndex("dbo.ProjectSheetStationScanLog", new[] { "StationId" });
            DropIndex("dbo.ProjectSheetStationScanLog", new[] { "ProjectSheetId" });
            DropTable("dbo.ProjectSheetStationScanLog");
        }
    }
}
