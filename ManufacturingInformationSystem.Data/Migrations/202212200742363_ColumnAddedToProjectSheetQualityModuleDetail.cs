namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ColumnAddedToProjectSheetQualityModuleDetail : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ProjectSheetQualityModuleDetail", "MovedToCheckInAtFinalById", c => c.Guid());
            AddColumn("dbo.ProjectSheetQualityModuleDetail", "MovedToCheckInAtFinal", c => c.Boolean());
            AddColumn("dbo.ProjectSheetQualityModuleDetail", "MovedToCheckInAtFinalDateTime", c => c.DateTime());
            AddColumn("dbo.ProjectSheetQualityModuleDetail", "AllowCheckInAtFinal", c => c.Boolean(nullable: false,defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ProjectSheetQualityModuleDetail", "AllowCheckInAtFinal");
            DropColumn("dbo.ProjectSheetQualityModuleDetail", "MovedToCheckInAtFinalDateTime");
            DropColumn("dbo.ProjectSheetQualityModuleDetail", "MovedToCheckInAtFinal");
            DropColumn("dbo.ProjectSheetQualityModuleDetail", "MovedToCheckInAtFinalById");
        }
    }
}
