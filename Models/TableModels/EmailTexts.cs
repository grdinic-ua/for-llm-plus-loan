using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PlusLoanCreditCheckAuth.Models.TableModels
{
    public class EmailTexts
    {
        [Key]
        public int EmailId { get; set; }

        public int EmailTypeId { get; set; }

        [StringLength(50)]
        public string EmailFrom { get; set; }

        [StringLength(50)]
        public string Alias { get; set; }

        [StringLength(75)]
        public string Subject { get; set; }

        [StringLength(Int32.MaxValue)]
        public string Body { get; set; }

    }
}