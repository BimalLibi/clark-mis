namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AlterProjectSheetRemoveECOCommentProperty : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.ProjectSheet", "ECOComment");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ProjectSheet", "ECOComment", c => c.String());
        }
    }
}
