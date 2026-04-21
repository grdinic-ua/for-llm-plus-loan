namespace PlusLoanCreditCheckAuth.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Update16 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.AuthorizationForms", "BorrowerSignature", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.AuthorizationForms", "BorrowerSignature", c => c.String());
        }
    }
}
