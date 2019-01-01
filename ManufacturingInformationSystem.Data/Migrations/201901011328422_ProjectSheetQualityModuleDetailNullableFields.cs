namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProjectSheetQualityModuleDetailNullableFields : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.ProjectSheetQualityModuleDetail", new[] { "QualityCheckResultId" });
            DropIndex("dbo.ProjectSheetQualityModuleDetail", new[] { "QualityInspectorId" });
            DropIndex("dbo.ProjectSheetQualityModuleDetail", new[] { "QualityRepairPersonId" });
            AlterColumn("dbo.ProjectSheetQualityModule", "FinalApprovalDoneBy", c => c.Guid());
            AlterColumn("dbo.ProjectSheetQualityModule", "FinalApprovalDoneDateTime", c => c.DateTime());
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "QualityCheckResultId", c => c.Guid());
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "QualityInspectorId", c => c.Guid());
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "InspectedDateTime", c => c.DateTime());
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "QualityRepairPersonId", c => c.Guid());
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "RepairPersonAssignedDateTime", c => c.DateTime());
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "InputValue", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "FailedValue", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "HadIssue", c => c.Boolean());
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "IsSkipped", c => c.Boolean());
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "IsFixed", c => c.Boolean());
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "FixedDateTime", c => c.DateTime());
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "AdjustmentRootCauseId", c => c.Guid());
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "IsVerified", c => c.Boolean());
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "VerifiedDateTime", c => c.DateTime());
            CreateIndex("dbo.ProjectSheetQualityModule", "FinalApprovalDoneBy");
            CreateIndex("dbo.ProjectSheetQualityModuleDetail", "QualityCheckResultId");
            CreateIndex("dbo.ProjectSheetQualityModuleDetail", "QualityInspectorId");
            CreateIndex("dbo.ProjectSheetQualityModuleDetail", "QualityRepairPersonId");
            CreateIndex("dbo.ProjectSheetQualityModuleDetail", "AdjustmentRootCauseId");
            AddForeignKey("dbo.ProjectSheetQualityModule", "FinalApprovalDoneBy", "dbo.ApplicationUser", "Id");
            AddForeignKey("dbo.ProjectSheetQualityModuleDetail", "AdjustmentRootCauseId", "dbo.AdjustmentRootCause", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProjectSheetQualityModuleDetail", "AdjustmentRootCauseId", "dbo.AdjustmentRootCause");
            DropForeignKey("dbo.ProjectSheetQualityModule", "FinalApprovalDoneBy", "dbo.ApplicationUser");
            DropIndex("dbo.ProjectSheetQualityModuleDetail", new[] { "AdjustmentRootCauseId" });
            DropIndex("dbo.ProjectSheetQualityModuleDetail", new[] { "QualityRepairPersonId" });
            DropIndex("dbo.ProjectSheetQualityModuleDetail", new[] { "QualityInspectorId" });
            DropIndex("dbo.ProjectSheetQualityModuleDetail", new[] { "QualityCheckResultId" });
            DropIndex("dbo.ProjectSheetQualityModule", new[] { "FinalApprovalDoneBy" });
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "VerifiedDateTime", c => c.DateTime(nullable: false));
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "IsVerified", c => c.Boolean(nullable: false));
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "AdjustmentRootCauseId", c => c.String());
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "FixedDateTime", c => c.DateTime(nullable: false));
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "IsFixed", c => c.Boolean(nullable: false));
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "IsSkipped", c => c.Boolean(nullable: false));
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "HadIssue", c => c.Boolean(nullable: false));
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "FailedValue", c => c.Int(nullable: false));
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "InputValue", c => c.Int(nullable: false));
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "RepairPersonAssignedDateTime", c => c.DateTime(nullable: false));
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "QualityRepairPersonId", c => c.Guid(nullable: false));
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "InspectedDateTime", c => c.DateTime(nullable: false));
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "QualityInspectorId", c => c.Guid(nullable: false));
            AlterColumn("dbo.ProjectSheetQualityModuleDetail", "QualityCheckResultId", c => c.Guid(nullable: false));
            AlterColumn("dbo.ProjectSheetQualityModule", "FinalApprovalDoneDateTime", c => c.DateTime(nullable: false));
            AlterColumn("dbo.ProjectSheetQualityModule", "FinalApprovalDoneBy", c => c.String(maxLength: 100));
            CreateIndex("dbo.ProjectSheetQualityModuleDetail", "QualityRepairPersonId");
            CreateIndex("dbo.ProjectSheetQualityModuleDetail", "QualityInspectorId");
            CreateIndex("dbo.ProjectSheetQualityModuleDetail", "QualityCheckResultId");
        }
    }
}
