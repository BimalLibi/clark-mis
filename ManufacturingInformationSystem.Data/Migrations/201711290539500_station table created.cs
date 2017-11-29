namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class stationtablecreated : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Station", "AndOnLocationId", "dbo.AndOnLocation");
            DropIndex("dbo.Station", new[] { "AndOnLocationId" });
            CreateTable(
                "dbo.AndOnStation",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(nullable: false, maxLength: 100),
                        Code = c.String(nullable: false, maxLength: 20),
                        AndOnLocationId = c.Guid(nullable: false),
                        CreatedById = c.Guid(nullable: false),
                        ModifiedById = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AndOnLocation", t => t.AndOnLocationId)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedById)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedById)
                .Index(t => t.AndOnLocationId)
                .Index(t => t.CreatedById)
                .Index(t => t.ModifiedById);
            
            DropColumn("dbo.Station", "AndOnLocationId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Station", "AndOnLocationId", c => c.Guid());
            DropForeignKey("dbo.AndOnStation", "ModifiedById", "dbo.ApplicationUser");
            DropForeignKey("dbo.AndOnStation", "CreatedById", "dbo.ApplicationUser");
            DropForeignKey("dbo.AndOnStation", "AndOnLocationId", "dbo.AndOnLocation");
            DropIndex("dbo.AndOnStation", new[] { "ModifiedById" });
            DropIndex("dbo.AndOnStation", new[] { "CreatedById" });
            DropIndex("dbo.AndOnStation", new[] { "AndOnLocationId" });
            DropTable("dbo.AndOnStation");
            CreateIndex("dbo.Station", "AndOnLocationId");
            AddForeignKey("dbo.Station", "AndOnLocationId", "dbo.AndOnLocation", "Id");
        }
    }
}
