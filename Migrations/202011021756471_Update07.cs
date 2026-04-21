namespace PlusLoanCreditCheckAuth.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Update07 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AuthorizationForms", "EntryId", c => c.String());
            AddColumn("dbo.AuthorizationForms", "EntryType", c => c.String());
            AddColumn("dbo.AuthorizationForms", "StatusId", c => c.Int(nullable: false));
            AddColumn("dbo.AuthorizationForms", "NetIdLastUpdated", c => c.String());
            AddColumn("dbo.AuthorizationForms", "DateLastUpdated", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.AuthorizationForms", "DateLastUpdated");
            DropColumn("dbo.AuthorizationForms", "NetIdLastUpdated");
            DropColumn("dbo.AuthorizationForms", "StatusId");
            DropColumn("dbo.AuthorizationForms", "EntryType");
            DropColumn("dbo.AuthorizationForms", "EntryId");
        }
    }
}
