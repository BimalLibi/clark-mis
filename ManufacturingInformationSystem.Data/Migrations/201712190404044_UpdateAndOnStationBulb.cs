namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateAndOnStationBulb : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AndOnStationBulb", "CreatedById", c => c.Guid(nullable: false));
            AddColumn("dbo.AndOnStationBulb", "ModifiedById", c => c.Guid());
            CreateIndex("dbo.AndOnStationBulb", "CreatedById");
            CreateIndex("dbo.AndOnStationBulb", "ModifiedById");
            AddForeignKey("dbo.AndOnStationBulb", "CreatedById", "dbo.ApplicationUser", "Id");
            AddForeignKey("dbo.AndOnStationBulb", "ModifiedById", "dbo.ApplicationUser", "Id");
            DropColumn("dbo.AndOnStationBulb", "CreatedBy");
            DropColumn("dbo.AndOnStationBulb", "ModifiedBy");
        }
        
        public override void Down()
        {
            AddColumn("dbo.AndOnStationBulb", "ModifiedBy", c => c.Guid(nullable: false));
            AddColumn("dbo.AndOnStationBulb", "CreatedBy", c => c.Guid(nullable: false));
            DropForeignKey("dbo.AndOnStationBulb", "ModifiedById", "dbo.ApplicationUser");
            DropForeignKey("dbo.AndOnStationBulb", "CreatedById", "dbo.ApplicationUser");
            DropIndex("dbo.AndOnStationBulb", new[] { "ModifiedById" });
            DropIndex("dbo.AndOnStationBulb", new[] { "CreatedById" });
            DropColumn("dbo.AndOnStationBulb", "ModifiedById");
            DropColumn("dbo.AndOnStationBulb", "CreatedById");
        }
    }
}
