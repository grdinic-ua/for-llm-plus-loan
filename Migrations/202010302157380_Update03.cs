namespace PlusLoanCreditCheckAuth.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Update03 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.AuthorizationForms", "StudentLastName", c => c.String(nullable: false));
            AlterColumn("dbo.AuthorizationForms", "StudentFirstName", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.AuthorizationForms", "StudentMiddleInitial", c => c.String(nullable: false));
            AlterColumn("dbo.AuthorizationForms", "StudentPhone", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.AuthorizationForms", "StudentEmail", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.AuthorizationForms", "BorrowerLastName", c => c.String(nullable: false));
            AlterColumn("dbo.AuthorizationForms", "BorrowerFirstName", c => c.String(nullable: false));
            AlterColumn("dbo.AuthorizationForms", "BorrowerSSN", c => c.String(nullable: false));
            AlterColumn("dbo.AuthorizationForms", "BorrowerDateOfBirth", c => c.String(nullable: false));
            AlterColumn("dbo.AuthorizationForms", "BorrowerDriversLicenseNo", c => c.String(nullable: false));
            AlterColumn("dbo.AuthorizationForms", "BorrowerStateIssued", c => c.String(nullable: false));
            AlterColumn("dbo.AuthorizationForms", "BorrowerEmail", c => c.String(nullable: false));
            AlterColumn("dbo.AuthorizationForms", "BorrowerStreetAddress", c => c.String(nullable: false));
            AlterColumn("dbo.AuthorizationForms", "BorrowerCity", c => c.String(nullable: false));
            AlterColumn("dbo.AuthorizationForms", "BorrowerState", c => c.String(nullable: false));
            AlterColumn("dbo.AuthorizationForms", "BorrowerZipCode", c => c.String(nullable: false));
            AlterColumn("dbo.AuthorizationForms", "BorrowerPhone", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.AuthorizationForms", "BorrowerPhone", c => c.String());
            AlterColumn("dbo.AuthorizationForms", "BorrowerZipCode", c => c.String());
            AlterColumn("dbo.AuthorizationForms", "BorrowerState", c => c.String());
            AlterColumn("dbo.AuthorizationForms", "BorrowerCity", c => c.String());
            AlterColumn("dbo.AuthorizationForms", "BorrowerStreetAddress", c => c.String());
            AlterColumn("dbo.AuthorizationForms", "BorrowerEmail", c => c.String());
            AlterColumn("dbo.AuthorizationForms", "BorrowerStateIssued", c => c.String());
            AlterColumn("dbo.AuthorizationForms", "BorrowerDriversLicenseNo", c => c.String());
            AlterColumn("dbo.AuthorizationForms", "BorrowerDateOfBirth", c => c.String());
            AlterColumn("dbo.AuthorizationForms", "BorrowerSSN", c => c.String());
            AlterColumn("dbo.AuthorizationForms", "BorrowerFirstName", c => c.String());
            AlterColumn("dbo.AuthorizationForms", "BorrowerLastName", c => c.String());
            AlterColumn("dbo.AuthorizationForms", "StudentEmail", c => c.String());
            AlterColumn("dbo.AuthorizationForms", "StudentPhone", c => c.String());
            AlterColumn("dbo.AuthorizationForms", "StudentMiddleInitial", c => c.String());
            AlterColumn("dbo.AuthorizationForms", "StudentFirstName", c => c.String());
            AlterColumn("dbo.AuthorizationForms", "StudentLastName", c => c.String());
        }
    }
}
