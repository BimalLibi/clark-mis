namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updated : DbMigration
    {
        public override void Up()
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
            
            AddColumn("dbo.ApplicationUser", "CellProviders", c => c.Guid());
            DropColumn("dbo.ApplicationUser", "AndOnCellProviders");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ApplicationUser", "AndOnCellProviders", c => c.String(maxLength: 50));
            DropColumn("dbo.ApplicationUser", "CellProviders");
            DropTable("dbo.CellProviders");
        }
    }
}
