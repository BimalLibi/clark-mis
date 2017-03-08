namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProjectSheetScanLogCommentAlongWithReason : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ProjectSheetScanLogComment",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ProjectSheetStationScanLogId = c.Guid(nullable: false),
                        Comment = c.String(nullable: false),
                        CommentBy = c.Guid(nullable: false),
                        CommentDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CommentBy)
                .ForeignKey("dbo.ProjectSheetScanLogComment", t => t.ProjectSheetStationScanLogId)
                .Index(t => t.ProjectSheetStationScanLogId)
                .Index(t => t.CommentBy);
            
            CreateTable(
                "dbo.ProjectSheetScanLogCommentReason",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ProjectSheetScanLogCommentId = c.Guid(nullable: false),
                        ReasonId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ProjectSheetScanLogComment", t => t.ProjectSheetScanLogCommentId)
                .ForeignKey("dbo.Reason", t => t.ReasonId)
                .Index(t => t.ProjectSheetScanLogCommentId)
                .Index(t => t.ReasonId);
            
            CreateTable(
                "dbo.Reason",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(),
                        Caption = c.String(),
                        DisplayOrder = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.ProjectSheetSchedules",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ProjectSheetId = c.Guid(nullable: false),
                        ScheduledDate = c.DateTime(nullable: false),
                        ProcessingStageId = c.Guid(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.ProcessingStage", t => t.ProcessingStageId)
                .ForeignKey("dbo.ProjectSheet", t => t.ProjectSheetId)
                .Index(t => t.ProjectSheetId)
                .Index(t => t.ProcessingStageId)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProjectSheetSchedules", "ProjectSheetId", "dbo.ProjectSheet");
            DropForeignKey("dbo.ProjectSheetSchedules", "ProcessingStageId", "dbo.ProcessingStage");
            DropForeignKey("dbo.ProjectSheetSchedules", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetSchedules", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetScanLogCommentReason", "ReasonId", "dbo.Reason");
            DropForeignKey("dbo.ProjectSheetScanLogCommentReason", "ProjectSheetScanLogCommentId", "dbo.ProjectSheetScanLogComment");
            DropForeignKey("dbo.ProjectSheetScanLogComment", "ProjectSheetStationScanLogId", "dbo.ProjectSheetScanLogComment");
            DropForeignKey("dbo.ProjectSheetScanLogComment", "CommentBy", "dbo.ApplicationUser");
            DropIndex("dbo.ProjectSheetSchedules", new[] { "ModifiedBy" });
            DropIndex("dbo.ProjectSheetSchedules", new[] { "CreatedBy" });
            DropIndex("dbo.ProjectSheetSchedules", new[] { "ProcessingStageId" });
            DropIndex("dbo.ProjectSheetSchedules", new[] { "ProjectSheetId" });
            DropIndex("dbo.ProjectSheetScanLogCommentReason", new[] { "ReasonId" });
            DropIndex("dbo.ProjectSheetScanLogCommentReason", new[] { "ProjectSheetScanLogCommentId" });
            DropIndex("dbo.ProjectSheetScanLogComment", new[] { "CommentBy" });
            DropIndex("dbo.ProjectSheetScanLogComment", new[] { "ProjectSheetStationScanLogId" });
            DropTable("dbo.ProjectSheetSchedules");
            DropTable("dbo.Reason");
            DropTable("dbo.ProjectSheetScanLogCommentReason");
            DropTable("dbo.ProjectSheetScanLogComment");
        }
    }
}
