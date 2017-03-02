namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MakeFieldOfTruckModelRequired : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.TruckModel", "Name", c => c.String(nullable: false, maxLength: 20));
            AlterColumn("dbo.TruckModel", "Caption", c => c.String(nullable: false, maxLength: 20));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.TruckModel", "Caption", c => c.String(maxLength: 20));
            AlterColumn("dbo.TruckModel", "Name", c => c.String(maxLength: 20));
        }
    }
}
