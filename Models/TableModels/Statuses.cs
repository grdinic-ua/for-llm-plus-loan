using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PlusLoanCreditCheckAuth.Models.TableModels
{
    public class Statuses
    {
        [Key]
        public int Id { get; set; }
        public string StatusDesc { get; set; }
        public bool IsActive { get; set; }
        public DateTime? DateInactive { get; set; }
    }
}