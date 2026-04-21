namespace PlusLoanCreditCheckAuth.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Update14 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AuthorizationForms", "IsAuthorized", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.AuthorizationForms", "IsAuthorized");
        }
    }
}
