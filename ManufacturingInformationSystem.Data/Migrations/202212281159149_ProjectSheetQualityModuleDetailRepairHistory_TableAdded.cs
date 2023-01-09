namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProjectSheetQualityModuleDetailRepairHistory_TableAdded : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ProjectSheetQualityModuleDetailRepairHistories",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ProjectSheetQualityModuleDetailId = c.Guid(nullable: false),
                        CreatedBy = c.Guid(),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.ProjectSheetQualityModuleDetail", t => t.ProjectSheetQualityModuleDetailId)
                .Index(t => t.ProjectSheetQualityModuleDetailId)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProjectSheetQualityModuleDetailRepairHistories", "ProjectSheetQualityModuleDetailId", "dbo.ProjectSheetQualityModuleDetail");
            DropForeignKey("dbo.ProjectSheetQualityModuleDetailRepairHistories", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetQualityModuleDetailRepairHistories", "CreatedBy", "dbo.ApplicationUser");
            DropIndex("dbo.ProjectSheetQualityModuleDetailRepairHistories", new[] { "ModifiedBy" });
            DropIndex("dbo.ProjectSheetQualityModuleDetailRepairHistories", new[] { "CreatedBy" });
            DropIndex("dbo.ProjectSheetQualityModuleDetailRepairHistories", new[] { "ProjectSheetQualityModuleDetailId" });
            DropTable("dbo.ProjectSheetQualityModuleDetailRepairHistories");
        }
    }
}
