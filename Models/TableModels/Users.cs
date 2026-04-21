using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PlusLoanCreditCheckAuth.Models.TableModels
{
    public class Users
    {
        [Key]
        public int Id { get; set; }
        public string NetId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? DateInactive { get; set; }
        public bool IsActive { get; set; }

    }
}