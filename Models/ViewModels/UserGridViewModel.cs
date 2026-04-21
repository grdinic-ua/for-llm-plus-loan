using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PlusLoanCreditCheckAuth.Models.ViewModels
{
    public class UserGridViewModel
    {
        public int UserId { get; set; }
        public string NetId { get; set; }
        public string FullName { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Email { get; set; }
        public string Roles { get; set; }
        public List<string> RoleIds { get; set; }
        public bool IsActive { get; set; }

        public UserGridViewModel()
        {
            RoleIds = new List<string>();
        }

    }
}