namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class questionRange_truckmodelIdNullable : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.TruckFamilyQualityModuleQuestionRange", new[] { "TruckModelId" });
            AlterColumn("dbo.TruckFamilyQualityModuleQuestionRange", "TruckModelId", c => c.Guid());
            CreateIndex("dbo.TruckFamilyQualityModuleQuestionRange", "TruckModelId");
        }
        
        public override void Down()
        {
            DropIndex("dbo.TruckFamilyQualityModuleQuestionRange", new[] { "TruckModelId" });
            AlterColumn("dbo.TruckFamilyQualityModuleQuestionRange", "TruckModelId", c => c.Guid(nullable: false));
            CreateIndex("dbo.TruckFamilyQualityModuleQuestionRange", "TruckModelId");
        }
    }
}
