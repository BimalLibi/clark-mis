namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class QAQuestionFileReDesign : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.TruckFamilyQualityModuleQuestionFiles", "FileURL", c => c.String());
            AddColumn("dbo.TruckFamilyQualityModuleQuestionFiles", "FileSelectionName", c => c.String());
            AddColumn("dbo.TruckFamilyQualityModuleQuestionFiles", "DisplayFileName", c => c.String());
            AddColumn("dbo.TruckFamilyQualityModuleQuestionFiles", "DisplayFileSize", c => c.String());
            AddColumn("dbo.TruckFamilyQualityModuleQuestionFiles", "DisplayFileExtension", c => c.String());
            DropColumn("dbo.TruckFamilyQualityModuleQuestionFiles", "PDFFileURL");
            DropColumn("dbo.TruckFamilyQualityModuleQuestionFiles", "VideoFileURL");
        }
        
        public override void Down()
        {
            AddColumn("dbo.TruckFamilyQualityModuleQuestionFiles", "VideoFileURL", c => c.String());
            AddColumn("dbo.TruckFamilyQualityModuleQuestionFiles", "PDFFileURL", c => c.String());
            DropColumn("dbo.TruckFamilyQualityModuleQuestionFiles", "DisplayFileExtension");
            DropColumn("dbo.TruckFamilyQualityModuleQuestionFiles", "DisplayFileSize");
            DropColumn("dbo.TruckFamilyQualityModuleQuestionFiles", "DisplayFileName");
            DropColumn("dbo.TruckFamilyQualityModuleQuestionFiles", "FileSelectionName");
            DropColumn("dbo.TruckFamilyQualityModuleQuestionFiles", "FileURL");
        }
    }
}
