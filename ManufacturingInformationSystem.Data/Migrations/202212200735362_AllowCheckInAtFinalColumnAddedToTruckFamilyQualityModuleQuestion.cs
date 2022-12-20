namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AllowCheckInAtFinalColumnAddedToTruckFamilyQualityModuleQuestion : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.TruckFamilyQualityModuleQuestion", "AllowCheckInAtFinal", c => c.Boolean(nullable: false, defaultValue: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.TruckFamilyQualityModuleQuestion", "AllowCheckInAtFinal");
        }
    }
}
