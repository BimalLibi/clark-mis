namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProjectSheetTable_updated : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ProjectSheet", "IsFinalApprove", c => c.Boolean());
        }
        
        public override void Down()
        {
            DropColumn("dbo.ProjectSheet", "IsFinalApprove");
        }
    }
}
