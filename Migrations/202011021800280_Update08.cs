namespace PlusLoanCreditCheckAuth.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Update08 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.AuthorizationForms", "DateLastUpdated", c => c.DateTime());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.AuthorizationForms", "DateLastUpdated", c => c.DateTime(nullable: false));
        }
    }
}
