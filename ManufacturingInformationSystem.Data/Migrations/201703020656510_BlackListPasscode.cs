namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class BlackListPasscode : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ApplicationUserType", "ApplicationUserId", "dbo.ApplicationUser");
            DropForeignKey("dbo.ApplicationUserType", "UserTypeId", "dbo.UserType");
            DropIndex("dbo.ApplicationUserType", new[] { "ApplicationUserId" });
            DropIndex("dbo.ApplicationUserType", new[] { "UserTypeId" });
            CreateTable(
                "dbo.BlacklistPasscode",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Passcode = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            AlterColumn("dbo.Station", "BarCode", c => c.String(nullable: false, maxLength: 50));
            DropTable("dbo.ApplicationUserType");
            DropTable("dbo.UserType");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.UserType",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.ApplicationUserType",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ApplicationUserId = c.Guid(nullable: false),
                        UserTypeId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            AlterColumn("dbo.Station", "BarCode", c => c.String(nullable: false, maxLength: 12));
            DropTable("dbo.BlacklistPasscode");
            CreateIndex("dbo.ApplicationUserType", "UserTypeId");
            CreateIndex("dbo.ApplicationUserType", "ApplicationUserId");
            AddForeignKey("dbo.ApplicationUserType", "UserTypeId", "dbo.UserType", "Id");
            AddForeignKey("dbo.ApplicationUserType", "ApplicationUserId", "dbo.ApplicationUser", "Id");
        }
    }
}
