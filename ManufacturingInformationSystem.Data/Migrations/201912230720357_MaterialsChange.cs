namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MaterialsChange : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ProcessSheetMaterialsProcessingStage", "ProjectSheetId", c => c.Guid(nullable: false));
            CreateIndex("dbo.ProcessSheetMaterialsProcessingStage", "ProjectSheetId");
            AddForeignKey("dbo.ProcessSheetMaterialsProcessingStage", "ProjectSheetId", "dbo.ProjectSheet", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProcessSheetMaterialsProcessingStage", "ProjectSheetId", "dbo.ProjectSheet");
            DropIndex("dbo.ProcessSheetMaterialsProcessingStage", new[] { "ProjectSheetId" });
            DropColumn("dbo.ProcessSheetMaterialsProcessingStage", "ProjectSheetId");
        }
    }
}
