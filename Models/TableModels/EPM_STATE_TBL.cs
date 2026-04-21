using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PlusLoanCreditCheckAuth.Models.TableModels
{
    public class EPM_STATE_TBL
    {
        [Key]
        public string COUNTRY { get; set; }
        public string STATE { get; set; }
        public string DESCR { get; set; }
        public string NUMERIC_CD { get; set; }
        public string DESCR_AC { get; set; }

    }
}