namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class fields_added_in_TaktTime_entity_and_removed_lineStopGoal_entity : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.LineStopGoal", "AndonLocationId", "dbo.AndOnLocation");
            DropForeignKey("dbo.LineStopGoal", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.LineStopGoal", "ModifiedBy", "dbo.ApplicationUser");
            DropIndex("dbo.LineStopGoal", new[] { "AndonLocationId" });
            DropIndex("dbo.LineStopGoal", new[] { "CreatedBy" });
            DropIndex("dbo.LineStopGoal", new[] { "ModifiedBy" });
            AddColumn("dbo.TaktTime", "ShiftDuration", c => c.Int(nullable: false));
            AddColumn("dbo.TaktTime", "Rate", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.TaktTime", "LineStopGoal", c => c.Int(nullable: false));
            DropTable("dbo.LineStopGoal");
        }
        
        public override void Down()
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
                .PrimaryKey(t => t.Id);
            
            DropColumn("dbo.TaktTime", "LineStopGoal");
            DropColumn("dbo.TaktTime", "Rate");
            DropColumn("dbo.TaktTime", "ShiftDuration");
            CreateIndex("dbo.LineStopGoal", "ModifiedBy");
            CreateIndex("dbo.LineStopGoal", "CreatedBy");
            CreateIndex("dbo.LineStopGoal", "AndonLocationId");
            AddForeignKey("dbo.LineStopGoal", "ModifiedBy", "dbo.ApplicationUser", "Id");
            AddForeignKey("dbo.LineStopGoal", "CreatedBy", "dbo.ApplicationUser", "Id");
            AddForeignKey("dbo.LineStopGoal", "AndonLocationId", "dbo.AndOnLocation", "Id");
        }
    }
}
