namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class columnaddedSendBackState : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ProjectSheetQualityModuleReturnToAdjusts", "SendBackState", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ProjectSheetQualityModuleReturnToAdjusts", "SendBackState");
        }
    }
}
