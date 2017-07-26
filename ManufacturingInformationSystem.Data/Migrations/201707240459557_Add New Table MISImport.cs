namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddNewTableMISImport : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MISImportLocal",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ProjectNumber = c.String(),
                        TruckModel = c.String(),
                        PlannedStartDate = c.DateTime(nullable: false),
                        PlannedFinishedDate = c.DateTime(nullable: false),
                        PromiseDate = c.DateTime(nullable: false),
                        CostPrice = c.Double(),
                        SalesOrder = c.Int(),
                        SRNumber = c.String(),
                        SOLD_FS = c.String(),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                        CreatedByUser_Id = c.Guid(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedByUser_Id)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .Index(t => t.ModifiedBy)
                .Index(t => t.CreatedByUser_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MISImportLocal", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.MISImportLocal", "CreatedByUser_Id", "dbo.ApplicationUser");
            DropIndex("dbo.MISImportLocal", new[] { "CreatedByUser_Id" });
            DropIndex("dbo.MISImportLocal", new[] { "ModifiedBy" });
            DropTable("dbo.MISImportLocal");
        }
    }
}
