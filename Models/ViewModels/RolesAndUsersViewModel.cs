using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PlusLoanCreditCheckAuth.Models.ViewModels
{
    public class RolesAndUsersViewModel
    {
        public class role
        {
            public string Desc { get; set; }
            public int Count { get; set; }
        }

        public List<role> Roles { get; set; }


        public RolesAndUsersViewModel()
        {
            Roles = new List<role>();

        }

    }
}