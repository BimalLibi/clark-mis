namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class IsfinalapproveColunmRemove : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.ProjectSheet", "IsFinalApprove");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ProjectSheet", "IsFinalApprove", c => c.Boolean());
        }
    }
}
