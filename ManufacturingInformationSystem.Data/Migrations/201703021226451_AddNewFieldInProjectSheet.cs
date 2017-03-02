namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddNewFieldInProjectSheet : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ProjectSheet", "BarcodeNumber", c => c.String());
            AddColumn("dbo.ProjectSheet", "CurrentStationId", c => c.Guid(nullable: false));
            AddColumn("dbo.ProjectSheet", "CurrentStationDate", c => c.DateTime(nullable: false));
            CreateIndex("dbo.ProjectSheet", "CurrentStationId");
            AddForeignKey("dbo.ProjectSheet", "CurrentStationId", "dbo.Station", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProjectSheet", "CurrentStationId", "dbo.Station");
            DropIndex("dbo.ProjectSheet", new[] { "CurrentStationId" });
            DropColumn("dbo.ProjectSheet", "CurrentStationDate");
            DropColumn("dbo.ProjectSheet", "CurrentStationId");
            DropColumn("dbo.ProjectSheet", "BarcodeNumber");
        }
    }
}
