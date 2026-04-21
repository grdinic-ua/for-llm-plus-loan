namespace PlusLoanCreditCheckAuth.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Update11 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.EmailLogs", "AuthorizationFormId", c => c.Int(nullable: false));
            DropColumn("dbo.EmailLogs", "MarketingRequestNo");
        }
        
        public override void Down()
        {
            AddColumn("dbo.EmailLogs", "MarketingRequestNo", c => c.Int(nullable: false));
            DropColumn("dbo.EmailLogs", "AuthorizationFormId");
        }
    }
}
