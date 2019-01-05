namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MakeTruckFamilyQualityModuleQuestionRangeIdNullable : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.ProjectSheetQualityModuleDetail", new[] { "TruckFamilyQualityModuleQuestionRangeId" });
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "TruckFamilyQualityModuleQuestionRangeId", c => c.Guid());
            CreateIndex("dbo.ProjectSheetQualityModuleDetail", "TruckFamilyQualityModuleQuestionRangeId");
        }
        
        public override void Down()
        {
            DropIndex("dbo.ProjectSheetQualityModuleDetail", new[] { "TruckFamilyQualityModuleQuestionRangeId" });
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "TruckFamilyQualityModuleQuestionRangeId", c => c.Guid(nullable: false));
            CreateIndex("dbo.ProjectSheetQualityModuleDetail", "TruckFamilyQualityModuleQuestionRangeId");
        }
    }
}
