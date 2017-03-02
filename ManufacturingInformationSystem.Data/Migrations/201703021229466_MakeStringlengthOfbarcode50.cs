namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MakeStringlengthOfbarcode50 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.ProjectSheet", "BarcodeNumber", c => c.String(maxLength: 50));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.ProjectSheet", "BarcodeNumber", c => c.String());
        }
    }
}
