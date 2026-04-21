namespace PlusLoanCreditCheckAuth.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Update091 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.UploadedDocuments",
                c => new
                    {
                        UploadedDocId = c.Int(nullable: false, identity: true),
                        AuthorizationFormsId = c.Int(nullable: false),
                        DocType = c.String(),
                        NetId = c.String(),
                        FilePath = c.String(),
                        FileName = c.String(),
                        FileSize = c.Int(nullable: false),
                        Contents = c.Binary(),
                        DateUploaded = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.UploadedDocId);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.UploadedDocuments");
        }
    }
}
