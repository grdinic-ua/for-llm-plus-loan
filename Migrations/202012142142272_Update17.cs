namespace PlusLoanCreditCheckAuth.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Update17 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.AuthorizationForms", "StudentMiddleInitial", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.AuthorizationForms", "StudentMiddleInitial", c => c.String(nullable: false));
        }
    }
}
