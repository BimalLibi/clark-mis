namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Createdbyandcreateddateaddedtoandontables : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AndOnCategory", "CreatedById", c => c.Guid(nullable: false));
            AddColumn("dbo.AndOnCategory", "ModifiedById", c => c.Guid());
            AddColumn("dbo.AndOnCategory", "CreatedDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.AndOnCategory", "ModifiedDate", c => c.DateTime());
            AddColumn("dbo.AndOnColor", "CreatedById", c => c.Guid(nullable: false));
            AddColumn("dbo.AndOnColor", "ModifiedById", c => c.Guid());
            AddColumn("dbo.AndOnColor", "CreatedDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.AndOnColor", "ModifiedDate", c => c.DateTime());
            AddColumn("dbo.AndOnLocation", "CreatedById", c => c.Guid(nullable: false));
            AddColumn("dbo.AndOnLocation", "ModifiedById", c => c.Guid());
            AddColumn("dbo.AndOnLocation", "CreatedDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.AndOnLocation", "ModifiedDate", c => c.DateTime());
            CreateIndex("dbo.AndOnCategory", "CreatedById");
            CreateIndex("dbo.AndOnCategory", "ModifiedById");
            CreateIndex("dbo.AndOnColor", "CreatedById");
            CreateIndex("dbo.AndOnColor", "ModifiedById");
            CreateIndex("dbo.AndOnLocation", "CreatedById");
            CreateIndex("dbo.AndOnLocation", "ModifiedById");
            AddForeignKey("dbo.AndOnCategory", "CreatedById", "dbo.ApplicationUser", "Id");
            AddForeignKey("dbo.AndOnCategory", "ModifiedById", "dbo.ApplicationUser", "Id");
            AddForeignKey("dbo.AndOnColor", "CreatedById", "dbo.ApplicationUser", "Id");
            AddForeignKey("dbo.AndOnColor", "ModifiedById", "dbo.ApplicationUser", "Id");
            AddForeignKey("dbo.AndOnLocation", "CreatedById", "dbo.ApplicationUser", "Id");
            AddForeignKey("dbo.AndOnLocation", "ModifiedById", "dbo.ApplicationUser", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AndOnLocation", "ModifiedById", "dbo.ApplicationUser");
            DropForeignKey("dbo.AndOnLocation", "CreatedById", "dbo.ApplicationUser");
            DropForeignKey("dbo.AndOnColor", "ModifiedById", "dbo.ApplicationUser");
            DropForeignKey("dbo.AndOnColor", "CreatedById", "dbo.ApplicationUser");
            DropForeignKey("dbo.AndOnCategory", "ModifiedById", "dbo.ApplicationUser");
            DropForeignKey("dbo.AndOnCategory", "CreatedById", "dbo.ApplicationUser");
            DropIndex("dbo.AndOnLocation", new[] { "ModifiedById" });
            DropIndex("dbo.AndOnLocation", new[] { "CreatedById" });
            DropIndex("dbo.AndOnColor", new[] { "ModifiedById" });
            DropIndex("dbo.AndOnColor", new[] { "CreatedById" });
            DropIndex("dbo.AndOnCategory", new[] { "ModifiedById" });
            DropIndex("dbo.AndOnCategory", new[] { "CreatedById" });
            DropColumn("dbo.AndOnLocation", "ModifiedDate");
            DropColumn("dbo.AndOnLocation", "CreatedDate");
            DropColumn("dbo.AndOnLocation", "ModifiedById");
            DropColumn("dbo.AndOnLocation", "CreatedById");
            DropColumn("dbo.AndOnColor", "ModifiedDate");
            DropColumn("dbo.AndOnColor", "CreatedDate");
            DropColumn("dbo.AndOnColor", "ModifiedById");
            DropColumn("dbo.AndOnColor", "CreatedById");
            DropColumn("dbo.AndOnCategory", "ModifiedDate");
            DropColumn("dbo.AndOnCategory", "CreatedDate");
            DropColumn("dbo.AndOnCategory", "ModifiedById");
            DropColumn("dbo.AndOnCategory", "CreatedById");
        }
    }
}
