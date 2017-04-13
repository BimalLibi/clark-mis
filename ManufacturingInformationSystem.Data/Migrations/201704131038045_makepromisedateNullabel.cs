namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class makepromisedateNullabel : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.ProjectSheet", "PromiseDate", c => c.DateTime());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.ProjectSheet", "PromiseDate", c => c.DateTime(nullable: false));
        }
    }
}
