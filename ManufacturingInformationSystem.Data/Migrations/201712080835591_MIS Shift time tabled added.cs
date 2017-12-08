namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MISShifttimetabledadded : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MISShiftEvent",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Date = c.DateTime(nullable: false),
                        StartDate = c.DateTime(nullable: false),
                        EndDate = c.DateTime(nullable: false),
                        CreatedById = c.Guid(nullable: false),
                        ModifiedById = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedById)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedById)
                .Index(t => t.CreatedById)
                .Index(t => t.ModifiedById);
            
            AddColumn("dbo.AndOnEvent", "Comments", c => c.String(maxLength: 500));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MISShiftEvent", "ModifiedById", "dbo.ApplicationUser");
            DropForeignKey("dbo.MISShiftEvent", "CreatedById", "dbo.ApplicationUser");
            DropIndex("dbo.MISShiftEvent", new[] { "ModifiedById" });
            DropIndex("dbo.MISShiftEvent", new[] { "CreatedById" });
            DropColumn("dbo.AndOnEvent", "Comments");
            DropTable("dbo.MISShiftEvent");
        }
    }
}
