namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Eventtableupdated : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AndOnEvent", "IsResolved", c => c.Boolean(nullable: false));
            AddColumn("dbo.AndOnEvent", "AndOnStationId", c => c.Guid(nullable: false));
            CreateIndex("dbo.AndOnEvent", "AndOnStationId");
            AddForeignKey("dbo.AndOnEvent", "AndOnStationId", "dbo.AndOnStation", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AndOnEvent", "AndOnStationId", "dbo.AndOnStation");
            DropIndex("dbo.AndOnEvent", new[] { "AndOnStationId" });
            DropColumn("dbo.AndOnEvent", "AndOnStationId");
            DropColumn("dbo.AndOnEvent", "IsResolved");
        }
    }
}
