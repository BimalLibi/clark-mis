namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class create_table_AndonEventStoppage : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AndOnEventStoppage",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        AndonEventId = c.Guid(nullable: false),
                        IssueStartTime = c.DateTime(nullable: false),
                        IssueEndTime = c.DateTime(nullable: false),
                        CreatedById = c.Guid(),
                        ModifiedById = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AndOnEvent", t => t.AndonEventId)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedById)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedById)
                .Index(t => t.AndonEventId)
                .Index(t => t.CreatedById)
                .Index(t => t.ModifiedById);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AndOnEventStoppage", "ModifiedById", "dbo.ApplicationUser");
            DropForeignKey("dbo.AndOnEventStoppage", "CreatedById", "dbo.ApplicationUser");
            DropForeignKey("dbo.AndOnEventStoppage", "AndonEventId", "dbo.AndOnEvent");
            DropIndex("dbo.AndOnEventStoppage", new[] { "ModifiedById" });
            DropIndex("dbo.AndOnEventStoppage", new[] { "CreatedById" });
            DropIndex("dbo.AndOnEventStoppage", new[] { "AndonEventId" });
            DropTable("dbo.AndOnEventStoppage");
        }
    }
}
