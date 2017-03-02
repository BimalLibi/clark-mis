namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddProjectSheetAndRelatedTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.JobCard",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(maxLength: 50),
                        Caption = c.String(maxLength: 50),
                        IsActive = c.Boolean(nullable: false),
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
                "dbo.ProductionOrdersStatus",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(maxLength: 50),
                        Caption = c.String(maxLength: 50),
                        IsActive = c.Boolean(nullable: false),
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
                "dbo.ProjectSheet",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        SequenceNumber = c.Int(nullable: false),
                        ProjectNumber = c.String(nullable: false, maxLength: 50),
                        SerialNumber = c.String(nullable: false, maxLength: 50),
                        PlannedSetDate = c.DateTime(),
                        ActualSetDate = c.DateTime(),
                        PlannedOfflineDate = c.DateTime(),
                        ActualOfflineDate = c.DateTime(),
                        ProductionCompleteDate = c.DateTime(),
                        ProjectCloseDate = c.DateTime(),
                        PromiseDate = c.DateTime(nullable: false),
                        TruckModelId = c.Guid(nullable: false),
                        SOLDFS = c.String(maxLength: 10),
                        EstimatedCost = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ProductionOrdersStatusId = c.Guid(nullable: false),
                        JobCardId = c.Guid(nullable: false),
                        Notes = c.String(maxLength: 50),
                        MFGNotes = c.String(maxLength: 50),
                        CreatedBy = c.Guid(nullable: false),
                        ModifiedBy = c.Guid(),
                        CreatedDate = c.DateTime(nullable: false),
                        ModifiedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ApplicationUser", t => t.CreatedBy)
                .ForeignKey("dbo.JobCard", t => t.JobCardId)
                .ForeignKey("dbo.ApplicationUser", t => t.ModifiedBy)
                .ForeignKey("dbo.ProductionOrdersStatus", t => t.ProductionOrdersStatusId)
                .ForeignKey("dbo.TruckModel", t => t.TruckModelId)
                .Index(t => t.TruckModelId)
                .Index(t => t.ProductionOrdersStatusId)
                .Index(t => t.JobCardId)
                .Index(t => t.CreatedBy)
                .Index(t => t.ModifiedBy);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProjectSheet", "TruckModelId", "dbo.TruckModel");
            DropForeignKey("dbo.ProjectSheet", "ProductionOrdersStatusId", "dbo.ProductionOrdersStatus");
            DropForeignKey("dbo.ProjectSheet", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProjectSheet", "JobCardId", "dbo.JobCard");
            DropForeignKey("dbo.ProjectSheet", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProductionOrdersStatus", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.ProductionOrdersStatus", "CreatedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.JobCard", "ModifiedBy", "dbo.ApplicationUser");
            DropForeignKey("dbo.JobCard", "CreatedBy", "dbo.ApplicationUser");
            DropIndex("dbo.ProjectSheet", new[] { "ModifiedBy" });
            DropIndex("dbo.ProjectSheet", new[] { "CreatedBy" });
            DropIndex("dbo.ProjectSheet", new[] { "JobCardId" });
            DropIndex("dbo.ProjectSheet", new[] { "ProductionOrdersStatusId" });
            DropIndex("dbo.ProjectSheet", new[] { "TruckModelId" });
            DropIndex("dbo.ProductionOrdersStatus", new[] { "ModifiedBy" });
            DropIndex("dbo.ProductionOrdersStatus", new[] { "CreatedBy" });
            DropIndex("dbo.JobCard", new[] { "ModifiedBy" });
            DropIndex("dbo.JobCard", new[] { "CreatedBy" });
            DropTable("dbo.ProjectSheet");
            DropTable("dbo.ProductionOrdersStatus");
            DropTable("dbo.JobCard");
        }
    }
}
