namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CTWTTables : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.CTWTScheduleProcessingStage",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(maxLength: 50),
                        Caption = c.String(maxLength: 50),
                        SequenceNumber = c.Int(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.ProcessSheetCTWTSchedulePicklist",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ProjectSheetId = c.Guid(nullable: false),
                        PartNumber = c.String(),
                        Description = c.String(),
                        ColorOption = c.String(),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.ProjectSheet", t => t.ProjectSheetId)
                .Index(t => t.ProjectSheetId)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
            CreateTable(
                "dbo.ProcessSheetCTWTSchedulePicklistProcessingStage",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ProcessSheetCTWTSchedulePicklistId = c.Guid(nullable: false),
                        CTWTScheduleProcessingStageId = c.Guid(nullable: false),
                        IsCompleted = c.Boolean(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.CTWTScheduleProcessingStage", t => t.CTWTScheduleProcessingStageId)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.ProcessSheetCTWTSchedulePicklist", t => t.ProcessSheetCTWTSchedulePicklistId)
                .Index(t => t.ProcessSheetCTWTSchedulePicklistId)
                .Index(t => t.CTWTScheduleProcessingStageId)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
            CreateTable(
                "dbo.ProcessSheetCTWTSchedulePicklistProcessingStageLog",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ProcessSheetCTWTSchedulePicklistProcessingStageId = c.Guid(nullable: false),
                        IsCompleted = c.Boolean(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ProcessSheetCTWTSchedulePicklistProcessingStage", t => t.ProcessSheetCTWTSchedulePicklistProcessingStageId)
                .Index(t => t.ProcessSheetCTWTSchedulePicklistProcessingStageId)
                .Index(t => t.CreatedBy);
            
            CreateTable(
                "dbo.ProcessSheetCTWTScheduleProcessingStageStatus",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ProjectSheetId = c.Guid(nullable: false),
                        CTWTScheduleProcessingStageId = c.Guid(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.CTWTScheduleProcessingStage", t => t.CTWTScheduleProcessingStageId)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.ProjectSheet", t => t.ProjectSheetId)
                .Index(t => t.ProjectSheetId)
                .Index(t => t.CTWTScheduleProcessingStageId)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
            CreateTable(
                "dbo.ProcessSheetCTWTSchedules",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ProjectSheetId = c.Guid(nullable: false),
                        ScheduledDate = c.DateTime(nullable: false),
                        IsDisplayed = c.Boolean(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.ProjectSheet", t => t.ProjectSheetId)
                .Index(t => t.ProjectSheetId)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProcessSheetCTWTSchedules", "ProjectSheetId", "dbo.ProjectSheet");
            DropForeignKey("dbo.ProcessSheetCTWTSchedules", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProcessSheetCTWTSchedules", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProcessSheetCTWTScheduleProcessingStageStatus", "ProjectSheetId", "dbo.ProjectSheet");
            DropForeignKey("dbo.ProcessSheetCTWTScheduleProcessingStageStatus", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProcessSheetCTWTScheduleProcessingStageStatus", "CTWTScheduleProcessingStageId", "dbo.CTWTScheduleProcessingStage");
            DropForeignKey("dbo.ProcessSheetCTWTScheduleProcessingStageStatus", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProcessSheetCTWTSchedulePicklistProcessingStageLog", "ProcessSheetCTWTSchedulePicklistProcessingStageId", "dbo.ProcessSheetCTWTSchedulePicklistProcessingStage");
            DropForeignKey("dbo.ProcessSheetCTWTSchedulePicklistProcessingStageLog", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProcessSheetCTWTSchedulePicklistProcessingStage", "ProcessSheetCTWTSchedulePicklistId", "dbo.ProcessSheetCTWTSchedulePicklist");
            DropForeignKey("dbo.ProcessSheetCTWTSchedulePicklistProcessingStage", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProcessSheetCTWTSchedulePicklistProcessingStage", "CTWTScheduleProcessingStageId", "dbo.CTWTScheduleProcessingStage");
            DropForeignKey("dbo.ProcessSheetCTWTSchedulePicklistProcessingStage", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProcessSheetCTWTSchedulePicklist", "ProjectSheetId", "dbo.ProjectSheet");
            DropForeignKey("dbo.ProcessSheetCTWTSchedulePicklist", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProcessSheetCTWTSchedulePicklist", "CreatedBy", "dbo.ApplicationUser");
            DropIndex("dbo.ProcessSheetCTWTSchedules", new[] { "ModifiedBy" });
            DropIndex("dbo.ProcessSheetCTWTSchedules", new[] { "CreatedBy" });
            DropIndex("dbo.ProcessSheetCTWTSchedules", new[] { "ProjectSheetId" });
            DropIndex("dbo.ProcessSheetCTWTScheduleProcessingStageStatus", new[] { "ModifiedBy" });
            DropIndex("dbo.ProcessSheetCTWTScheduleProcessingStageStatus", new[] { "CreatedBy" });
            DropIndex("dbo.ProcessSheetCTWTScheduleProcessingStageStatus", new[] { "CTWTScheduleProcessingStageId" });
            DropIndex("dbo.ProcessSheetCTWTScheduleProcessingStageStatus", new[] { "ProjectSheetId" });
            DropIndex("dbo.ProcessSheetCTWTSchedulePicklistProcessingStageLog", new[] { "CreatedBy" });
            DropIndex("dbo.ProcessSheetCTWTSchedulePicklistProcessingStageLog", new[] { "ProcessSheetCTWTSchedulePicklistProcessingStageId" });
            DropIndex("dbo.ProcessSheetCTWTSchedulePicklistProcessingStage", new[] { "ModifiedBy" });
            DropIndex("dbo.ProcessSheetCTWTSchedulePicklistProcessingStage", new[] { "CreatedBy" });
            DropIndex("dbo.ProcessSheetCTWTSchedulePicklistProcessingStage", new[] { "CTWTScheduleProcessingStageId" });
            DropIndex("dbo.ProcessSheetCTWTSchedulePicklistProcessingStage", new[] { "ProcessSheetCTWTSchedulePicklistId" });
            DropIndex("dbo.ProcessSheetCTWTSchedulePicklist", new[] { "ModifiedBy" });
            DropIndex("dbo.ProcessSheetCTWTSchedulePicklist", new[] { "CreatedBy" });
            DropIndex("dbo.ProcessSheetCTWTSchedulePicklist", new[] { "ProjectSheetId" });
            DropTable("dbo.ProcessSheetCTWTSchedules");
            DropTable("dbo.ProcessSheetCTWTScheduleProcessingStageStatus");
            DropTable("dbo.ProcessSheetCTWTSchedulePicklistProcessingStageLog");
            DropTable("dbo.ProcessSheetCTWTSchedulePicklistProcessingStage");
            DropTable("dbo.ProcessSheetCTWTSchedulePicklist");
            DropTable("dbo.CTWTScheduleProcessingStage");
        }
    }
}
