namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemovedStringlimitforQuestioninTruckFamilyQualityModuleQuestion : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.TruckFamilyQualityModuleQuestion", "Question", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.TruckFamilyQualityModuleQuestion", "Question", c => c.String(nullable: false, maxLength: 100));
        }
    }
}
