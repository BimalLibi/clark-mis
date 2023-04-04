namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveUnused : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.ProjectSheetQualityModuleReturnToAdjusts", "SendBackState");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ProjectSheetQualityModuleReturnToAdjusts", "SendBackState", c => c.Boolean(nullable: false));
        }
    }
}
