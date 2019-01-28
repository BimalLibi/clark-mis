namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddQAIssueImagesTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.QAIssueImages",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ImageUrl = c.String(nullable: false),
                        ProjectSheetQualityModuleDetailId = c.Guid(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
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
            DropForeignKey("dbo.QAIssueImages", "ProjectSheetQualityModuleDetailId", "dbo.ProjectSheetQualityModuleDetail");
            DropForeignKey("dbo.QAIssueImages", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.QAIssueImages", "CreatedBy", "dbo.ApplicationUser");
            DropIndex("dbo.QAIssueImages", new[] { "ModifiedBy" });
            DropIndex("dbo.QAIssueImages", new[] { "CreatedBy" });
            DropIndex("dbo.QAIssueImages", new[] { "ProjectSheetQualityModuleDetailId" });
            DropTable("dbo.QAIssueImages");
        }
    }
}
