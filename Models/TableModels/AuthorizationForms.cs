using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PlusLoanCreditCheckAuth.Models.TableModels
{
    public class AuthorizationForms
    {
        [Key]
        public int Id { get; set; }

        [DisplayName("Student Last Name")]
        [Required(ErrorMessage = "required")]
        public string StudentLastName { get; set; }

        [DisplayName("Student First Name")]
        [MaxLength(50)]
        [Required(ErrorMessage = "required")]
        public string StudentFirstName { get; set; }

        [DisplayName("Student M. I.")]
        public string StudentMiddleInitial { get; set; }

        [Required(ErrorMessage = "required")]
        public string StudentEmplId { get; set; }

        [DisplayName("Student Phone Number")]
        [MaxLength(50)]
        [Required(ErrorMessage = "required")]
        public string StudentPhone { get; set; }

        [DisplayName("Student Arizona Email")]
        [MaxLength(50)]
        [Required(ErrorMessage = "required")]
        public string StudentEmail { get; set; }


        [DisplayName("Borrower Last Name")]
        [Required(ErrorMessage = "required")]
        public string BorrowerLastName { get; set; }

        [DisplayName("Borrower First Name")]
        [Required(ErrorMessage = "required")]
        public string BorrowerFirstName { get; set; }

        [DisplayName("Borrower Social Security Number")]
        [Required(ErrorMessage = "required")]
        public string BorrowerSSN { get; set; }

        [DisplayName("Borrower Date of Birth")]
        [Required(ErrorMessage = "required")]
        public DateTime? BorrowerDateOfBirth { get; set; }

        [DisplayName("Borrower Driver's License Number")]
        [Required(ErrorMessage = "required")]
        public string BorrowerDriversLicenseNo { get; set; }

        [DisplayName("State Issued")]
        [Required(ErrorMessage = "required")]
        public string BorrowerStateIssued { get; set; }

        [DisplayName("Borrower Email Address")]
        [Required(ErrorMessage = "required")]
        public string BorrowerEmail { get; set; }

        [DisplayName("Borrower Street Address")]
        [Required(ErrorMessage = "required")]
        public string BorrowerStreetAddress { get; set; }

        [DisplayName("Borrower City")]
        [Required(ErrorMessage = "required")]
        public string BorrowerCity { get; set; }

        [DisplayName("Borrower State")]
        [Required(ErrorMessage = "required")]
        public string BorrowerState { get; set; }

        [DisplayName("Borrower Zip Code")]
        [Required(ErrorMessage = "required")]
        public string BorrowerZipCode { get; set; }

        [DisplayName("Borrower Phone Number")]
        [Required(ErrorMessage = "required")]
        public string BorrowerPhone { get; set; }

        [Required(ErrorMessage = "required")]
        public string BorrowerSignature { get; set; }
        public bool IsAuthorized { get; set; }

        public string EntryId { get; set; }
        public string EntryType { get; set; }
        public int StatusId { get; set; }
        public DateTime StatusDate { get; set; }
        public DateTime DateCreated { get; set; }
        public string NetIdLastUpdated { get; set; }
        public DateTime? DateLastUpdated { get; set; }

        public string Notes { get; set; }
    }
}