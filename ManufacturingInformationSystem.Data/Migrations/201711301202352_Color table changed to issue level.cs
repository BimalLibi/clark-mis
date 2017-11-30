namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Colortablechangedtoissuelevel : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.AndOnColor", "CreatedById", "dbo.ApplicationUser");
            DropForeignKey("dbo.AndOnColor", "ModifiedById", "dbo.ApplicationUser");
            DropForeignKey("dbo.UserNotificationMatrix", "AndOnColorId", "dbo.AndOnColor");
            DropIndex("dbo.AndOnColor", new[] { "CreatedById" });
            DropIndex("dbo.AndOnColor", new[] { "ModifiedById" });
            DropIndex("dbo.UserNotificationMatrix", new[] { "AndOnColorId" });
            CreateTable(
                "dbo.AndOnIssueLevel",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        IssueLevelName = c.String(maxLength: 50),
                        IssueLevelDescription = c.String(maxLength: 200),
                        IssueLevelOrder = c.Int(nullable: false),
                        Color = c.String(maxLength: 50),
                        CreatedById = c.Guid(nullable: false),
                        ModifiedById = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedById)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedById)
                .Index(t => t.CreatedById)
                .Index(t => t.ModifiedById);
            
            AddColumn("dbo.UserNotificationMatrix", "AndOnIssueLevelId", c => c.Guid(nullable: false));
            CreateIndex("dbo.UserNotificationMatrix", "AndOnIssueLevelId");
            AddForeignKey("dbo.UserNotificationMatrix", "AndOnIssueLevelId", "dbo.AndOnIssueLevel", "Id");
            DropColumn("dbo.UserNotificationMatrix", "AndOnColorId");
            DropTable("dbo.AndOnColor");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.AndOnColor",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(nullable: false, maxLength: 50),
                        Caption = c.String(nullable: false, maxLength: 50),
                        CreatedById = c.Guid(nullable: false),
                        ModifiedById = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.UserNotificationMatrix", "AndOnColorId", c => c.Guid(nullable: false));
            DropForeignKey("dbo.UserNotificationMatrix", "AndOnIssueLevelId", "dbo.AndOnIssueLevel");
            DropForeignKey("dbo.AndOnIssueLevel", "ModifiedById", "dbo.ApplicationUser");
            DropForeignKey("dbo.AndOnIssueLevel", "CreatedById", "dbo.ApplicationUser");
            DropIndex("dbo.UserNotificationMatrix", new[] { "AndOnIssueLevelId" });
            DropIndex("dbo.AndOnIssueLevel", new[] { "ModifiedById" });
            DropIndex("dbo.AndOnIssueLevel", new[] { "CreatedById" });
            DropColumn("dbo.UserNotificationMatrix", "AndOnIssueLevelId");
            DropTable("dbo.AndOnIssueLevel");
            CreateIndex("dbo.UserNotificationMatrix", "AndOnColorId");
            CreateIndex("dbo.AndOnColor", "ModifiedById");
            CreateIndex("dbo.AndOnColor", "CreatedById");
            AddForeignKey("dbo.UserNotificationMatrix", "AndOnColorId", "dbo.AndOnColor", "Id");
            AddForeignKey("dbo.AndOnColor", "ModifiedById", "dbo.ApplicationUser", "Id");
            AddForeignKey("dbo.AndOnColor", "CreatedById", "dbo.ApplicationUser", "Id");
        }
    }
}
