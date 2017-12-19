namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AndOnStationBulb : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AndOnStationBulb",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        AndOnStationId = c.Guid(nullable: false),
                        UserName = c.String(nullable: false, maxLength: 50),
                        IP = c.String(nullable: false, maxLength: 50),
                        BulbId = c.Guid(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedBy = c.Guid(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AndOnStation", t => t.AndOnStationId)
                .Index(t => t.AndOnStationId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AndOnStationBulb", "AndOnStationId", "dbo.AndOnStation");
            DropIndex("dbo.AndOnStationBulb", new[] { "AndOnStationId" });
            DropTable("dbo.AndOnStationBulb");
        }
    }
}
