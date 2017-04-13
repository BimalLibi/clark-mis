namespace ManufacturingInformationSystem.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class IncreaseLengthOFNotesInProjectSheet : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.ProjectSheet", "Notes", c => c.String());
            AlterColumn("dbo.ProjectSheet", "MFGNotes", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.ProjectSheet", "MFGNotes", c => c.String(maxLength: 50));
            AlterColumn("dbo.ProjectSheet", "Notes", c => c.String(maxLength: 50));
        }
    }
}
