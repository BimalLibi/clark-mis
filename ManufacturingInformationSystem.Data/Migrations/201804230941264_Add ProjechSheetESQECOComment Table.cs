namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddProjechSheetESQECOCommentTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ProjectSheetECOComment",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Comment = c.String(nullable: false),
                        CommentDate = c.DateTime(nullable: false),
                        ProjectSheetId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ProjectSheet", t => t.ProjectSheetId)
                .Index(t => t.ProjectSheetId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProjectSheetECOComment", "ProjectSheetId", "dbo.ProjectSheet");
            DropIndex("dbo.ProjectSheetECOComment", new[] { "ProjectSheetId" });
            DropTable("dbo.ProjectSheetECOComment");
        }
    }
}
