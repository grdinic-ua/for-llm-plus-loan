namespace PlusLoanCreditCheckAuth.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Update01 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AuthorizationForms",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        StudentLastName = c.String(),
                        StudentFirstName = c.String(),
                        StudentMiddleInitial = c.String(),
                        StudentEmplId = c.String(),
                        StudentPhone = c.String(),
                        StudentEmail = c.String(),
                        ParentLastName = c.String(),
                        ParentFirstName = c.String(),
                        ParentSSN = c.String(),
                        ParentDateOfBirth = c.String(),
                        ParentDriversLicenseNo = c.String(),
                        ParentStateIssued = c.String(),
                        ParentEmail = c.String(),
                        ParentStreetAddress = c.String(),
                        ParentCity = c.String(),
                        ParentState = c.String(),
                        ParentZipCode = c.String(),
                        ParentPhone = c.String(),
                        BorrowerSignature = c.String(),
                        DateCreated = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.AuthorizationForms");
        }
    }
}
