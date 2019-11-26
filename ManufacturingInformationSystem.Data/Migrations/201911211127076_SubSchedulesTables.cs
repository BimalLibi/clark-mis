namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SubSchedulesTables : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ProcessSheetSubSchedulePicklist",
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
                        CreatedByUser_Id = c.Guid(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedByUser_Id)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.ProjectSheet", t => t.ProjectSheetId)
                .Index(t => t.ProjectSheetId)
                .Index(t => t.ModifiedBy)
                .Index(t => t.CreatedByUser_Id);
            
            CreateTable(
                "dbo.ProcessSheetSubSchedulePicklistProcessingStage",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ProcessSheetSubSchedulePicklistId = c.Guid(nullable: false),
                        SubScheduleProcessingStageId = c.Guid(nullable: false),
                        IsCompleted = c.Boolean(nullable: false),
                        IsRequired = c.Boolean(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                        CreatedByUser_Id = c.Guid(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedByUser_Id)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.ProcessSheetSubSchedulePicklist", t => t.ProcessSheetSubSchedulePicklistId)
                .ForeignKey("dbo.SubScheduleProcessingStage", t => t.SubScheduleProcessingStageId)
                .Index(t => t.ProcessSheetSubSchedulePicklistId)
                .Index(t => t.SubScheduleProcessingStageId)
                .Index(t => t.ModifiedBy)
                .Index(t => t.CreatedByUser_Id);
            
            CreateTable(
                "dbo.SubScheduleProcessingStage",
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
                "dbo.ProcessSheetSubSchedulePicklistProcessingStageLog",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ProcessSheetSubSchedulePicklistProcessingStageId = c.Guid(nullable: false),
                        IsCompleted = c.Boolean(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedDate = c.DateTime(nullable: false),
                        CreatedByUser_Id = c.Guid(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedByUser_Id)
                .ForeignKey("dbo.ProcessSheetSubSchedulePicklistProcessingStage", t => t.ProcessSheetSubSchedulePicklistProcessingStageId)
                .Index(t => t.ProcessSheetSubSchedulePicklistProcessingStageId)
                .Index(t => t.CreatedByUser_Id);
            
            CreateTable(
                "dbo.ProcessSheetSubScheduleProcessingStageStatus",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ProjectSheetId = c.Guid(nullable: false),
                        SubScheduleProcessingStageId = c.Guid(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                        CreatedByUser_Id = c.Guid(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedByUser_Id)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.ProjectSheet", t => t.ProjectSheetId)
                .ForeignKey("dbo.SubScheduleProcessingStage", t => t.SubScheduleProcessingStageId)
                .Index(t => t.ProjectSheetId)
                .Index(t => t.SubScheduleProcessingStageId)
                .Index(t => t.ModifiedBy)
                .Index(t => t.CreatedByUser_Id);
            
            CreateTable(
                "dbo.ProcessSheetSubSchedules",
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
                        CreatedByUser_Id = c.Guid(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedByUser_Id)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.ProjectSheet", t => t.ProjectSheetId)
                .Index(t => t.ProjectSheetId)
                .Index(t => t.ModifiedBy)
                .Index(t => t.CreatedByUser_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProcessSheetSubSchedules", "ProjectSheetId", "dbo.ProjectSheet");
            DropForeignKey("dbo.ProcessSheetSubSchedules", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProcessSheetSubSchedules", "CreatedByUser_Id", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProcessSheetSubScheduleProcessingStageStatus", "SubScheduleProcessingStageId", "dbo.SubScheduleProcessingStage");
            DropForeignKey("dbo.ProcessSheetSubScheduleProcessingStageStatus", "ProjectSheetId", "dbo.ProjectSheet");
            DropForeignKey("dbo.ProcessSheetSubScheduleProcessingStageStatus", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProcessSheetSubScheduleProcessingStageStatus", "CreatedByUser_Id", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProcessSheetSubSchedulePicklistProcessingStageLog", "ProcessSheetSubSchedulePicklistProcessingStageId", "dbo.ProcessSheetSubSchedulePicklistProcessingStage");
            DropForeignKey("dbo.ProcessSheetSubSchedulePicklistProcessingStageLog", "CreatedByUser_Id", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProcessSheetSubSchedulePicklistProcessingStage", "SubScheduleProcessingStageId", "dbo.SubScheduleProcessingStage");
            DropForeignKey("dbo.ProcessSheetSubSchedulePicklistProcessingStage", "ProcessSheetSubSchedulePicklistId", "dbo.ProcessSheetSubSchedulePicklist");
            DropForeignKey("dbo.ProcessSheetSubSchedulePicklistProcessingStage", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProcessSheetSubSchedulePicklistProcessingStage", "CreatedByUser_Id", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProcessSheetSubSchedulePicklist", "ProjectSheetId", "dbo.ProjectSheet");
            DropForeignKey("dbo.ProcessSheetSubSchedulePicklist", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProcessSheetSubSchedulePicklist", "CreatedByUser_Id", "dbo.ApplicationUser");
            DropIndex("dbo.ProcessSheetSubSchedules", new[] { "CreatedByUser_Id" });
            DropIndex("dbo.ProcessSheetSubSchedules", new[] { "ModifiedBy" });
            DropIndex("dbo.ProcessSheetSubSchedules", new[] { "ProjectSheetId" });
            DropIndex("dbo.ProcessSheetSubScheduleProcessingStageStatus", new[] { "CreatedByUser_Id" });
            DropIndex("dbo.ProcessSheetSubScheduleProcessingStageStatus", new[] { "ModifiedBy" });
            DropIndex("dbo.ProcessSheetSubScheduleProcessingStageStatus", new[] { "SubScheduleProcessingStageId" });
            DropIndex("dbo.ProcessSheetSubScheduleProcessingStageStatus", new[] { "ProjectSheetId" });
            DropIndex("dbo.ProcessSheetSubSchedulePicklistProcessingStageLog", new[] { "CreatedByUser_Id" });
            DropIndex("dbo.ProcessSheetSubSchedulePicklistProcessingStageLog", new[] { "ProcessSheetSubSchedulePicklistProcessingStageId" });
            DropIndex("dbo.ProcessSheetSubSchedulePicklistProcessingStage", new[] { "CreatedByUser_Id" });
            DropIndex("dbo.ProcessSheetSubSchedulePicklistProcessingStage", new[] { "ModifiedBy" });
            DropIndex("dbo.ProcessSheetSubSchedulePicklistProcessingStage", new[] { "SubScheduleProcessingStageId" });
            DropIndex("dbo.ProcessSheetSubSchedulePicklistProcessingStage", new[] { "ProcessSheetSubSchedulePicklistId" });
            DropIndex("dbo.ProcessSheetSubSchedulePicklist", new[] { "CreatedByUser_Id" });
            DropIndex("dbo.ProcessSheetSubSchedulePicklist", new[] { "ModifiedBy" });
            DropIndex("dbo.ProcessSheetSubSchedulePicklist", new[] { "ProjectSheetId" });
            DropTable("dbo.ProcessSheetSubSchedules");
            DropTable("dbo.ProcessSheetSubScheduleProcessingStageStatus");
            DropTable("dbo.ProcessSheetSubSchedulePicklistProcessingStageLog");
            DropTable("dbo.SubScheduleProcessingStage");
            DropTable("dbo.ProcessSheetSubSchedulePicklistProcessingStage");
            DropTable("dbo.ProcessSheetSubSchedulePicklist");
        }
    }
}
