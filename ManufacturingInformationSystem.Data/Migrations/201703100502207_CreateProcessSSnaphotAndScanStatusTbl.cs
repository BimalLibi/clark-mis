namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreateProcessSSnaphotAndScanStatusTbl : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ProjectSheetStationScanSnapShot",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ProjectSheetStationScanLogId = c.Guid(nullable: false),
                        ProcessingStageId = c.Guid(nullable: false),
                        ScanStationId = c.Guid(nullable: false),
                        SequenceNumber = c.Int(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        CreatedDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ProcessingStage", t => t.ProcessingStageId)
                .ForeignKey("dbo.ProjectSheetStationScanLog", t => t.ProjectSheetStationScanLogId)
                .ForeignKey("dbo.Station", t => t.ScanStationId)
                .Index(t => t.ProjectSheetStationScanLogId)
                .Index(t => t.ProcessingStageId)
                .Index(t => t.ScanStationId)
                .Index(t => t.CreatedBy);
            
            CreateTable(
                "dbo.ScanStatus",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(nullable: false, maxLength: 20),
                        Caption = c.String(nullable: false, maxLength: 20),
                        IsActive = c.Boolean(nullable: false),
                        ColorCode = c.String(maxLength: 10),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ScanStatus", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ScanStatus", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetStationScanSnapShot", "ScanStationId", "dbo.Station");
            DropForeignKey("dbo.ProjectSheetStationScanSnapShot", "ProjectSheetStationScanLogId", "dbo.ProjectSheetStationScanLog");
            DropForeignKey("dbo.ProjectSheetStationScanSnapShot", "ProcessingStageId", "dbo.ProcessingStage");
            DropForeignKey("dbo.ProjectSheetStationScanSnapShot", "CreatedBy", "dbo.ApplicationUser");
            DropIndex("dbo.ScanStatus", new[] { "ModifiedBy" });
            DropIndex("dbo.ScanStatus", new[] { "CreatedBy" });
            DropIndex("dbo.ProjectSheetStationScanSnapShot", new[] { "CreatedBy" });
            DropIndex("dbo.ProjectSheetStationScanSnapShot", new[] { "ScanStationId" });
            DropIndex("dbo.ProjectSheetStationScanSnapShot", new[] { "ProcessingStageId" });
            DropIndex("dbo.ProjectSheetStationScanSnapShot", new[] { "ProjectSheetStationScanLogId" });
            DropTable("dbo.ScanStatus");
            DropTable("dbo.ProjectSheetStationScanSnapShot");
        }
    }
}
