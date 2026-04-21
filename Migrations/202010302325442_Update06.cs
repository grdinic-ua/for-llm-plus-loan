namespace PlusLoanCreditCheckAuth.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Update06 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.EmailLogs",
                c => new
                    {
                        EmailLogId = c.Int(nullable: false, identity: true),
                        EmailTypeId = c.Int(nullable: false),
                        MarketingRequestNo = c.Int(nullable: false),
                        ToAddress = c.String(),
                        DateSent = c.DateTime(nullable: false),
                        EmailStatus = c.Boolean(nullable: false),
                        SenderNetId = c.String(),
                    })
                .PrimaryKey(t => t.EmailLogId);
            
            CreateTable(
                "dbo.EmailTexts",
                c => new
                    {
                        EmailId = c.Int(nullable: false, identity: true),
                        EmailTypeId = c.Int(nullable: false),
                        EmailFrom = c.String(maxLength: 50),
                        Alias = c.String(maxLength: 50),
                        Subject = c.String(maxLength: 75),
                        Body = c.String(),
                    })
                .PrimaryKey(t => t.EmailId);
            
            CreateTable(
                "dbo.EmailTypes",
                c => new
                    {
                        EmailTypeId = c.Int(nullable: false, identity: true),
                        EmailTypeDesc = c.String(),
                    })
                .PrimaryKey(t => t.EmailTypeId);
            
            CreateTable(
                "dbo.Statuses",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        StatusDesc = c.String(),
                        IsActive = c.Boolean(nullable: false),
                        DateInactive = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Statuses");
            DropTable("dbo.EmailTypes");
            DropTable("dbo.EmailTexts");
            DropTable("dbo.EmailLogs");
        }
    }
}
