namespace PlusLoanCreditCheckAuth.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Update19 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.AuthorizationForms", "StudentEmplId", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.AuthorizationForms", "StudentEmplId", c => c.String());
        }
    }
}
