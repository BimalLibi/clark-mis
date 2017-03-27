namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class configurationNumberofDays : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ConfigurationNumberOfDays",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        KeyDisplayName = c.String(nullable: false, maxLength: 200),
                        KeySystemName = c.String(nullable: false, maxLength: 200),
                        KeyValue = c.String(nullable: false, maxLength: 20),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.ProjectSheet", "Keywords", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.ProjectSheet", "Keywords");
            DropTable("dbo.ConfigurationNumberOfDays");
        }
    }
}
