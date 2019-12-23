namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Materials : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MaterialsProcessingStage",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(maxLength: 50),
                        Caption = c.String(maxLength: 50),
                        SequenceNumber = c.Int(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.ProcessSheetMaterials",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ProjectSheetId = c.Guid(nullable: false),
                        ScheduledDate = c.DateTime(nullable: false),
                        IsDisplayed = c.Boolean(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.ProjectSheet", t => t.ProjectSheetId)
                .Index(t => t.ProjectSheetId)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
            CreateTable(
                "dbo.ProcessSheetMaterialsProcessingStage",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        MaterialsProcessingStageId = c.Guid(nullable: false),
                        IsCompleted = c.Boolean(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.MaterialsProcessingStage", t => t.MaterialsProcessingStageId)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .Index(t => t.MaterialsProcessingStageId)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
            CreateTable(
                "dbo.ProcessSheetMaterialsProcessingStageLog",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ProcessSheetMaterialsProcessingStageId = c.Guid(nullable: false),
                        IsCompleted = c.Boolean(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ProcessSheetMaterialsProcessingStage", t => t.ProcessSheetMaterialsProcessingStageId)
                .Index(t => t.ProcessSheetMaterialsProcessingStageId)
                .Index(t => t.CreatedBy);
            
            CreateTable(
                "dbo.ProcessSheetMaterialsProcessingStageStatus",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ProjectSheetId = c.Guid(nullable: false),
                        MaterialsProcessingStageId = c.Guid(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.MaterialsProcessingStage", t => t.MaterialsProcessingStageId)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.ProjectSheet", t => t.ProjectSheetId)
                .Index(t => t.ProjectSheetId)
                .Index(t => t.MaterialsProcessingStageId)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProcessSheetMaterialsProcessingStageStatus", "ProjectSheetId", "dbo.ProjectSheet");
            DropForeignKey("dbo.ProcessSheetMaterialsProcessingStageStatus", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProcessSheetMaterialsProcessingStageStatus", "MaterialsProcessingStageId", "dbo.MaterialsProcessingStage");
            DropForeignKey("dbo.ProcessSheetMaterialsProcessingStageStatus", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProcessSheetMaterialsProcessingStageLog", "ProcessSheetMaterialsProcessingStageId", "dbo.ProcessSheetMaterialsProcessingStage");
            DropForeignKey("dbo.ProcessSheetMaterialsProcessingStageLog", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProcessSheetMaterialsProcessingStage", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProcessSheetMaterialsProcessingStage", "MaterialsProcessingStageId", "dbo.MaterialsProcessingStage");
            DropForeignKey("dbo.ProcessSheetMaterialsProcessingStage", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProcessSheetMaterials", "ProjectSheetId", "dbo.ProjectSheet");
            DropForeignKey("dbo.ProcessSheetMaterials", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProcessSheetMaterials", "CreatedBy", "dbo.ApplicationUser");
            DropIndex("dbo.ProcessSheetMaterialsProcessingStageStatus", new[] { "ModifiedBy" });
            DropIndex("dbo.ProcessSheetMaterialsProcessingStageStatus", new[] { "CreatedBy" });
            DropIndex("dbo.ProcessSheetMaterialsProcessingStageStatus", new[] { "MaterialsProcessingStageId" });
            DropIndex("dbo.ProcessSheetMaterialsProcessingStageStatus", new[] { "ProjectSheetId" });
            DropIndex("dbo.ProcessSheetMaterialsProcessingStageLog", new[] { "CreatedBy" });
            DropIndex("dbo.ProcessSheetMaterialsProcessingStageLog", new[] { "ProcessSheetMaterialsProcessingStageId" });
            DropIndex("dbo.ProcessSheetMaterialsProcessingStage", new[] { "ModifiedBy" });
            DropIndex("dbo.ProcessSheetMaterialsProcessingStage", new[] { "CreatedBy" });
            DropIndex("dbo.ProcessSheetMaterialsProcessingStage", new[] { "MaterialsProcessingStageId" });
            DropIndex("dbo.ProcessSheetMaterials", new[] { "ModifiedBy" });
            DropIndex("dbo.ProcessSheetMaterials", new[] { "CreatedBy" });
            DropIndex("dbo.ProcessSheetMaterials", new[] { "ProjectSheetId" });
            DropTable("dbo.ProcessSheetMaterialsProcessingStageStatus");
            DropTable("dbo.ProcessSheetMaterialsProcessingStageLog");
            DropTable("dbo.ProcessSheetMaterialsProcessingStage");
            DropTable("dbo.ProcessSheetMaterials");
            DropTable("dbo.MaterialsProcessingStage");
        }
    }
}
