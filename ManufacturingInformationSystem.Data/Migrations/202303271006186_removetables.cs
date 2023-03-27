namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class removetables : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ProjectSheetQualityModuleDetailRepairCounts", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetQualityModuleDetailRepairCounts", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetQualityModuleDetailRepairCounts", "ProjectSheetQualityModuleDetailId", "dbo.ProjectSheetQualityModuleDetail");
            DropForeignKey("dbo.ProjectSheetQualityModuleDetailRepairHistories", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetQualityModuleDetailRepairHistories", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetQualityModuleDetailRepairHistories", "ProjectSheetQualityModuleDetailId", "dbo.ProjectSheetQualityModuleDetail");
            DropIndex("dbo.ProjectSheetQualityModuleDetailRepairCounts", new[] { "ProjectSheetQualityModuleDetailId" });
            DropIndex("dbo.ProjectSheetQualityModuleDetailRepairCounts", new[] { "CreatedBy" });
            DropIndex("dbo.ProjectSheetQualityModuleDetailRepairCounts", new[] { "ModifiedBy" });
            DropIndex("dbo.ProjectSheetQualityModuleDetailRepairHistories", new[] { "ProjectSheetQualityModuleDetailId" });
            DropIndex("dbo.ProjectSheetQualityModuleDetailRepairHistories", new[] { "CreatedBy" });
            DropIndex("dbo.ProjectSheetQualityModuleDetailRepairHistories", new[] { "ModifiedBy" });
            DropTable("dbo.ProjectSheetQualityModuleDetailRepairCounts");
            DropTable("dbo.ProjectSheetQualityModuleDetailRepairHistories");
        }
        
        public override void Down()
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
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.ProjectSheetQualityModuleDetailRepairCounts",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ProjectSheetQualityModuleDetailId = c.Guid(nullable: false),
                        RepairCount = c.Int(nullable: false),
                        CreatedBy = c.Guid(),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateIndex("dbo.ProjectSheetQualityModuleDetailRepairHistories", "ModifiedBy");
            CreateIndex("dbo.ProjectSheetQualityModuleDetailRepairHistories", "CreatedBy");
            CreateIndex("dbo.ProjectSheetQualityModuleDetailRepairHistories", "ProjectSheetQualityModuleDetailId");
            CreateIndex("dbo.ProjectSheetQualityModuleDetailRepairCounts", "ModifiedBy");
            CreateIndex("dbo.ProjectSheetQualityModuleDetailRepairCounts", "CreatedBy");
            CreateIndex("dbo.ProjectSheetQualityModuleDetailRepairCounts", "ProjectSheetQualityModuleDetailId");
            AddForeignKey("dbo.ProjectSheetQualityModuleDetailRepairHistories", "ProjectSheetQualityModuleDetailId", "dbo.ProjectSheetQualityModuleDetail", "Id");
            AddForeignKey("dbo.ProjectSheetQualityModuleDetailRepairHistories", "ModifiedBy", "dbo.ApplicationUser", "Id");
            AddForeignKey("dbo.ProjectSheetQualityModuleDetailRepairHistories", "CreatedBy", "dbo.ApplicationUser", "Id");
            AddForeignKey("dbo.ProjectSheetQualityModuleDetailRepairCounts", "ProjectSheetQualityModuleDetailId", "dbo.ProjectSheetQualityModuleDetail", "Id");
            AddForeignKey("dbo.ProjectSheetQualityModuleDetailRepairCounts", "ModifiedBy", "dbo.ApplicationUser", "Id");
            AddForeignKey("dbo.ProjectSheetQualityModuleDetailRepairCounts", "CreatedBy", "dbo.ApplicationUser", "Id");
        }
    }
}
