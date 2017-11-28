namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class categorylocationandandoncolortableaddeduserandstaiontableupdated : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AndOnCategory",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(nullable: false, maxLength: 100),
                        Category = c.String(nullable: false, maxLength: 100),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.AndOnColor",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(nullable: false, maxLength: 50),
                        Caption = c.String(nullable: false, maxLength: 50),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.AndOnLocation",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(nullable: false, maxLength: 100),
                        AndOnLines = c.String(nullable: false, maxLength: 100),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.UserNotificationMatrix",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        UserId = c.Guid(nullable: false),
                        CreatedById = c.Guid(nullable: false),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                        ModifiedById = c.Guid(),
                        AndOnCategoryId = c.Guid(nullable: false),
                        AndOnLocationId = c.Guid(nullable: false),
                        AndOnColorId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AndOnCategory", t => t.AndOnCategoryId)
                .ForeignKey("dbo.AndOnColor", t => t.AndOnColorId)
                .ForeignKey("dbo.AndOnLocation", t => t.AndOnLocationId)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedById)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedById)
                .ForeignKey("dbo.ApplicationUser", t => t.UserId)
                .Index(t => t.UserId)
                .Index(t => t.CreatedById)
                .Index(t => t.ModifiedById)
                .Index(t => t.AndOnCategoryId)
                .Index(t => t.AndOnLocationId)
                .Index(t => t.AndOnColorId);
            
            AddColumn("dbo.ApplicationUser", "AndOnCellProviders", c => c.String(maxLength: 50));
            AddColumn("dbo.Station", "AndOnLocationId", c => c.Guid());
            CreateIndex("dbo.Station", "AndOnLocationId");
            AddForeignKey("dbo.Station", "AndOnLocationId", "dbo.AndOnLocation", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.UserNotificationMatrix", "UserId", "dbo.ApplicationUser");
            DropForeignKey("dbo.UserNotificationMatrix", "ModifiedById", "dbo.ApplicationUser");
            DropForeignKey("dbo.UserNotificationMatrix", "CreatedById", "dbo.ApplicationUser");
            DropForeignKey("dbo.UserNotificationMatrix", "AndOnLocationId", "dbo.AndOnLocation");
            DropForeignKey("dbo.UserNotificationMatrix", "AndOnColorId", "dbo.AndOnColor");
            DropForeignKey("dbo.UserNotificationMatrix", "AndOnCategoryId", "dbo.AndOnCategory");
            DropForeignKey("dbo.Station", "AndOnLocationId", "dbo.AndOnLocation");
            DropIndex("dbo.UserNotificationMatrix", new[] { "AndOnColorId" });
            DropIndex("dbo.UserNotificationMatrix", new[] { "AndOnLocationId" });
            DropIndex("dbo.UserNotificationMatrix", new[] { "AndOnCategoryId" });
            DropIndex("dbo.UserNotificationMatrix", new[] { "ModifiedById" });
            DropIndex("dbo.UserNotificationMatrix", new[] { "CreatedById" });
            DropIndex("dbo.UserNotificationMatrix", new[] { "UserId" });
            DropIndex("dbo.Station", new[] { "AndOnLocationId" });
            DropColumn("dbo.Station", "AndOnLocationId");
            DropColumn("dbo.ApplicationUser", "AndOnCellProviders");
            DropTable("dbo.UserNotificationMatrix");
            DropTable("dbo.AndOnLocation");
            DropTable("dbo.AndOnColor");
            DropTable("dbo.AndOnCategory");
        }
    }
}
