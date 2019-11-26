namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ChangeColumnName : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.ProcessSheetSubSchedules", name: "ProjecSheetId", newName: "ProjectSheetId");
            RenameIndex(table: "dbo.ProcessSheetSubSchedules", name: "IX_ProjecSheetId", newName: "IX_ProjectSheetId");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.ProcessSheetSubSchedules", name: "IX_ProjectSheetId", newName: "IX_ProjecSheetId");
            RenameColumn(table: "dbo.ProcessSheetSubSchedules", name: "ProjectSheetId", newName: "ProjecSheetId");
        }
    }
}
