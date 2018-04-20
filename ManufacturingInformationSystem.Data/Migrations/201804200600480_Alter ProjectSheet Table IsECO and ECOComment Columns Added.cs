namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AlterProjectSheetTableIsECOandECOCommentColumnsAdded : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ProjectSheet", "IsECO", c => c.Boolean());
            AddColumn("dbo.ProjectSheet", "ECOComment", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.ProjectSheet", "ECOComment");
            DropColumn("dbo.ProjectSheet", "IsECO");
        }
    }
}
