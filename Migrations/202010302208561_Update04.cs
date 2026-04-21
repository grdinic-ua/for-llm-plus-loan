namespace PlusLoanCreditCheckAuth.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Update04 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.AuthorizationForms", "BorrowerDateOfBirth", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.AuthorizationForms", "BorrowerDateOfBirth", c => c.String(nullable: false));
        }
    }
}
