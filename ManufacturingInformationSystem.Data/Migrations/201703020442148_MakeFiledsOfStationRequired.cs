namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MakeFiledsOfStationRequired : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Station", new[] { "CreatedBy" });
            AlterColumn("dbo.Station", "Name", c => c.String(nullable: false, maxLength: 20));
            AlterColumn("dbo.Station", "Caption", c => c.String(nullable: false, maxLength: 20));
            AlterColumn("dbo.Station", "BarCode", c => c.String(nullable: false, maxLength: 12));
            AlterColumn("dbo.Station", "CreatedBy", c => c.Guid(nullable: false));
            CreateIndex("dbo.Station", "CreatedBy");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Station", new[] { "CreatedBy" });
            AlterColumn("dbo.Station", "CreatedBy", c => c.Guid());
            AlterColumn("dbo.Station", "BarCode", c => c.String(maxLength: 50));
            AlterColumn("dbo.Station", "Caption", c => c.String(maxLength: 20));
            AlterColumn("dbo.Station", "Name", c => c.String(maxLength: 20));
            CreateIndex("dbo.Station", "CreatedBy");
        }
    }
}
