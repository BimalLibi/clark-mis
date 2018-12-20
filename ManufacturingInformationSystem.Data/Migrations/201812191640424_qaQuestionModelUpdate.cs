namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class qaQuestionModelUpdate : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.TruckFamilyQualityModuleQuestion", "CategoryId", c => c.Guid(nullable: false));
            AddColumn("dbo.TruckFamilyQualityModuleQuestion", "SeverityId", c => c.Guid(nullable: false));
            CreateIndex("dbo.TruckFamilyQualityModuleQuestion", "CategoryId");
            CreateIndex("dbo.TruckFamilyQualityModuleQuestion", "SeverityId");
            AddForeignKey("dbo.TruckFamilyQualityModuleQuestion", "CategoryId", "dbo.QAQuestionCategory", "Id");
            AddForeignKey("dbo.TruckFamilyQualityModuleQuestion", "SeverityId", "dbo.QAQuestionSeverity", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.TruckFamilyQualityModuleQuestion", "SeverityId", "dbo.QAQuestionSeverity");
            DropForeignKey("dbo.TruckFamilyQualityModuleQuestion", "CategoryId", "dbo.QAQuestionCategory");
            DropIndex("dbo.TruckFamilyQualityModuleQuestion", new[] { "SeverityId" });
            DropIndex("dbo.TruckFamilyQualityModuleQuestion", new[] { "CategoryId" });
            DropColumn("dbo.TruckFamilyQualityModuleQuestion", "SeverityId");
            DropColumn("dbo.TruckFamilyQualityModuleQuestion", "CategoryId");
        }
    }
}
