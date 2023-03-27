namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProjectSheetQualityModuleReturnToAdjustAndProjectSheetQualityModuleReturnToAdjustCountTableAdded : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ProjectSheetQualityModuleReturnToAdjusts",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ProjectSheetQualityModuleId = c.Guid(nullable: false),
                        IsReturnedToAdjust = c.Boolean(nullable: false),
                        ReturnedToAdjustSentById = c.Guid(nullable: false),
                        ReturnedToAdjustSentDateTime = c.DateTime(nullable: false),
                        IsSentBackToRecheck = c.Boolean(nullable: false),
                        SentBackToRecheckById = c.Guid(),
                        SentBackToRecheckDateTime = c.DateTime(),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.ProjectSheetQualityModule", t => t.ProjectSheetQualityModuleId)
                .Index(t => t.ProjectSheetQualityModuleId)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
            CreateTable(
                "dbo.ProjectSheetQualityModuleReturnToAdjustCounts",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ProjectSheetQualityModuleId = c.Guid(nullable: false),
                        Count = c.Int(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.ProjectSheetQualityModule", t => t.ProjectSheetQualityModuleId)
                .Index(t => t.ProjectSheetQualityModuleId)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProjectSheetQualityModuleReturnToAdjustCounts", "ProjectSheetQualityModuleId", "dbo.ProjectSheetQualityModule");
            DropForeignKey("dbo.ProjectSheetQualityModuleReturnToAdjustCounts", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetQualityModuleReturnToAdjustCounts", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetQualityModuleReturnToAdjusts", "ProjectSheetQualityModuleId", "dbo.ProjectSheetQualityModule");
            DropForeignKey("dbo.ProjectSheetQualityModuleReturnToAdjusts", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetQualityModuleReturnToAdjusts", "CreatedBy", "dbo.ApplicationUser");
            DropIndex("dbo.ProjectSheetQualityModuleReturnToAdjustCounts", new[] { "ModifiedBy" });
            DropIndex("dbo.ProjectSheetQualityModuleReturnToAdjustCounts", new[] { "CreatedBy" });
            DropIndex("dbo.ProjectSheetQualityModuleReturnToAdjustCounts", new[] { "ProjectSheetQualityModuleId" });
            DropIndex("dbo.ProjectSheetQualityModuleReturnToAdjusts", new[] { "ModifiedBy" });
            DropIndex("dbo.ProjectSheetQualityModuleReturnToAdjusts", new[] { "CreatedBy" });
            DropIndex("dbo.ProjectSheetQualityModuleReturnToAdjusts", new[] { "ProjectSheetQualityModuleId" });
            DropTable("dbo.ProjectSheetQualityModuleReturnToAdjustCounts");
            DropTable("dbo.ProjectSheetQualityModuleReturnToAdjusts");
        }
    }
}
