namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Andonstationbulbtablecreated : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AndOnStationBulb",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        AndOnStationId = c.Guid(nullable: false),
                        UserName = c.String(maxLength: 50),
                        IP = c.String(nullable: false, maxLength: 50),
                        BulbId = c.String(nullable: false),
                        CreatedById = c.Guid(nullable: false),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedById = c.Guid(),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AndOnStation", t => t.AndOnStationId)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedById)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedById)
                .Index(t => t.AndOnStationId)
                .Index(t => t.CreatedById)
                .Index(t => t.ModifiedById);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AndOnStationBulb", "ModifiedById", "dbo.ApplicationUser");
            DropForeignKey("dbo.AndOnStationBulb", "CreatedById", "dbo.ApplicationUser");
            DropForeignKey("dbo.AndOnStationBulb", "AndOnStationId", "dbo.AndOnStation");
            DropIndex("dbo.AndOnStationBulb", new[] { "ModifiedById" });
            DropIndex("dbo.AndOnStationBulb", new[] { "CreatedById" });
            DropIndex("dbo.AndOnStationBulb", new[] { "AndOnStationId" });
            DropTable("dbo.AndOnStationBulb");
        }
    }
}
