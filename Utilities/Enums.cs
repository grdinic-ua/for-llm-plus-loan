using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PlusLoanCreditCheckAuth.Utilities
{
    public class Enums
    {
        [Serializable]
        public enum Statuses
        {
            Submitted = 1,
            InProcess = 2,
            Approved = 3,
            Denied = 4
        }

        [Serializable]
        public enum EmailTypes
        {
            Confirmation = 1
        }

        [Serializable]
        public enum Roles
        {
            Admin = 1,
            User = 2
        }

    }
}