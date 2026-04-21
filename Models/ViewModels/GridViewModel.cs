using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PlusLoanCreditCheckAuth.Models.ViewModels
{
    public class GridViewModel
    {
        public int AuthorizationFormId { get; set; }
        public string StudentLastName { get; set; }
        public string StudentFirstName { get; set; }
        public string EmplId { get; set; }
        public string BorrowerLastName { get; set; }
        public string BorrowerFirstName { get; set; }
        public int StatusId { get; set; }
        public string StatusDesc { get; set; }
        public DateTime? StatusDate { get; set; }
        public int NoOfDocs { get; set; }

    }
}