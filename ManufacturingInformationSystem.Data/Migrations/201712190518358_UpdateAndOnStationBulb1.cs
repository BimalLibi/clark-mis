namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateAndOnStationBulb1 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.AndOnStationBulb", "BulbId", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.AndOnStationBulb", "BulbId", c => c.Int(nullable: false));
        }
    }
}
