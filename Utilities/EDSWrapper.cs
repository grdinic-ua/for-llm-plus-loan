using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PlusLoanCreditCheckAuth.Utilities
{
    public class EDSWrapper
    {
        private EMSG.Eds.Person p;

        public static readonly string EDSPersonLookupTypeNetId = "netid";
        public static readonly string EDSPersonLookupTypeEmplId = "emplid";

        public string LastName { get; }
        public string FirstName { get; }
        public string Email { get; }
        public string Phone { get; }
        public string EmplId { get; }
        public string NetId { get; }
        public string Department { get; set; }

        public EDSWrapper(string StudentId, string passedIdType)
        {
            switch (passedIdType)
            {
                case "netid":
                    p = new EMSG.Eds.Person(StudentId, EMSG.Eds.PersonLookupType.NetId);
                    break;
                case "emplid":
                    p = new EMSG.Eds.Person(StudentId, EMSG.Eds.PersonLookupType.DbKey);
                    break;
            }
            string givenName = p.GetAttributeFirstValue("givenName").ToString();
            List<string> listOfWordsInFirstName = givenName.Split(' ').ToList();
            string fname = listOfWordsInFirstName[0];
            EmplId = Convert.ToString(p.GetAttributeFirstValue("emplId"));
            Email = Convert.ToString(p.GetAttributeFirstValue("mail"));
            LastName = p.GetAttributeFirstValue("sn");
            FirstName = fname;
            Phone = p.GetAttributeFirstValue("employeePhone");
            NetId = p.GetAttributeFirstValue("uid");
            Department = p.GetAttributeFirstValue("employeePrimaryDeptName");
        }


    }
}