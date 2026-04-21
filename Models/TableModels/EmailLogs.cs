using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PlusLoanCreditCheckAuth.Models.TableModels
{
    public class EmailLogs
    {
        [Key]
        public int EmailLogId { get; set; }
        public int EmailTypeId { get; set; }

        public int AuthorizationFormId { get; set; }
        public string ToAddress { get; set; }
        public DateTime DateSent { get; set; }
        public bool EmailStatus { get; set; }
        public string SenderNetId { get; set; }

    }
}