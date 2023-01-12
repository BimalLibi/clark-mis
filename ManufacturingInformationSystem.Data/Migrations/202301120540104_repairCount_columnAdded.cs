namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class repairCount_columnAdded : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ProjectSheetQualityModuleDetailRepairCounts", "RepairCount", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ProjectSheetQualityModuleDetailRepairCounts", "RepairCount");
        }
    }
}
