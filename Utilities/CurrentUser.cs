using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PlusLoanCreditCheckAuth.Utilities
{
    public class CurrentUser
    {
        public string SignInType { get; set; }
        public string LoginId { get; set; }         // is either NetId or Guest Login OPRID 
        public string EmplId { get; set; }
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
    }

}