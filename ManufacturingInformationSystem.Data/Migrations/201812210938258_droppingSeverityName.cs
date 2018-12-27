namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class droppingSeverityName : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.TruckFamilyQualityModuleQuestion", "IsRangePerModel", c => c.Boolean());
            DropColumn("dbo.QAQuestionSeverity", "Name");
        }
        
        public override void Down()
        {
            AddColumn("dbo.QAQuestionSeverity", "Name", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.TruckFamilyQualityModuleQuestion", "IsRangePerModel", c => c.Boolean(nullable: false));
        }
    }
}
