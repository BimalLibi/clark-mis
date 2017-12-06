namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Andonstatustableupadted : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AndOnStationStatus", "AndOnCategoryId", c => c.Guid());
            AlterColumn("dbo.AndOnEvent", "IssueEndTime", c => c.DateTime());
            AlterColumn("dbo.AndOnEvent", "IsResolvedOnSameDay", c => c.Boolean());
            AlterColumn("dbo.AndOnEvent", "IsResolved", c => c.Boolean());
            CreateIndex("dbo.AndOnStationStatus", "AndOnCategoryId");
            AddForeignKey("dbo.AndOnStationStatus", "AndOnCategoryId", "dbo.AndOnCategory", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AndOnStationStatus", "AndOnCategoryId", "dbo.AndOnCategory");
            DropIndex("dbo.AndOnStationStatus", new[] { "AndOnCategoryId" });
            AlterColumn("dbo.AndOnEvent", "IsResolved", c => c.Boolean(nullable: false));
            AlterColumn("dbo.AndOnEvent", "IsResolvedOnSameDay", c => c.Boolean(nullable: false));
            AlterColumn("dbo.AndOnEvent", "IssueEndTime", c => c.DateTime(nullable: false));
            DropColumn("dbo.AndOnStationStatus", "AndOnCategoryId");
        }
    }
}
