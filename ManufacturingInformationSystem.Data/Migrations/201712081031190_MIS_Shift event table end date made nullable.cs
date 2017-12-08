namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MIS_Shifteventtableenddatemadenullable : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.MISShiftEvent", new[] { "CreatedById" });
            AlterColumn("dbo.MISShiftEvent", "EndDate", c => c.DateTime());
            AlterColumn("dbo.MISShiftEvent", "CreatedById", c => c.Guid());
            CreateIndex("dbo.MISShiftEvent", "CreatedById");
        }
        
        public override void Down()
        {
            DropIndex("dbo.MISShiftEvent", new[] { "CreatedById" });
            AlterColumn("dbo.MISShiftEvent", "CreatedById", c => c.Guid(nullable: false));
            AlterColumn("dbo.MISShiftEvent", "EndDate", c => c.DateTime(nullable: false));
            CreateIndex("dbo.MISShiftEvent", "CreatedById");
        }
    }
}
