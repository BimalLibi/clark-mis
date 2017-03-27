namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ChangeInProjectSheetScheduleTable : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.ProjectSheetSchedules", new[] { "ProcessingStageId" });
            AddColumn("dbo.ProjectSheetSchedules", "IsDisplayed", c => c.Boolean(nullable: false));
            AlterColumn("dbo.ProjectSheetSchedules", "ProcessingStageId", c => c.Guid());
            CreateIndex("dbo.ProjectSheetSchedules", "ProcessingStageId");
        }
        
        public override void Down()
        {
            DropIndex("dbo.ProjectSheetSchedules", new[] { "ProcessingStageId" });
            AlterColumn("dbo.ProjectSheetSchedules", "ProcessingStageId", c => c.Guid(nullable: false));
            DropColumn("dbo.ProjectSheetSchedules", "IsDisplayed");
            CreateIndex("dbo.ProjectSheetSchedules", "ProcessingStageId");
        }
    }
}
