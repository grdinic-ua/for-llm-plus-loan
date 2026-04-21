namespace PlusLoanCreditCheckAuth.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Update12 : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.UploadedDocuments", "DocType");
            DropColumn("dbo.UploadedDocuments", "FilePath");
        }
        
        public override void Down()
        {
            AddColumn("dbo.UploadedDocuments", "FilePath", c => c.String());
            AddColumn("dbo.UploadedDocuments", "DocType", c => c.String());
        }
    }
}
