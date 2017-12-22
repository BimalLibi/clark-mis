namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedColumnOnAndOnColor : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AndOnIssueLevel", "Brightness", c => c.Int(nullable: false));
            AddColumn("dbo.AndOnIssueLevel", "Saturation", c => c.Int(nullable: false));
            AddColumn("dbo.AndOnIssueLevel", "Hue", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.AndOnIssueLevel", "Hue");
            DropColumn("dbo.AndOnIssueLevel", "Saturation");
            DropColumn("dbo.AndOnIssueLevel", "Brightness");
        }
    }
}
