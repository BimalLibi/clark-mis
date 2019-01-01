namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProjectSheetQualityModuleDetailDecimalPrecision : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "InputValue", c => c.Decimal(precision: 20, scale: 4));
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "FailedValue", c => c.Decimal(precision: 20, scale: 4));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "FailedValue", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "InputValue", c => c.Decimal(precision: 18, scale: 2));
        }
    }
}
