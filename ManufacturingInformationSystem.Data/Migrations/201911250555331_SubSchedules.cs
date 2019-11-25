namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SubSchedules : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.ProcessSheetSubSchedulePicklist", new[] { "CreatedByUser_Id" });
            DropIndex("dbo.ProcessSheetSubSchedulePicklistProcessingStage", new[] { "CreatedByUser_Id" });
            DropIndex("dbo.ProcessSheetSubSchedulePicklistProcessingStageLog", new[] { "CreatedByUser_Id" });
            DropIndex("dbo.ProcessSheetSubScheduleProcessingStageStatus", new[] { "CreatedByUser_Id" });
            DropIndex("dbo.ProcessSheetSubSchedules", new[] { "CreatedByUser_Id" });
            DropColumn("dbo.ProcessSheetSubSchedulePicklist", "CreatedBy");
            DropColumn("dbo.ProcessSheetSubSchedulePicklistProcessingStage", "CreatedBy");
            DropColumn("dbo.ProcessSheetSubSchedulePicklistProcessingStageLog", "CreatedBy");
            DropColumn("dbo.ProcessSheetSubScheduleProcessingStageStatus", "CreatedBy");
            DropColumn("dbo.ProcessSheetSubSchedules", "CreatedBy");
            RenameColumn(table: "dbo.ProcessSheetSubSchedulePicklist", name: "CreatedByUser_Id", newName: "CreatedBy");
            RenameColumn(table: "dbo.ProcessSheetSubSchedulePicklistProcessingStage", name: "CreatedByUser_Id", newName: "CreatedBy");
            RenameColumn(table: "dbo.ProcessSheetSubSchedulePicklistProcessingStageLog", name: "CreatedByUser_Id", newName: "CreatedBy");
            RenameColumn(table: "dbo.ProcessSheetSubScheduleProcessingStageStatus", name: "CreatedByUser_Id", newName: "CreatedBy");
            RenameColumn(table: "dbo.ProcessSheetSubSchedules", name: "CreatedByUser_Id", newName: "CreatedBy");
            AlterColumn("dbo.ProcessSheetSubSchedulePicklist", "CreatedBy", c => c.Guid(nullable: false));
            AlterColumn("dbo.ProcessSheetSubSchedulePicklistProcessingStage", "CreatedBy", c => c.Guid(nullable: false));
            AlterColumn("dbo.ProcessSheetSubSchedulePicklistProcessingStageLog", "CreatedBy", c => c.Guid(nullable: false));
            AlterColumn("dbo.ProcessSheetSubScheduleProcessingStageStatus", "CreatedBy", c => c.Guid(nullable: false));
            AlterColumn("dbo.ProcessSheetSubSchedules", "CreatedBy", c => c.Guid(nullable: false));
            CreateIndex("dbo.ProcessSheetSubSchedulePicklist", "CreatedBy");
            CreateIndex("dbo.ProcessSheetSubSchedulePicklistProcessingStage", "CreatedBy");
            CreateIndex("dbo.ProcessSheetSubSchedulePicklistProcessingStageLog", "CreatedBy");
            CreateIndex("dbo.ProcessSheetSubScheduleProcessingStageStatus", "CreatedBy");
            CreateIndex("dbo.ProcessSheetSubSchedules", "CreatedBy");
        }
        
        public override void Down()
        {
            DropIndex("dbo.ProcessSheetSubSchedules", new[] { "CreatedBy" });
            DropIndex("dbo.ProcessSheetSubScheduleProcessingStageStatus", new[] { "CreatedBy" });
            DropIndex("dbo.ProcessSheetSubSchedulePicklistProcessingStageLog", new[] { "CreatedBy" });
            DropIndex("dbo.ProcessSheetSubSchedulePicklistProcessingStage", new[] { "CreatedBy" });
            DropIndex("dbo.ProcessSheetSubSchedulePicklist", new[] { "CreatedBy" });
            AlterColumn("dbo.ProcessSheetSubSchedules", "CreatedBy", c => c.Guid());
            AlterColumn("dbo.ProcessSheetSubScheduleProcessingStageStatus", "CreatedBy", c => c.Guid());
            AlterColumn("dbo.ProcessSheetSubSchedulePicklistProcessingStageLog", "CreatedBy", c => c.Guid());
            AlterColumn("dbo.ProcessSheetSubSchedulePicklistProcessingStage", "CreatedBy", c => c.Guid());
            AlterColumn("dbo.ProcessSheetSubSchedulePicklist", "CreatedBy", c => c.Guid());
            RenameColumn(table: "dbo.ProcessSheetSubSchedules", name: "CreatedBy", newName: "CreatedByUser_Id");
            RenameColumn(table: "dbo.ProcessSheetSubScheduleProcessingStageStatus", name: "CreatedBy", newName: "CreatedByUser_Id");
            RenameColumn(table: "dbo.ProcessSheetSubSchedulePicklistProcessingStageLog", name: "CreatedBy", newName: "CreatedByUser_Id");
            RenameColumn(table: "dbo.ProcessSheetSubSchedulePicklistProcessingStage", name: "CreatedBy", newName: "CreatedByUser_Id");
            RenameColumn(table: "dbo.ProcessSheetSubSchedulePicklist", name: "CreatedBy", newName: "CreatedByUser_Id");
            AddColumn("dbo.ProcessSheetSubSchedules", "CreatedBy", c => c.Guid(nullable: false));
            AddColumn("dbo.ProcessSheetSubScheduleProcessingStageStatus", "CreatedBy", c => c.Guid(nullable: false));
            AddColumn("dbo.ProcessSheetSubSchedulePicklistProcessingStageLog", "CreatedBy", c => c.Guid(nullable: false));
            AddColumn("dbo.ProcessSheetSubSchedulePicklistProcessingStage", "CreatedBy", c => c.Guid(nullable: false));
            AddColumn("dbo.ProcessSheetSubSchedulePicklist", "CreatedBy", c => c.Guid(nullable: false));
            CreateIndex("dbo.ProcessSheetSubSchedules", "CreatedByUser_Id");
            CreateIndex("dbo.ProcessSheetSubScheduleProcessingStageStatus", "CreatedByUser_Id");
            CreateIndex("dbo.ProcessSheetSubSchedulePicklistProcessingStageLog", "CreatedByUser_Id");
            CreateIndex("dbo.ProcessSheetSubSchedulePicklistProcessingStage", "CreatedByUser_Id");
            CreateIndex("dbo.ProcessSheetSubSchedulePicklist", "CreatedByUser_Id");
        }
    }
}
