namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MakesVerifiedByNullable : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.ProjectSheetQualityModuleDetail", new[] { "VerifiedById" });
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "VerifiedById", c => c.Guid());
            CreateIndex("dbo.ProjectSheetQualityModuleDetail", "VerifiedById");
        }
        
        public override void Down()
        {
            DropIndex("dbo.ProjectSheetQualityModuleDetail", new[] { "VerifiedById" });
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "VerifiedById", c => c.Guid(nullable: false));
            CreateIndex("dbo.ProjectSheetQualityModuleDetail", "VerifiedById");
        }
    }
}
