namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SubScheduleMaterialsIsNotRequiredAdded : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ProcessSheetMaterialsProcessingStageStatus", "IsNotRequired", c => c.Boolean(nullable: false));
            AddColumn("dbo.ProcessSheetSubScheduleProcessingStageStatus", "IsNotRequired", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ProcessSheetSubScheduleProcessingStageStatus", "IsNotRequired");
            DropColumn("dbo.ProcessSheetMaterialsProcessingStageStatus", "IsNotRequired");
        }
    }
}
