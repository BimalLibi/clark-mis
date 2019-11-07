namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedTablesForAndonEventResponseAndFlash : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AndonEventResponse",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        AndonEventId = c.Guid(nullable: false),
                        ResponseAwaitingFromDateTime = c.DateTime(nullable: false),
                        AndonStoppageDuration = c.Long(),
                        AndOnCategoryId = c.Guid(),
                        AndOnIssueLevelId = c.Guid(nullable: false),
                        RespondedAtDateTime = c.DateTime(),
                        AndonIssueResponseTypeId = c.Guid(),
                        Comment = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AndOnCategory", t => t.AndOnCategoryId)
                .ForeignKey("dbo.AndOnEvent", t => t.AndonEventId)
                .ForeignKey("dbo.AndOnIssueLevel", t => t.AndOnIssueLevelId)
                .ForeignKey("dbo.AndonIssueResponseType", t => t.AndonIssueResponseTypeId)
                .Index(t => t.AndonEventId)
                .Index(t => t.AndOnCategoryId)
                .Index(t => t.AndOnIssueLevelId)
                .Index(t => t.AndonIssueResponseTypeId);
            
            CreateTable(
                "dbo.AndonIssueResponseType",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(nullable: false, maxLength: 100),
                        SystemName = c.String(nullable: false, maxLength: 100),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.AndonEventResponseFlash",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        AndonStationId = c.Guid(nullable: false),
                        ShouldFlash = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AndOnStation", t => t.AndonStationId)
                .Index(t => t.AndonStationId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AndonEventResponseFlash", "AndonStationId", "dbo.AndOnStation");
            DropForeignKey("dbo.AndonEventResponse", "AndonIssueResponseTypeId", "dbo.AndonIssueResponseType");
            DropForeignKey("dbo.AndonEventResponse", "AndOnIssueLevelId", "dbo.AndOnIssueLevel");
            DropForeignKey("dbo.AndonEventResponse", "AndonEventId", "dbo.AndOnEvent");
            DropForeignKey("dbo.AndonEventResponse", "AndOnCategoryId", "dbo.AndOnCategory");
            DropIndex("dbo.AndonEventResponseFlash", new[] { "AndonStationId" });
            DropIndex("dbo.AndonEventResponse", new[] { "AndonIssueResponseTypeId" });
            DropIndex("dbo.AndonEventResponse", new[] { "AndOnIssueLevelId" });
            DropIndex("dbo.AndonEventResponse", new[] { "AndOnCategoryId" });
            DropIndex("dbo.AndonEventResponse", new[] { "AndonEventId" });
            DropTable("dbo.AndonEventResponseFlash");
            DropTable("dbo.AndonIssueResponseType");
            DropTable("dbo.AndonEventResponse");
        }
    }
}
