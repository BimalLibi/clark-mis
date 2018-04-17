namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SequenceMigrationTableAdded : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.SequenceMigration",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        MigrationDoneDate = c.DateTime(nullable: false),
                        MigrationForYear = c.DateTime(nullable: false),
                        MigrationDoneBy = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.MigrationDoneBy)
                .Index(t => t.MigrationDoneBy);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.SequenceMigration", "MigrationDoneBy", "dbo.ApplicationUser");
            DropIndex("dbo.SequenceMigration", new[] { "MigrationDoneBy" });
            DropTable("dbo.SequenceMigration");
        }
    }
}
