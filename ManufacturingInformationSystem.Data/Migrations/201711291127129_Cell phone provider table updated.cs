namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Cellphoneprovidertableupdated : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.CellProvider",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Code = c.String(nullable: false, maxLength: 50),
                        CellphoneProviderName = c.String(nullable: false, maxLength: 50),
                        SMSDomain = c.String(maxLength: 200),
                        ProviderSetting = c.String(maxLength: 200),
                        IsActive = c.Boolean(nullable: false),
                        CreatedById = c.Guid(nullable: false),
                        CreatedDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedById)
                .Index(t => t.CreatedById);
            
            DropTable("dbo.CellProviders");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.CellProviders",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(nullable: false, maxLength: 50),
                        Caption = c.String(nullable: false, maxLength: 50),
                        ExtraSetting = c.String(maxLength: 200),
                        ProviderSetting = c.String(maxLength: 200),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            DropForeignKey("dbo.CellProvider", "CreatedById", "dbo.ApplicationUser");
            DropIndex("dbo.CellProvider", new[] { "CreatedById" });
            DropTable("dbo.CellProvider");
        }
    }
}
