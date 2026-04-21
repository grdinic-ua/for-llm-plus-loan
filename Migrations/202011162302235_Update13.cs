namespace PlusLoanCreditCheckAuth.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Update13 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AuthorizationForms", "StatusDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.AuthorizationForms", "Notes", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.AuthorizationForms", "Notes");
            DropColumn("dbo.AuthorizationForms", "StatusDate");
        }
    }
}
