namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class QAQualityModuleTables : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ApplicationUserType",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ApplicationUserId = c.Guid(nullable: false),
                        UserTypeId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.ApplicationUserId)
                .ForeignKey("dbo.UserType", t => t.UserTypeId)
                .Index(t => t.ApplicationUserId)
                .Index(t => t.UserTypeId);
            
            CreateTable(
                "dbo.UserType",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.PickListType",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(nullable: false, maxLength: 100),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
            CreateTable(
                "dbo.ProjectSheetQualityModuleDetailPickList",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ProjectSheetQualityModuleDetailId = c.Guid(nullable: false),
                        PickListId = c.Guid(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.QAPicklist", t => t.PickListId)
                .ForeignKey("dbo.ProjectSheetQualityModuleDetail", t => t.ProjectSheetQualityModuleDetailId)
                .Index(t => t.ProjectSheetQualityModuleDetailId)
                .Index(t => t.PickListId)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
            CreateTable(
                "dbo.QAPicklist",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(nullable: false, maxLength: 100),
                        IsActive = c.Boolean(nullable: false),
                        DisplayOrder = c.Int(nullable: false),
                        PicklistTypeId = c.Guid(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.PickListType", t => t.PicklistTypeId)
                .Index(t => t.PicklistTypeId)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
            CreateTable(
                "dbo.ProjectSheetQualityModuleDetail",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ProjectSheetQualityModuleId = c.Guid(nullable: false),
                        TruckFamilyQualityModuleQuestionId = c.Guid(nullable: false),
                        QualityCheckResultId = c.Guid(nullable: false),
                        SequenceNumber = c.Int(nullable: false),
                        TruckFamilyQualityModuleQuestionRangeId = c.Guid(nullable: false),
                        Comment = c.String(),
                        QualityInspectorId = c.Guid(nullable: false),
                        InspectedDateTime = c.DateTime(nullable: false),
                        QualityRepairPersonId = c.Guid(nullable: false),
                        RepairPersonAssignedDateTime = c.DateTime(nullable: false),
                        InputValue = c.Int(nullable: false),
                        FailedValue = c.Int(nullable: false),
                        HadIssue = c.Boolean(nullable: false),
                        IsSkipped = c.Boolean(nullable: false),
                        IsFixed = c.Boolean(nullable: false),
                        FixedDateTime = c.DateTime(nullable: false),
                        AdjustmentRootCauseId = c.String(),
                        IsVerified = c.Boolean(nullable: false),
                        VerifiedById = c.Guid(nullable: false),
                        VerifiedDateTime = c.DateTime(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.ProjectSheetQualityModule", t => t.ProjectSheetQualityModuleId)
                .ForeignKey("dbo.QualityCheckResult", t => t.QualityCheckResultId)
                .ForeignKey("dbo.ApplicationUser", t => t.QualityInspectorId)
                .ForeignKey("dbo.ApplicationUser", t => t.QualityRepairPersonId)
                .ForeignKey("dbo.TruckFamilyQualityModuleQuestion", t => t.TruckFamilyQualityModuleQuestionId)
                .ForeignKey("dbo.TruckFamilyQualityModuleQuestionRange", t => t.TruckFamilyQualityModuleQuestionRangeId)
                .ForeignKey("dbo.ApplicationUser", t => t.VerifiedById)
                .Index(t => t.ProjectSheetQualityModuleId)
                .Index(t => t.TruckFamilyQualityModuleQuestionId)
                .Index(t => t.QualityCheckResultId)
                .Index(t => t.TruckFamilyQualityModuleQuestionRangeId)
                .Index(t => t.QualityInspectorId)
                .Index(t => t.QualityRepairPersonId)
                .Index(t => t.VerifiedById)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
            CreateTable(
                "dbo.ProjectSheetQualityModule",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ProjectSheetId = c.Guid(nullable: false),
                        QualityModuleId = c.Guid(nullable: false),
                        FinalApprovalDoneBy = c.String(maxLength: 100),
                        FinalApprovalDoneDateTime = c.DateTime(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.ProjectSheet", t => t.ProjectSheetId)
                .ForeignKey("dbo.QualityModule", t => t.QualityModuleId)
                .Index(t => t.ProjectSheetId)
                .Index(t => t.QualityModuleId)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
            CreateTable(
                "dbo.QualityModule",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(nullable: false, maxLength: 100),
                        Caption = c.String(nullable: false, maxLength: 100),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
            CreateTable(
                "dbo.QualityCheckResult",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(nullable: false, maxLength: 100),
                        Caption = c.String(nullable: false, maxLength: 100),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
            CreateTable(
                "dbo.TruckFamilyQualityModuleQuestion",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        TruckFamilyQualityModuleQuestionSetId = c.Guid(nullable: false),
                        Question = c.String(nullable: false, maxLength: 100),
                        QuestionTypeId = c.Guid(nullable: false),
                        SequenceNumber = c.Int(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        PicklistTypeId = c.Guid(nullable: false),
                        IsRangePerModel = c.Boolean(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.PickListType", t => t.PicklistTypeId)
                .ForeignKey("dbo.QuestionType", t => t.QuestionTypeId)
                .ForeignKey("dbo.TruckFamilyQualityModuleQuestionSet", t => t.TruckFamilyQualityModuleQuestionSetId)
                .Index(t => t.TruckFamilyQualityModuleQuestionSetId)
                .Index(t => t.QuestionTypeId)
                .Index(t => t.PicklistTypeId)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
            CreateTable(
                "dbo.QuestionType",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(nullable: false, maxLength: 100),
                        Caption = c.String(nullable: false, maxLength: 100),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
            CreateTable(
                "dbo.TruckFamilyQualityModuleQuestionSet",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        TruckFamily = c.String(nullable: false, maxLength: 100),
                        QualityModuleId = c.Guid(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.QualityModule", t => t.QualityModuleId)
                .Index(t => t.QualityModuleId)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
            CreateTable(
                "dbo.TruckFamilyQualityModuleQuestionRange",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        TruckFamilyQualityModuleQuestionId = c.Guid(nullable: false),
                        UpperLimit = c.Int(nullable: false),
                        LowerLimit = c.Int(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        TruckModelId = c.Guid(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.TruckFamilyQualityModuleQuestion", t => t.TruckFamilyQualityModuleQuestionId)
                .ForeignKey("dbo.TruckModel", t => t.TruckModelId)
                .Index(t => t.TruckFamilyQualityModuleQuestionId)
                .Index(t => t.TruckModelId)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
            CreateTable(
                "dbo.QAQuestionCategory",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(nullable: false, maxLength: 100),
                        IsActive = c.Boolean(nullable: false),
                        DisplayOrder = c.Int(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
            CreateTable(
                "dbo.QAQuestionSeverity",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(nullable: false, maxLength: 100),
                        IsActive = c.Boolean(nullable: false),
                        DisplayOrder = c.Int(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.QAQuestionSeverity", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.QAQuestionSeverity", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.QAQuestionCategory", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.QAQuestionCategory", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetQualityModuleDetailPickList", "ProjectSheetQualityModuleDetailId", "dbo.ProjectSheetQualityModuleDetail");
            DropForeignKey("dbo.ProjectSheetQualityModuleDetail", "VerifiedById", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetQualityModuleDetail", "TruckFamilyQualityModuleQuestionRangeId", "dbo.TruckFamilyQualityModuleQuestionRange");
            DropForeignKey("dbo.TruckFamilyQualityModuleQuestionRange", "TruckModelId", "dbo.TruckModel");
            DropForeignKey("dbo.TruckFamilyQualityModuleQuestionRange", "TruckFamilyQualityModuleQuestionId", "dbo.TruckFamilyQualityModuleQuestion");
            DropForeignKey("dbo.TruckFamilyQualityModuleQuestionRange", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.TruckFamilyQualityModuleQuestionRange", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetQualityModuleDetail", "TruckFamilyQualityModuleQuestionId", "dbo.TruckFamilyQualityModuleQuestion");
            DropForeignKey("dbo.TruckFamilyQualityModuleQuestion", "TruckFamilyQualityModuleQuestionSetId", "dbo.TruckFamilyQualityModuleQuestionSet");
            DropForeignKey("dbo.TruckFamilyQualityModuleQuestionSet", "QualityModuleId", "dbo.QualityModule");
            DropForeignKey("dbo.TruckFamilyQualityModuleQuestionSet", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.TruckFamilyQualityModuleQuestionSet", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.TruckFamilyQualityModuleQuestion", "QuestionTypeId", "dbo.QuestionType");
            DropForeignKey("dbo.QuestionType", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.QuestionType", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.TruckFamilyQualityModuleQuestion", "PicklistTypeId", "dbo.PickListType");
            DropForeignKey("dbo.TruckFamilyQualityModuleQuestion", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.TruckFamilyQualityModuleQuestion", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetQualityModuleDetail", "QualityRepairPersonId", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetQualityModuleDetail", "QualityInspectorId", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetQualityModuleDetail", "QualityCheckResultId", "dbo.QualityCheckResult");
            DropForeignKey("dbo.QualityCheckResult", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.QualityCheckResult", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetQualityModuleDetail", "ProjectSheetQualityModuleId", "dbo.ProjectSheetQualityModule");
            DropForeignKey("dbo.ProjectSheetQualityModule", "QualityModuleId", "dbo.QualityModule");
            DropForeignKey("dbo.QualityModule", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.QualityModule", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetQualityModule", "ProjectSheetId", "dbo.ProjectSheet");
            DropForeignKey("dbo.ProjectSheetQualityModule", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetQualityModule", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetQualityModuleDetail", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetQualityModuleDetail", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetQualityModuleDetailPickList", "PickListId", "dbo.QAPicklist");
            DropForeignKey("dbo.QAPicklist", "PicklistTypeId", "dbo.PickListType");
            DropForeignKey("dbo.QAPicklist", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.QAPicklist", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetQualityModuleDetailPickList", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheetQualityModuleDetailPickList", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.PickListType", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.PickListType", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ApplicationUserType", "UserTypeId", "dbo.UserType");
            DropForeignKey("dbo.ApplicationUserType", "ApplicationUserId", "dbo.ApplicationUser");
            DropIndex("dbo.QAQuestionSeverity", new[] { "ModifiedBy" });
            DropIndex("dbo.QAQuestionSeverity", new[] { "CreatedBy" });
            DropIndex("dbo.QAQuestionCategory", new[] { "ModifiedBy" });
            DropIndex("dbo.QAQuestionCategory", new[] { "CreatedBy" });
            DropIndex("dbo.TruckFamilyQualityModuleQuestionRange", new[] { "ModifiedBy" });
            DropIndex("dbo.TruckFamilyQualityModuleQuestionRange", new[] { "CreatedBy" });
            DropIndex("dbo.TruckFamilyQualityModuleQuestionRange", new[] { "TruckModelId" });
            DropIndex("dbo.TruckFamilyQualityModuleQuestionRange", new[] { "TruckFamilyQualityModuleQuestionId" });
            DropIndex("dbo.TruckFamilyQualityModuleQuestionSet", new[] { "ModifiedBy" });
            DropIndex("dbo.TruckFamilyQualityModuleQuestionSet", new[] { "CreatedBy" });
            DropIndex("dbo.TruckFamilyQualityModuleQuestionSet", new[] { "QualityModuleId" });
            DropIndex("dbo.QuestionType", new[] { "ModifiedBy" });
            DropIndex("dbo.QuestionType", new[] { "CreatedBy" });
            DropIndex("dbo.TruckFamilyQualityModuleQuestion", new[] { "ModifiedBy" });
            DropIndex("dbo.TruckFamilyQualityModuleQuestion", new[] { "CreatedBy" });
            DropIndex("dbo.TruckFamilyQualityModuleQuestion", new[] { "PicklistTypeId" });
            DropIndex("dbo.TruckFamilyQualityModuleQuestion", new[] { "QuestionTypeId" });
            DropIndex("dbo.TruckFamilyQualityModuleQuestion", new[] { "TruckFamilyQualityModuleQuestionSetId" });
            DropIndex("dbo.QualityCheckResult", new[] { "ModifiedBy" });
            DropIndex("dbo.QualityCheckResult", new[] { "CreatedBy" });
            DropIndex("dbo.QualityModule", new[] { "ModifiedBy" });
            DropIndex("dbo.QualityModule", new[] { "CreatedBy" });
            DropIndex("dbo.ProjectSheetQualityModule", new[] { "ModifiedBy" });
            DropIndex("dbo.ProjectSheetQualityModule", new[] { "CreatedBy" });
            DropIndex("dbo.ProjectSheetQualityModule", new[] { "QualityModuleId" });
            DropIndex("dbo.ProjectSheetQualityModule", new[] { "ProjectSheetId" });
            DropIndex("dbo.ProjectSheetQualityModuleDetail", new[] { "ModifiedBy" });
            DropIndex("dbo.ProjectSheetQualityModuleDetail", new[] { "CreatedBy" });
            DropIndex("dbo.ProjectSheetQualityModuleDetail", new[] { "VerifiedById" });
            DropIndex("dbo.ProjectSheetQualityModuleDetail", new[] { "QualityRepairPersonId" });
            DropIndex("dbo.ProjectSheetQualityModuleDetail", new[] { "QualityInspectorId" });
            DropIndex("dbo.ProjectSheetQualityModuleDetail", new[] { "TruckFamilyQualityModuleQuestionRangeId" });
            DropIndex("dbo.ProjectSheetQualityModuleDetail", new[] { "QualityCheckResultId" });
            DropIndex("dbo.ProjectSheetQualityModuleDetail", new[] { "TruckFamilyQualityModuleQuestionId" });
            DropIndex("dbo.ProjectSheetQualityModuleDetail", new[] { "ProjectSheetQualityModuleId" });
            DropIndex("dbo.QAPicklist", new[] { "ModifiedBy" });
            DropIndex("dbo.QAPicklist", new[] { "CreatedBy" });
            DropIndex("dbo.QAPicklist", new[] { "PicklistTypeId" });
            DropIndex("dbo.ProjectSheetQualityModuleDetailPickList", new[] { "ModifiedBy" });
            DropIndex("dbo.ProjectSheetQualityModuleDetailPickList", new[] { "CreatedBy" });
            DropIndex("dbo.ProjectSheetQualityModuleDetailPickList", new[] { "PickListId" });
            DropIndex("dbo.ProjectSheetQualityModuleDetailPickList", new[] { "ProjectSheetQualityModuleDetailId" });
            DropIndex("dbo.PickListType", new[] { "ModifiedBy" });
            DropIndex("dbo.PickListType", new[] { "CreatedBy" });
            DropIndex("dbo.ApplicationUserType", new[] { "UserTypeId" });
            DropIndex("dbo.ApplicationUserType", new[] { "ApplicationUserId" });
            DropTable("dbo.QAQuestionSeverity");
            DropTable("dbo.QAQuestionCategory");
            DropTable("dbo.TruckFamilyQualityModuleQuestionRange");
            DropTable("dbo.TruckFamilyQualityModuleQuestionSet");
            DropTable("dbo.QuestionType");
            DropTable("dbo.TruckFamilyQualityModuleQuestion");
            DropTable("dbo.QualityCheckResult");
            DropTable("dbo.QualityModule");
            DropTable("dbo.ProjectSheetQualityModule");
            DropTable("dbo.ProjectSheetQualityModuleDetail");
            DropTable("dbo.QAPicklist");
            DropTable("dbo.ProjectSheetQualityModuleDetailPickList");
            DropTable("dbo.PickListType");
            DropTable("dbo.UserType");
            DropTable("dbo.ApplicationUserType");
        }
    }
}
