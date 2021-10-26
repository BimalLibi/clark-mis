namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class QAQuestionFileTableAdded : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.TruckFamilyQualityModuleQuestionFiles",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        TruckFamilyQualityModuleQuestionId = c.Guid(nullable: false),
                        PDFFileURL = c.String(),
                        VideoFileURL = c.String(),
                        IsActive = c.Boolean(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.TruckFamilyQualityModuleQuestion", t => t.TruckFamilyQualityModuleQuestionId)
                .Index(t => t.TruckFamilyQualityModuleQuestionId)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
            AddColumn("dbo.TruckFamilyQualityModuleQuestion", "InspectionProcess", c => c.String());
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.TruckFamilyQualityModuleQuestionFiles", "TruckFamilyQualityModuleQuestionId", "dbo.TruckFamilyQualityModuleQuestion");
            DropForeignKey("dbo.TruckFamilyQualityModuleQuestionFiles", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.TruckFamilyQualityModuleQuestionFiles", "CreatedBy", "dbo.ApplicationUser");
            DropIndex("dbo.TruckFamilyQualityModuleQuestionFiles", new[] { "ModifiedBy" });
            DropIndex("dbo.TruckFamilyQualityModuleQuestionFiles", new[] { "CreatedBy" });
            DropIndex("dbo.TruckFamilyQualityModuleQuestionFiles", new[] { "TruckFamilyQualityModuleQuestionId" });
            DropColumn("dbo.TruckFamilyQualityModuleQuestion", "InspectionProcess");
            DropTable("dbo.TruckFamilyQualityModuleQuestionFiles");
        }
    }
}
