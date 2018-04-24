namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AlterTableProjectSheetAddEcoCommentPropertyandDeleteProjectSheetESQECOCommentTable : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ProjectSheetECOComment", "ProjectSheetId", "dbo.ProjectSheet");
            DropIndex("dbo.ProjectSheetECOComment", new[] { "ProjectSheetId" });
            AddColumn("dbo.ProjectSheet", "ECOComment", c => c.String());
            DropTable("dbo.ProjectSheetECOComment");
        }
        
        public override void Down()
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
                .PrimaryKey(t => t.Id);
            
            DropColumn("dbo.ProjectSheet", "ECOComment");
            CreateIndex("dbo.ProjectSheetECOComment", "ProjectSheetId");
            AddForeignKey("dbo.ProjectSheetECOComment", "ProjectSheetId", "dbo.ProjectSheet", "Id");
        }
    }
}
