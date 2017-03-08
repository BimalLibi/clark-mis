namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MakeSerialNumberNullableInProjectSheet : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.ProjectSheet", "SerialNumber", c => c.String(maxLength: 50));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.ProjectSheet", "SerialNumber", c => c.String(nullable: false, maxLength: 50));
        }
    }
}
