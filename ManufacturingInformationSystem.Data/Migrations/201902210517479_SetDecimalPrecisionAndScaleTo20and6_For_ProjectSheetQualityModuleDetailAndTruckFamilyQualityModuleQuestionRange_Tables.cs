namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SetDecimalPrecisionAndScaleTo20and6_For_ProjectSheetQualityModuleDetailAndTruckFamilyQualityModuleQuestionRange_Tables : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "InputValue", c => c.Decimal(precision: 20, scale: 6));
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "FailedValue", c => c.Decimal(precision: 20, scale: 6));
            AlterColumn("dbo.TruckFamilyQualityModuleQuestionRange", "UpperLimit", c => c.Decimal(nullable: false, precision: 20, scale: 6));
            AlterColumn("dbo.TruckFamilyQualityModuleQuestionRange", "LowerLimit", c => c.Decimal(nullable: false, precision: 20, scale: 6));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.TruckFamilyQualityModuleQuestionRange", "LowerLimit", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.TruckFamilyQualityModuleQuestionRange", "UpperLimit", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "FailedValue", c => c.Decimal(precision: 20, scale: 4));
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "InputValue", c => c.Decimal(precision: 20, scale: 4));
        }
    }
}
