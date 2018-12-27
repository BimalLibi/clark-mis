namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addSeverityintName : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.QAQuestionSeverity", "Name", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.QAQuestionSeverity", "Name");
        }
    }
}
