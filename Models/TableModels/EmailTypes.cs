using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PlusLoanCreditCheckAuth.Models.TableModels
{
    public class EmailTypes
    {
        [Key]
        public int EmailTypeId { get; set; }
        public string EmailTypeDesc { get; set; }

    }
}