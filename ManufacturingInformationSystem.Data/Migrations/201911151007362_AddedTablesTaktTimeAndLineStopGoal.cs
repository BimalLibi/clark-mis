namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedTablesTaktTimeAndLineStopGoal : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.LineStopGoal",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        TaktTimeDate = c.DateTime(nullable: false),
                        AndonLocationId = c.Guid(nullable: false),
                        Target = c.Int(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AndOnLocation", t => t.AndonLocationId)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .Index(t => t.AndonLocationId)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
            CreateTable(
                "dbo.TaktTime",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        TaktTimeDate = c.DateTime(nullable: false),
                        AndonLocationId = c.Guid(nullable: false),
                        Target = c.Int(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AndOnLocation", t => t.AndonLocationId)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .Index(t => t.AndonLocationId)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.TaktTime", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.TaktTime", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.TaktTime", "AndonLocationId", "dbo.AndOnLocation");
            DropForeignKey("dbo.LineStopGoal", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.LineStopGoal", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.LineStopGoal", "AndonLocationId", "dbo.AndOnLocation");
            DropIndex("dbo.TaktTime", new[] { "ModifiedBy" });
            DropIndex("dbo.TaktTime", new[] { "CreatedBy" });
            DropIndex("dbo.TaktTime", new[] { "AndonLocationId" });
            DropIndex("dbo.LineStopGoal", new[] { "ModifiedBy" });
            DropIndex("dbo.LineStopGoal", new[] { "CreatedBy" });
            DropIndex("dbo.LineStopGoal", new[] { "AndonLocationId" });
            DropTable("dbo.TaktTime");
            DropTable("dbo.LineStopGoal");
        }
    }
}
