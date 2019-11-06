namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedAndOnIssueLevelIdInAndonEventResponseTable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AndonEventResponse", "AndOnIssueLevelId", c => c.Guid(nullable: false));
            CreateIndex("dbo.AndonEventResponse", "AndOnIssueLevelId");
            AddForeignKey("dbo.AndonEventResponse", "AndOnIssueLevelId", "dbo.AndOnIssueLevel", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AndonEventResponse", "AndOnIssueLevelId", "dbo.AndOnIssueLevel");
            DropIndex("dbo.AndonEventResponse", new[] { "AndOnIssueLevelId" });
            DropColumn("dbo.AndonEventResponse", "AndOnIssueLevelId");
        }
    }
}
