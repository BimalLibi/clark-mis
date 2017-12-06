namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreatedBymadenullble : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.AndOnEvent", new[] { "AndOnCategoryId" });
            DropIndex("dbo.AndOnEvent", new[] { "CreatedById" });
            DropIndex("dbo.AndOnStationStatus", new[] { "CreatedById" });
            AlterColumn("dbo.AndOnEvent", "AndOnCategoryId", c => c.Guid());
            AlterColumn("dbo.AndOnEvent", "CreatedById", c => c.Guid());
            AlterColumn("dbo.AndOnStationStatus", "CreatedById", c => c.Guid());
            CreateIndex("dbo.AndOnEvent", "AndOnCategoryId");
            CreateIndex("dbo.AndOnEvent", "CreatedById");
            CreateIndex("dbo.AndOnStationStatus", "CreatedById");
        }
        
        public override void Down()
        {
            DropIndex("dbo.AndOnStationStatus", new[] { "CreatedById" });
            DropIndex("dbo.AndOnEvent", new[] { "CreatedById" });
            DropIndex("dbo.AndOnEvent", new[] { "AndOnCategoryId" });
            AlterColumn("dbo.AndOnStationStatus", "CreatedById", c => c.Guid(nullable: false));
            AlterColumn("dbo.AndOnEvent", "CreatedById", c => c.Guid(nullable: false));
            AlterColumn("dbo.AndOnEvent", "AndOnCategoryId", c => c.Guid(nullable: false));
            CreateIndex("dbo.AndOnStationStatus", "CreatedById");
            CreateIndex("dbo.AndOnEvent", "CreatedById");
            CreateIndex("dbo.AndOnEvent", "AndOnCategoryId");
        }
    }
}
