namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MakeSomeFieldsNullableInProjectSheet : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.ProjectSheet", new[] { "CurrentStationId" });
            AlterColumn("dbo.ProjectSheet", "CurrentStationId", c => c.Guid());
            AlterColumn("dbo.ProjectSheet", "CurrentStationDate", c => c.DateTime());
            CreateIndex("dbo.ProjectSheet", "CurrentStationId");
        }
        
        public override void Down()
        {
            DropIndex("dbo.ProjectSheet", new[] { "CurrentStationId" });
            AlterColumn("dbo.ProjectSheet", "CurrentStationDate", c => c.DateTime(nullable: false));
            AlterColumn("dbo.ProjectSheet", "CurrentStationId", c => c.Guid(nullable: false));
            CreateIndex("dbo.ProjectSheet", "CurrentStationId");
        }
    }
}
