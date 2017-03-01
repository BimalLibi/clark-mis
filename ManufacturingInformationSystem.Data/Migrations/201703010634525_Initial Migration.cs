namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialMigration : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ApplicationModule",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(nullable: false, maxLength: 100),
                        Caption = c.String(nullable: false, maxLength: 100),
                        OrderNumber = c.Int(nullable: false),
                        Description = c.String(maxLength: 1000),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.ApplicationRoleModule",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ApplicationRoleId = c.Guid(nullable: false),
                        ApplicationModuleId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationModule", t => t.ApplicationModuleId)
                .ForeignKey("dbo.ApplicationRole", t => t.ApplicationRoleId)
                .Index(t => t.ApplicationRoleId)
                .Index(t => t.ApplicationModuleId);
            
            CreateTable(
                "dbo.ApplicationRole",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        IsVisible = c.Boolean(nullable: false),
                        Description = c.String(maxLength: 1000),
                        Name = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "RoleNameIndex");
            
            CreateTable(
                "dbo.ApplicationUserRole",
                c => new
                    {
                        UserId = c.Guid(nullable: false),
                        RoleId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => new { t.UserId, t.RoleId })
                .ForeignKey("dbo.ApplicationRole", t => t.RoleId)
                .ForeignKey("dbo.ApplicationUser", t => t.UserId)
                .Index(t => t.UserId)
                .Index(t => t.RoleId);
            
            CreateTable(
                "dbo.ApplicationUserModule",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ApplicationUserId = c.Guid(nullable: false),
                        ApplicationModuleId = c.Guid(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationModule", t => t.ApplicationModuleId)
                .ForeignKey("dbo.ApplicationUser", t => t.ApplicationUserId)
                .Index(t => t.ApplicationUserId)
                .Index(t => t.ApplicationModuleId);
            
            CreateTable(
                "dbo.ApplicationUser",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        FirstName = c.String(nullable: false, maxLength: 50),
                        LastName = c.String(nullable: false, maxLength: 50),
                        PassCode = c.String(),
                        IsActive = c.Boolean(nullable: false),
                        Email = c.String(maxLength: 256),
                        EmailConfirmed = c.Boolean(nullable: false),
                        PasswordHash = c.String(),
                        SecurityStamp = c.String(),
                        PhoneNumber = c.String(),
                        PhoneNumberConfirmed = c.Boolean(nullable: false),
                        TwoFactorEnabled = c.Boolean(nullable: false),
                        LockoutEndDateUtc = c.DateTime(),
                        LockoutEnabled = c.Boolean(nullable: false),
                        AccessFailedCount = c.Int(nullable: false),
                        UserName = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.UserName, unique: true, name: "UserNameIndex");
            
            CreateTable(
                "dbo.ApplicationUserClaim",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Guid(nullable: false),
                        ClaimType = c.String(),
                        ClaimValue = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.UserId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.ApplicationUserLogin",
                c => new
                    {
                        LoginProvider = c.String(nullable: false, maxLength: 128),
                        ProviderKey = c.String(nullable: false, maxLength: 128),
                        UserId = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => new { t.LoginProvider, t.ProviderKey, t.UserId })
                .ForeignKey("dbo.ApplicationUser", t => t.UserId)
                .Index(t => t.UserId);
            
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
                "dbo.ECRStatus",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(maxLength: 50),
                        Caption = c.String(maxLength: 50),
                        IsActive = c.Boolean(nullable: false),
                        IsSystem = c.Boolean(),
                        TypeOfStatus = c.String(maxLength: 50),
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
                "dbo.Station",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(maxLength: 20),
                        Caption = c.String(maxLength: 20),
                        BarCode = c.String(maxLength: 50),
                        IsActive = c.Boolean(nullable: false),
                        ProcessingStageId = c.Guid(nullable: false),
                        CreatedBy = c.Guid(),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.ProcessingStage", t => t.ProcessingStageId)
                .Index(t => t.ProcessingStageId)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
            CreateTable(
                "dbo.ProcessingStage",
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
                "dbo.TruckModel",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(maxLength: 20),
                        Caption = c.String(maxLength: 20),
                        TruckFamilyName = c.String(maxLength: 50),
                        TruckModelCategoryId = c.Guid(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.TruckModelCategory", t => t.TruckModelCategoryId)
                .Index(t => t.TruckModelCategoryId)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
            CreateTable(
                "dbo.TruckModelCategory",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(maxLength: 20),
                        Caption = c.String(maxLength: 20),
                        DisplayOrderNumber = c.Int(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        CreatedBy = c.Guid(),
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
            DropForeignKey("dbo.TruckModel", "TruckModelCategoryId", "dbo.TruckModelCategory");
            DropForeignKey("dbo.TruckModelCategory", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.TruckModelCategory", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.TruckModel", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.TruckModel", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.Station", "ProcessingStageId", "dbo.ProcessingStage");
            DropForeignKey("dbo.Station", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.Station", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ECRStatus", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ECRStatus", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ApplicationUserType", "UserTypeId", "dbo.UserType");
            DropForeignKey("dbo.ApplicationUserType", "ApplicationUserId", "dbo.ApplicationUser");
            DropForeignKey("dbo.ApplicationUserModule", "ApplicationUserId", "dbo.ApplicationUser");
            DropForeignKey("dbo.ApplicationUserRole", "UserId", "dbo.ApplicationUser");
            DropForeignKey("dbo.ApplicationUserLogin", "UserId", "dbo.ApplicationUser");
            DropForeignKey("dbo.ApplicationUserClaim", "UserId", "dbo.ApplicationUser");
            DropForeignKey("dbo.ApplicationUserModule", "ApplicationModuleId", "dbo.ApplicationModule");
            DropForeignKey("dbo.ApplicationRoleModule", "ApplicationRoleId", "dbo.ApplicationRole");
            DropForeignKey("dbo.ApplicationUserRole", "RoleId", "dbo.ApplicationRole");
            DropForeignKey("dbo.ApplicationRoleModule", "ApplicationModuleId", "dbo.ApplicationModule");
            DropIndex("dbo.TruckModelCategory", new[] { "ModifiedBy" });
            DropIndex("dbo.TruckModelCategory", new[] { "CreatedBy" });
            DropIndex("dbo.TruckModel", new[] { "ModifiedBy" });
            DropIndex("dbo.TruckModel", new[] { "CreatedBy" });
            DropIndex("dbo.TruckModel", new[] { "TruckModelCategoryId" });
            DropIndex("dbo.Station", new[] { "ModifiedBy" });
            DropIndex("dbo.Station", new[] { "CreatedBy" });
            DropIndex("dbo.Station", new[] { "ProcessingStageId" });
            DropIndex("dbo.ECRStatus", new[] { "ModifiedBy" });
            DropIndex("dbo.ECRStatus", new[] { "CreatedBy" });
            DropIndex("dbo.ApplicationUserType", new[] { "UserTypeId" });
            DropIndex("dbo.ApplicationUserType", new[] { "ApplicationUserId" });
            DropIndex("dbo.ApplicationUserLogin", new[] { "UserId" });
            DropIndex("dbo.ApplicationUserClaim", new[] { "UserId" });
            DropIndex("dbo.ApplicationUser", "UserNameIndex");
            DropIndex("dbo.ApplicationUserModule", new[] { "ApplicationModuleId" });
            DropIndex("dbo.ApplicationUserModule", new[] { "ApplicationUserId" });
            DropIndex("dbo.ApplicationUserRole", new[] { "RoleId" });
            DropIndex("dbo.ApplicationUserRole", new[] { "UserId" });
            DropIndex("dbo.ApplicationRole", "RoleNameIndex");
            DropIndex("dbo.ApplicationRoleModule", new[] { "ApplicationModuleId" });
            DropIndex("dbo.ApplicationRoleModule", new[] { "ApplicationRoleId" });
            DropTable("dbo.TruckModelCategory");
            DropTable("dbo.TruckModel");
            DropTable("dbo.ProcessingStage");
            DropTable("dbo.Station");
            DropTable("dbo.ECRStatus");
            DropTable("dbo.UserType");
            DropTable("dbo.ApplicationUserType");
            DropTable("dbo.ApplicationUserLogin");
            DropTable("dbo.ApplicationUserClaim");
            DropTable("dbo.ApplicationUser");
            DropTable("dbo.ApplicationUserModule");
            DropTable("dbo.ApplicationUserRole");
            DropTable("dbo.ApplicationRole");
            DropTable("dbo.ApplicationRoleModule");
            DropTable("dbo.ApplicationModule");
        }
    }
}
