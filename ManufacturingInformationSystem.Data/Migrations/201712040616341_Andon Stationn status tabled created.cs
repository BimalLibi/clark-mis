namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AndonStationnstatustabledcreated : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AndOnEvent",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ParentAndOnEventId = c.Guid(),
                        AndOnIssueLevelId = c.Guid(nullable: false),
                        AndOnCategoryId = c.Guid(nullable: false),
                        IssueStartTime = c.DateTime(nullable: false),
                        IssueEndTime = c.DateTime(nullable: false),
                        IsResolvedOnSameDay = c.Boolean(nullable: false),
                        CreatedById = c.Guid(nullable: false),
                        ModifiedById = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AndOnCategory", t => t.AndOnCategoryId)
                .ForeignKey("dbo.AndOnIssueLevel", t => t.AndOnIssueLevelId)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedById)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedById)
                .ForeignKey("dbo.AndOnEvent", t => t.ParentAndOnEventId)
                .Index(t => t.ParentAndOnEventId)
                .Index(t => t.AndOnIssueLevelId)
                .Index(t => t.AndOnCategoryId)
                .Index(t => t.CreatedById)
                .Index(t => t.ModifiedById);
            
            CreateTable(
                "dbo.AndOnStationStatus",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        AndOnStationId = c.Guid(nullable: false),
                        AndOnIssueLevelId = c.Guid(nullable: false),
                        IssueStartTime = c.DateTime(nullable: false),
                        CreatedById = c.Guid(nullable: false),
                        ModifiedById = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AndOnIssueLevel", t => t.AndOnIssueLevelId)
                .ForeignKey("dbo.AndOnStation", t => t.AndOnStationId)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedById)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedById)
                .Index(t => t.AndOnStationId)
                .Index(t => t.AndOnIssueLevelId)
                .Index(t => t.CreatedById)
                .Index(t => t.ModifiedById);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AndOnStationStatus", "ModifiedById", "dbo.ApplicationUser");
            DropForeignKey("dbo.AndOnStationStatus", "CreatedById", "dbo.ApplicationUser");
            DropForeignKey("dbo.AndOnStationStatus", "AndOnStationId", "dbo.AndOnStation");
            DropForeignKey("dbo.AndOnStationStatus", "AndOnIssueLevelId", "dbo.AndOnIssueLevel");
            DropForeignKey("dbo.AndOnEvent", "ParentAndOnEventId", "dbo.AndOnEvent");
            DropForeignKey("dbo.AndOnEvent", "ModifiedById", "dbo.ApplicationUser");
            DropForeignKey("dbo.AndOnEvent", "CreatedById", "dbo.ApplicationUser");
            DropForeignKey("dbo.AndOnEvent", "AndOnIssueLevelId", "dbo.AndOnIssueLevel");
            DropForeignKey("dbo.AndOnEvent", "AndOnCategoryId", "dbo.AndOnCategory");
            DropIndex("dbo.AndOnStationStatus", new[] { "ModifiedById" });
            DropIndex("dbo.AndOnStationStatus", new[] { "CreatedById" });
            DropIndex("dbo.AndOnStationStatus", new[] { "AndOnIssueLevelId" });
            DropIndex("dbo.AndOnStationStatus", new[] { "AndOnStationId" });
            DropIndex("dbo.AndOnEvent", new[] { "ModifiedById" });
            DropIndex("dbo.AndOnEvent", new[] { "CreatedById" });
            DropIndex("dbo.AndOnEvent", new[] { "AndOnCategoryId" });
            DropIndex("dbo.AndOnEvent", new[] { "AndOnIssueLevelId" });
            DropIndex("dbo.AndOnEvent", new[] { "ParentAndOnEventId" });
            DropTable("dbo.AndOnStationStatus");
            DropTable("dbo.AndOnEvent");
        }
    }
}
