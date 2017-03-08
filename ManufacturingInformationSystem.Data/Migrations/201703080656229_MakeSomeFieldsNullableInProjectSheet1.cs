namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MakeSomeFieldsNullableInProjectSheet1 : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.ProjectSheet", new[] { "ProductionOrdersStatusId" });
            DropIndex("dbo.ProjectSheet", new[] { "JobCardId" });
            AlterColumn("dbo.ProjectSheet", "ProductionOrdersStatusId", c => c.Guid());
            AlterColumn("dbo.ProjectSheet", "JobCardId", c => c.Guid());
            CreateIndex("dbo.ProjectSheet", "ProductionOrdersStatusId");
            CreateIndex("dbo.ProjectSheet", "JobCardId");
        }
        
        public override void Down()
        {
            DropIndex("dbo.ProjectSheet", new[] { "JobCardId" });
            DropIndex("dbo.ProjectSheet", new[] { "ProductionOrdersStatusId" });
            AlterColumn("dbo.ProjectSheet", "JobCardId", c => c.Guid(nullable: false));
            AlterColumn("dbo.ProjectSheet", "ProductionOrdersStatusId", c => c.Guid(nullable: false));
            CreateIndex("dbo.ProjectSheet", "JobCardId");
            CreateIndex("dbo.ProjectSheet", "ProductionOrdersStatusId");
        }
    }
}
