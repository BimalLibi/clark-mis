namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class picklistId_nullable_inQuestionTbl : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.TruckFamilyQualityModuleQuestion", new[] { "PicklistTypeId" });
            AlterColumn("dbo.TruckFamilyQualityModuleQuestion", "PicklistTypeId", c => c.Guid());
            CreateIndex("dbo.TruckFamilyQualityModuleQuestion", "PicklistTypeId");
        }
        
        public override void Down()
        {
            DropIndex("dbo.TruckFamilyQualityModuleQuestion", new[] { "PicklistTypeId" });
            AlterColumn("dbo.TruckFamilyQualityModuleQuestion", "PicklistTypeId", c => c.Guid(nullable: false));
            CreateIndex("dbo.TruckFamilyQualityModuleQuestion", "PicklistTypeId");
        }
    }
}
