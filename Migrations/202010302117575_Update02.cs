namespace PlusLoanCreditCheckAuth.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Update02 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AuthorizationForms", "BorrowerLastName", c => c.String());
            AddColumn("dbo.AuthorizationForms", "BorrowerFirstName", c => c.String());
            AddColumn("dbo.AuthorizationForms", "BorrowerSSN", c => c.String());
            AddColumn("dbo.AuthorizationForms", "BorrowerDateOfBirth", c => c.String());
            AddColumn("dbo.AuthorizationForms", "BorrowerDriversLicenseNo", c => c.String());
            AddColumn("dbo.AuthorizationForms", "BorrowerStateIssued", c => c.String());
            AddColumn("dbo.AuthorizationForms", "BorrowerEmail", c => c.String());
            AddColumn("dbo.AuthorizationForms", "BorrowerStreetAddress", c => c.String());
            AddColumn("dbo.AuthorizationForms", "BorrowerCity", c => c.String());
            AddColumn("dbo.AuthorizationForms", "BorrowerState", c => c.String());
            AddColumn("dbo.AuthorizationForms", "BorrowerZipCode", c => c.String());
            AddColumn("dbo.AuthorizationForms", "BorrowerPhone", c => c.String());
            DropColumn("dbo.AuthorizationForms", "ParentLastName");
            DropColumn("dbo.AuthorizationForms", "ParentFirstName");
            DropColumn("dbo.AuthorizationForms", "ParentSSN");
            DropColumn("dbo.AuthorizationForms", "ParentDateOfBirth");
            DropColumn("dbo.AuthorizationForms", "ParentDriversLicenseNo");
            DropColumn("dbo.AuthorizationForms", "ParentStateIssued");
            DropColumn("dbo.AuthorizationForms", "ParentEmail");
            DropColumn("dbo.AuthorizationForms", "ParentStreetAddress");
            DropColumn("dbo.AuthorizationForms", "ParentCity");
            DropColumn("dbo.AuthorizationForms", "ParentState");
            DropColumn("dbo.AuthorizationForms", "ParentZipCode");
            DropColumn("dbo.AuthorizationForms", "ParentPhone");
        }
        
        public override void Down()
        {
            AddColumn("dbo.AuthorizationForms", "ParentPhone", c => c.String());
            AddColumn("dbo.AuthorizationForms", "ParentZipCode", c => c.String());
            AddColumn("dbo.AuthorizationForms", "ParentState", c => c.String());
            AddColumn("dbo.AuthorizationForms", "ParentCity", c => c.String());
            AddColumn("dbo.AuthorizationForms", "ParentStreetAddress", c => c.String());
            AddColumn("dbo.AuthorizationForms", "ParentEmail", c => c.String());
            AddColumn("dbo.AuthorizationForms", "ParentStateIssued", c => c.String());
            AddColumn("dbo.AuthorizationForms", "ParentDriversLicenseNo", c => c.String());
            AddColumn("dbo.AuthorizationForms", "ParentDateOfBirth", c => c.String());
            AddColumn("dbo.AuthorizationForms", "ParentSSN", c => c.String());
            AddColumn("dbo.AuthorizationForms", "ParentFirstName", c => c.String());
            AddColumn("dbo.AuthorizationForms", "ParentLastName", c => c.String());
            DropColumn("dbo.AuthorizationForms", "BorrowerPhone");
            DropColumn("dbo.AuthorizationForms", "BorrowerZipCode");
            DropColumn("dbo.AuthorizationForms", "BorrowerState");
            DropColumn("dbo.AuthorizationForms", "BorrowerCity");
            DropColumn("dbo.AuthorizationForms", "BorrowerStreetAddress");
            DropColumn("dbo.AuthorizationForms", "BorrowerEmail");
            DropColumn("dbo.AuthorizationForms", "BorrowerStateIssued");
            DropColumn("dbo.AuthorizationForms", "BorrowerDriversLicenseNo");
            DropColumn("dbo.AuthorizationForms", "BorrowerDateOfBirth");
            DropColumn("dbo.AuthorizationForms", "BorrowerSSN");
            DropColumn("dbo.AuthorizationForms", "BorrowerFirstName");
            DropColumn("dbo.AuthorizationForms", "BorrowerLastName");
        }
    }
}
